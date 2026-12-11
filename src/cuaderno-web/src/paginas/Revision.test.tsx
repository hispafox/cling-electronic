import { screen, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it } from 'vitest';
import type { Hallazgo } from '../api';
import { abrir, r08, rechazo, responder } from '../servidor-falso';

const LISTA = 'GET /api/proyectos/P-101/hallazgos';

const h04 = r08.hallazgosAbiertos[0];
const decidido: Hallazgo = {
  ...h04,
  id: 8,
  numero: 'H-08',
  frase: 'El relé del escandallo no es el del diseño',
  gravedad: 'Observacion',
  decision: 'Se acepta',
  decididoPor: 'Compras',
  decididoEl: '2026-12-11T10:00:00+01:00',
};

describe('la lista de hallazgos', () => {
  it('enseña cada hallazgo en el orden del servidor, con su decisión si la tiene', async () => {
    responder({ [LISTA]: [h04, decidido] });
    abrir('/P-101/revision');

    expect(await screen.findByText('2 hallazgos, 1 sin decidir. Los que bloquean van primero.')).toBeInTheDocument();
    const [, primera, segunda] = screen.getAllByRole('row');
    expect(primera).toHaveAccessibleName(/H-04 .* Corregir Sin decidir/);
    expect(segunda).toHaveAccessibleName(/H-08 .* Observación Se acepta · Compras · 11\/12\/2026/);
  });

  it('deja descargar la revisión en Word', async () => {
    responder({ [LISTA]: [] });
    abrir('/P-101/revision');

    expect(await screen.findByRole('link', { name: 'Descargar Word' })).toHaveAttribute(
      'href',
      '/api/proyectos/P-101/revision.docx',
    );
  });

  it('al elegir uno enseña su detalle, y si está decidido no deja decidirlo otra vez', async () => {
    responder({ [LISTA]: [h04, decidido] });
    abrir('/P-101/revision?hallazgo=H-04');

    const abierto = await screen.findByRole('region', { name: 'Hallazgo H-04' });
    expect(within(abierto).getByText('¿Se baja el nivel 7 o se sube el máximo?')).toBeInTheDocument();
    expect(within(abierto).getByRole('button', { name: 'Guardar decisión' })).toBeInTheDocument();

    await userEvent.click(screen.getByRole('link', { name: 'H-08' }));

    const cerrado = screen.getByRole('region', { name: 'Hallazgo H-08' });
    expect(within(cerrado).getByText('Compras · 11/12/2026')).toBeInTheDocument();
    expect(within(cerrado).queryByRole('button', { name: 'Guardar decisión' })).not.toBeInTheDocument();
  });
});

describe('decidir un hallazgo', () => {
  it('sin el nombre de la persona enseña el motivo del servidor', async () => {
    responder({ [LISTA]: [h04], 'PUT /api/hallazgos/4/decision': rechazo('Escribe quién toma la decisión.') });
    abrir('/P-101/revision');

    await userEvent.selectOptions(await screen.findByLabelText('Decisión'), 'Se acepta');
    await userEvent.click(screen.getByRole('button', { name: 'Guardar decisión' }));

    expect(await screen.findByRole('alert')).toHaveTextContent('Escribe quién toma la decisión.');
    expect(screen.getByLabelText('Decisión')).toHaveValue('Se acepta');
  });

  it('al guardar enseña la decisión, la persona y la fecha', async () => {
    const cerrado = { ...h04, decision: 'Se acepta', decididoPor: 'Ana, electrónica', decididoEl: '2026-12-11T10:00:00+01:00' };
    let decision = '';
    responder({
      [LISTA]: () => Response.json([decision ? cerrado : h04]),
      'PUT /api/hallazgos/4/decision': () => {
        decision = 'Se acepta';
        return Response.json(cerrado);
      },
    });
    abrir('/P-101/revision');

    await userEvent.selectOptions(await screen.findByLabelText('Decisión'), 'Se acepta');
    await userEvent.type(screen.getByLabelText('Quién decide'), 'Ana, electrónica');
    await userEvent.click(screen.getByRole('button', { name: 'Guardar decisión' }));

    expect(await screen.findByText('Ana, electrónica · 11/12/2026')).toBeInTheDocument();
    expect(screen.getByText(/0 sin decidir/)).toBeInTheDocument();
  });
});

describe('apuntar un hallazgo', () => {
  it('manda lo escrito y abre el nuevo', async () => {
    const nuevo: Hallazgo = { ...h04, id: 9, numero: 'H-09', frase: 'La luz no tiene resistencia', tipo: 'Hueco' };
    let apuntado = false;
    const peticiones = responder({
      [LISTA]: () => Response.json(apuntado ? [h04, nuevo] : [h04]),
      'POST /api/proyectos/P-101/hallazgos': () => {
        apuntado = true;
        return Response.json(nuevo);
      },
    });
    abrir('/P-101/revision');

    await userEvent.click(await screen.findByRole('button', { name: 'Apuntar hallazgo' }));
    await userEvent.type(screen.getByLabelText('Qué pasa, en una frase'), 'La luz no tiene resistencia');
    await userEvent.selectOptions(screen.getByLabelText('Tipo'), 'Hueco');
    await userEvent.selectOptions(screen.getByLabelText('Gravedad'), 'Corregir');
    await userEvent.type(screen.getByLabelText('Dónde'), 'diseño, 6.3');
    await userEvent.type(screen.getByLabelText('Qué se ve'), 'H1 va directa');
    await userEvent.type(screen.getByLabelText('Pregunta para el equipo'), '¿Qué resistencia lleva?');
    await userEvent.type(screen.getByLabelText(/Requisito al que afecta/), 'R-05');
    await userEvent.click(screen.getByRole('button', { name: 'Guardar hallazgo' }));

    expect(await screen.findByRole('region', { name: 'Hallazgo H-09' })).toBeInTheDocument();
    const envio = peticiones.mock.calls.find(([, opciones]) => opciones?.method === 'POST')!;
    expect(JSON.parse(envio[1]!.body as string)).toEqual({
      frase: 'La luz no tiene resistencia',
      tipo: 'Hueco',
      gravedad: 'Corregir',
      donde: 'diseño, 6.3',
      queSeVe: 'H1 va directa',
      pregunta: '¿Qué resistencia lleva?',
      requisito: 'R-05',
    });
  });

  it('si falta algo enseña el motivo del servidor', async () => {
    responder({ [LISTA]: [h04], 'POST /api/proyectos/P-101/hallazgos': rechazo('Elige la gravedad.') });
    abrir('/P-101/revision');

    await userEvent.click(await screen.findByRole('button', { name: 'Apuntar hallazgo' }));
    await userEvent.click(screen.getByRole('button', { name: 'Guardar hallazgo' }));

    expect(await screen.findByRole('alert')).toHaveTextContent('Elige la gravedad.');
  });
});
