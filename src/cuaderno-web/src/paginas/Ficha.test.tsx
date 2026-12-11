import { screen, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it } from 'vitest';
import type { Ficha } from '../api';
import { abrir, r08, rechazo, responder } from '../servidor-falso';

const R08 = '/api/proyectos/P-101/requisitos/R-08';

const anotada = (evidencia: string): Ficha => ({
  ...r08,
  resultado: 'NoCumple',
  ensayos: [{ ...r08.ensayos[0], resultado: 'NoCumple', fecha: '2026-12-11', evidencia }],
});

/** El cuerpo de la última petición con ese método. */
const enviado = (peticiones: ReturnType<typeof responder>, metodo: string) =>
  JSON.parse(peticiones.mock.calls.findLast(([, opciones]) => opciones?.method === metodo)![1]!.body as string);

describe('la ficha', () => {
  it('enseña el requisito, sus ensayos y sus hallazgos abiertos', async () => {
    responder({ [`GET ${R08}`]: r08 });
    abrir('/P-101/requisitos/R-08');

    expect(await screen.findByRole('heading', { level: 1 })).toHaveTextContent('R-08 · Ningún ciclo pasa de 240 s');
    expect(screen.getByRole('link', { name: 'Ficha' })).toHaveAttribute('aria-current', 'page');
    expect(screen.getByRole('row', { name: /Funcionamiento anormal Sin hacer Pendiente Sin adjuntar/ })).toBeInTheDocument();
    expect(screen.getByRole('link', { name: /H-04 El nivel 7 con pan grande/ })).toHaveAttribute('href', '/P-101/revision?hallazgo=H-04');
    expect(screen.getByRole('radio', { name: 'Parcial' })).toBeChecked();
    expect(screen.getByLabelText('Qué falta')).toHaveValue('Falta probar el nivel 7 con pan grande');
  });

  it('un requisito que no existe lo dice', async () => {
    responder({ 'GET /api/proyectos/P-101/requisitos/R-99': () => new Response('', { status: 404 }) });
    abrir('/P-101/requisitos/R-99');

    expect(await screen.findByRole('alert')).toHaveTextContent('R-99: No está en este proyecto.');
  });
});

describe('los ensayos', () => {
  it('añade uno con su método', async () => {
    const nuevo = { id: 8, metodo: 'Nivel 7 con pan grande', resultado: 'Pendiente', fecha: null, evidencia: '' } as const;
    const peticiones = responder({
      [`GET ${R08}`]: r08,
      [`POST ${R08}/ensayos`]: { ...r08, ensayos: [...r08.ensayos, nuevo] },
    });
    abrir('/P-101/requisitos/R-08');

    await userEvent.click(await screen.findByRole('button', { name: 'Añadir ensayo' }));
    await userEvent.type(screen.getByLabelText('Cómo se hace'), 'Nivel 7 con pan grande');
    await userEvent.click(screen.getByRole('button', { name: 'Guardar ensayo' }));

    expect(await screen.findByRole('row', { name: /Nivel 7 con pan grande/ })).toBeInTheDocument();
    expect(enviado(peticiones, 'POST')).toEqual({ metodo: 'Nivel 7 con pan grande' });
    expect(screen.queryByLabelText('Cómo se hace')).not.toBeInTheDocument();
  });

  it('al anotar el resultado cambia el del requisito, y una evidencia con dirección se puede abrir', async () => {
    const enlace = 'https://ejemplo.test/acta-12';
    const peticiones = responder({ [`GET ${R08}`]: r08, 'PUT /api/ensayos/7': anotada(enlace) });
    abrir('/P-101/requisitos/R-08');

    await userEvent.click(await screen.findByRole('button', { name: /Anotar el resultado/ }));
    await userEvent.selectOptions(screen.getByLabelText('Resultado'), 'No cumple');
    await userEvent.type(screen.getByLabelText('Fecha'), '2026-12-11');
    await userEvent.type(screen.getByLabelText(/Evidencia/), enlace);
    await userEvent.click(screen.getByRole('button', { name: 'Guardar resultado' }));

    expect(await screen.findByRole('link', { name: enlace })).toHaveAttribute('href', enlace);
    expect(enviado(peticiones, 'PUT')).toEqual({ resultado: 'NoCumple', fecha: '2026-12-11', evidencia: enlace });
    expect(screen.getByRole('row', { name: /11\/12\/2026 No cumple/ })).toBeInTheDocument();
    const resultado = screen.getByText('Resultado', { selector: 'dt' }).parentElement!;
    expect(within(resultado).getByText('No cumple')).toBeInTheDocument();
  });

  it('una evidencia escrita se queda como texto', async () => {
    responder({ [`GET ${R08}`]: anotada('Acta 12, en el archivo') });
    abrir('/P-101/requisitos/R-08');

    expect(await screen.findByText('Acta 12, en el archivo')).toBeInTheDocument();
    expect(screen.queryByRole('link', { name: /Acta 12/ })).not.toBeInTheDocument();
  });
});

describe('un dato que el servidor no entiende', () => {
  it('se avisa aunque el rechazo venga sin motivo', async () => {
    responder({ [`GET ${R08}`]: r08, 'PUT /api/ensayos/7': () => new Response('', { status: 400 }) });
    abrir('/P-101/requisitos/R-08');

    await userEvent.click(await screen.findByRole('button', { name: /Anotar el resultado/ }));
    await userEvent.click(screen.getByRole('button', { name: 'Guardar resultado' }));

    expect(await screen.findByRole('alert')).toHaveTextContent('El servidor no entiende alguno de los datos. Revísalos.');
  });
});

describe('la cobertura', () => {
  it('si el servidor no deja guardar, enseña su motivo y no pierde lo escrito', async () => {
    const motivo = 'R-08 es parcial: escribe qué falta para completarlo.';
    const peticiones = responder({ [`GET ${R08}`]: r08, [`PUT ${R08}`]: rechazo(motivo) });
    abrir('/P-101/requisitos/R-08');

    await userEvent.clear(await screen.findByLabelText('Qué falta'));
    await userEvent.click(screen.getByRole('button', { name: 'Guardar cambios' }));

    expect(await screen.findByRole('alert')).toHaveTextContent(motivo);
    expect(enviado(peticiones, 'PUT')).toEqual({ cobertura: 'Parcial', queFalta: '' });
    expect(screen.getByLabelText('Qué falta')).toHaveValue('');
    expect(screen.queryByText('Cambios guardados.')).not.toBeInTheDocument();
  });

  it('al guardar cambia la etiqueta de la ficha', async () => {
    responder({ [`GET ${R08}`]: r08, [`PUT ${R08}`]: { ...r08, cobertura: 'ConEnsayo' } });
    abrir('/P-101/requisitos/R-08');

    await userEvent.click(await screen.findByRole('radio', { name: 'Con ensayo' }));
    await userEvent.click(screen.getByRole('button', { name: 'Guardar cambios' }));

    expect(await screen.findByText('Cambios guardados.')).toBeInTheDocument();
    expect(screen.getByText('Con ensayo', { selector: '.etiqueta' })).toBeInTheDocument();
  });
});
