import { screen, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it } from 'vitest';
import type { Proyecto } from '../api';
import { abrir, p101, responder, todos } from '../servidor-falso';

const hervidor: Proyecto = {
  codigo: 'P-202',
  nombre: 'Hervidor de agua',
  fase: 'Producción',
  recuento: { total: 35, conEnsayo: 30, parcial: 2, sinEnsayo: 3 },
  noCumplen: 4,
  bloquean: 1,
};

const codigos = () =>
  within(screen.getByRole('table'))
    .getAllByRole('link')
    .map((enlace) => enlace.textContent);

describe('la lista de productos', () => {
  it('enseña cómo va cada producto y suma los que se ven', async () => {
    responder({ 'GET /api/proyectos': [p101, hervidor] });
    abrir('/');

    const fila = await screen.findByRole('row', { name: /Hervidor de agua/ });
    expect(within(fila).getAllByRole('cell').map((celda) => celda.textContent)).toEqual([
      'Hervidor de agua',
      'Producción',
      '35',
      '3',
      '4',
      '1',
    ]);
    expect(screen.getByText('Sin ensayo', { selector: 'dt' }).nextSibling).toHaveTextContent('7');
  });

  it('busca por nombre o código, y se combina con la fase', async () => {
    responder({ 'GET /api/proyectos': [p101, hervidor] });
    abrir('/');

    await userEvent.type(await screen.findByLabelText('Buscar'), 'HERVI');
    expect(codigos()).toEqual(['P-202']);
    expect(screen.getByText('Se ven 1 de 2 productos.')).toBeInTheDocument();

    await userEvent.selectOptions(screen.getByLabelText('Fase'), 'Diseño');
    expect(screen.getByText('Ningún producto cumple lo que buscas.')).toBeInTheDocument();
  });

  it('entra en los requisitos del producto elegido', async () => {
    responder({ 'GET /api/proyectos': [p101, hervidor], 'GET /api/proyectos/P-101/requisitos?': todos });
    abrir('/');

    await userEvent.click(await screen.findByRole('link', { name: 'P-101' }));

    expect(await screen.findByRole('heading', { name: 'Requisitos' })).toBeInTheDocument();
    expect(screen.getByText('P-101 · Tostadora de dos ranuras')).toBeInTheDocument();
  });

  it('avisa si el código no existe', async () => {
    responder({});
    abrir('/P-999/requisitos');

    expect(await screen.findByText('No hay ningún producto con el código P-999.')).toBeInTheDocument();
  });
});
