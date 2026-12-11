import { screen, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it } from 'vitest';
import { abrir, listaDe, listaVacia, rechazo, responder, sinEnsayo, todos } from '../servidor-falso';

const LISTA = 'GET /api/proyectos/P-101/requisitos?';
const matriz = new File(['Requisito;Estado'], 'matriz.csv', { type: 'application/vnd.ms-excel' });

const numeros = () =>
  within(screen.getByRole('table'))
    .getAllByRole('link')
    .map((enlace) => enlace.textContent);

describe('la lista de requisitos', () => {
  it('enseña el recuento del proyecto y una fila por requisito, con su enlace a la ficha', async () => {
    responder({ [LISTA]: todos });
    abrir('/P-101/requisitos');

    const recuento = await screen.findByRole('group', { name: 'Filtrar por cobertura' });
    expect(within(recuento).getAllByRole('button').map((boton) => boton.textContent)).toEqual([
      '15 Todos',
      '8 Con ensayo',
      '3 Parcial',
      '4 Sin ensayo',
    ]);
    const fila = screen.getByRole('row', { name: /900 W con las dos caras/ });
    expect(within(fila).getByRole('link', { name: 'R-07' })).toHaveAttribute('href', '/P-101/requisitos/R-07');
    expect(within(fila).getByText('Con ensayo')).toBeInTheDocument();
    expect(within(fila).getByText('Pendiente')).toBeInTheDocument();
  });

  it('deja descargar la matriz en Excel', async () => {
    responder({ [LISTA]: todos });
    abrir('/P-101/requisitos');

    expect(await screen.findByRole('link', { name: 'Descargar Excel' })).toHaveAttribute(
      'href',
      '/api/proyectos/P-101/matriz.xlsx',
    );
  });

  it('al pulsar «Sin ensayo» quedan R-05, R-06, R-11 y R-14', async () => {
    responder({ [LISTA]: todos, [`${LISTA}cobertura=SinEnsayo`]: listaDe(sinEnsayo) });
    abrir('/P-101/requisitos');

    await userEvent.click(await screen.findByRole('button', { name: '4 Sin ensayo' }));

    expect(await screen.findByText('Se ven 4 de 15 requisitos.')).toBeInTheDocument();
    expect(numeros()).toEqual(['R-05', 'R-06', 'R-11', 'R-14']);
    expect(screen.getByRole('button', { name: '4 Sin ensayo' })).toHaveAttribute('aria-pressed', 'true');
    expect(screen.getByRole('button', { name: '15 Todos' })).toHaveAttribute('aria-pressed', 'false');
  });

  it('filtra por origen sin perder el filtro de cobertura', async () => {
    responder({
      [LISTA]: todos,
      [`${LISTA}cobertura=SinEnsayo`]: listaDe(sinEnsayo),
      [`${LISTA}cobertura=SinEnsayo&origen=Seguridad`]: listaDe(sinEnsayo.slice(2)),
    });
    abrir('/P-101/requisitos');

    await userEvent.click(await screen.findByRole('button', { name: '4 Sin ensayo' }));
    await userEvent.selectOptions(screen.getByLabelText('De dónde sale'), 'Seguridad');

    expect(await screen.findByText('Se ven 2 de 15 requisitos.')).toBeInTheDocument();
    expect(numeros()).toEqual(['R-11', 'R-14']);
  });
});

describe('sin requisitos', () => {
  it('explica cómo importar la matriz', async () => {
    responder({ [LISTA]: listaVacia });
    abrir('/P-101/requisitos');

    expect(await screen.findByRole('heading', { name: 'Todavía no hay requisitos' })).toBeInTheDocument();
    expect(screen.getByText(/Pulsa «Importar matriz» y elige el fichero CSV/)).toBeInTheDocument();
    expect(screen.queryByRole('table')).not.toBeInTheDocument();
    expect(screen.queryByRole('link', { name: 'Descargar Excel' })).not.toBeInTheDocument();
  });

  it('al importar la matriz aparecen', async () => {
    let importada = false;
    const peticiones = responder({
      [LISTA]: () => Response.json(importada ? todos : listaVacia),
      'POST /api/proyectos/P-101/importar': () => {
        importada = true;
        return Response.json(todos.recuento);
      },
    });
    abrir('/P-101/requisitos');
    await screen.findByRole('heading', { name: 'Todavía no hay requisitos' });

    await userEvent.upload(screen.getByLabelText('Matriz en CSV'), matriz);

    expect(await screen.findByRole('link', { name: 'R-05' })).toBeInTheDocument();
    expect(peticiones).toHaveBeenCalledWith('/api/proyectos/P-101/importar', {
      method: 'POST',
      headers: { 'Content-Type': 'text/csv' },
      body: matriz,
    });
  });

  it('si el servidor rechaza la matriz, enseña su motivo', async () => {
    responder({
      [LISTA]: listaVacia,
      'POST /api/proyectos/P-101/importar': rechazo('Línea 9: R-08 tiene un estado que no existe: «A medias».'),
    });
    abrir('/P-101/requisitos');
    await screen.findByRole('heading', { name: 'Todavía no hay requisitos' });

    await userEvent.upload(screen.getByLabelText('Matriz en CSV'), matriz);

    expect(await screen.findByRole('alert')).toHaveTextContent('Línea 9: R-08 tiene un estado que no existe: «A medias».');
  });
});

describe('mientras carga y si falla', () => {
  it('avisa de que está cargando', () => {
    responder({});
    abrir('/P-101/requisitos');

    expect(screen.getByRole('status')).toHaveTextContent('Cargando los productos…');
  });

  it('si el servidor está apagado, lo dice', async () => {
    responder({ 'GET /api/proyectos': undefined });
    abrir('/P-101/requisitos');

    expect(await screen.findByRole('alert')).toHaveTextContent('El servidor no contesta. Comprueba que está arrancado.');
    expect(screen.queryByRole('status')).not.toBeInTheDocument();
  });

  it('si la lista no llega, también', async () => {
    responder({});
    abrir('/P-101/requisitos');

    expect(await screen.findByRole('alert')).toHaveTextContent('El servidor no contesta. Comprueba que está arrancado.');
  });
});
