import { render } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import { vi } from 'vitest';
import App from './App';
import type { Ficha, ListaDeRequisitos, Proyecto, RequisitoEnLista } from './api';

type Respuesta = unknown | (() => Response);

export const p101: Proyecto = {
  codigo: 'P-101',
  nombre: 'Tostadora de dos ranuras',
  fase: 'Diseño',
  recuento: { total: 15, conEnsayo: 8, parcial: 3, sinEnsayo: 4 },
  noCumplen: 0,
  bloquean: 2,
};

/** Contesta a cada «MÉTODO ruta» con su respuesta. Lo que no está en la lista es un servidor apagado. */
export function responder(rutas: Record<string, Respuesta>) {
  const todas: Record<string, Respuesta> = {
    'GET /api/proyectos': [p101],
    ...rutas,
  };
  const fetchFalso = vi.fn(async (url: string, opciones?: RequestInit) => {
    const respuesta = todas[`${opciones?.method ?? 'GET'} ${decodeURIComponent(url)}`];
    if (respuesta === undefined) return new Response('', { status: 500 });
    return typeof respuesta === 'function' ? respuesta() : Response.json(respuesta);
  });
  vi.stubGlobal('fetch', fetchFalso);
  return fetchFalso;
}

/** Un 400 como los del servidor. */
export const rechazo = (detail: string) => () => Response.json({ title: 'No se puede guardar', detail }, { status: 400 });

export const abrir = (ruta: string) =>
  render(
    <MemoryRouter initialEntries={[ruta]}>
      <App />
    </MemoryRouter>,
  );

const requisito = (numero: string, texto: string, origen: string, cambios: Partial<RequisitoEnLista> = {}): RequisitoEnLista => ({
  numero,
  texto,
  origen,
  ensayo: '',
  cobertura: 'SinEnsayo',
  resultado: null,
  ...cambios,
});

const potencia = requisito('R-07', '900 W con las dos caras y 450 W con una, a 230 V', 'Decisión de diseño', {
  ensayo: 'Potencia y corriente',
  cobertura: 'ConEnsayo',
  resultado: 'Pendiente',
});
export const sinEnsayo = [
  requisito('R-05', 'Al terminar se enciende una luz', 'Lo pidió el grupo'),
  requisito('R-06', 'El botón de cancelar suelta el carro de inmediato', 'Decisión de diseño'),
  requisito('R-11', 'Con el carro arriba quedan cortados la fase y el neutro', 'Seguridad'),
  requisito('R-14', 'La bandeja recogemigas se puede sacar', 'Seguridad'),
];

export const listaDe = (requisitos: RequisitoEnLista[]): ListaDeRequisitos => ({
  recuento: { total: 15, conEnsayo: 8, parcial: 3, sinEnsayo: 4 },
  origenes: ['Decisión de diseño', 'Lo pidió el grupo', 'Seguridad'],
  requisitos,
});

export const todos = listaDe([...sinEnsayo, potencia]);

export const listaVacia: ListaDeRequisitos = {
  recuento: { total: 0, conEnsayo: 0, parcial: 0, sinEnsayo: 0 },
  origenes: [],
  requisitos: [],
};

export const r08: Ficha = {
  numero: 'R-08',
  texto: 'Ningún ciclo pasa de 240 s, se elija lo que se elija',
  origen: 'Seguridad',
  seccion: '7.2',
  componentes: 'U3',
  cobertura: 'Parcial',
  queFalta: 'Falta probar el nivel 7 con pan grande',
  resultado: 'Pendiente',
  ensayos: [{ id: 7, metodo: 'Funcionamiento anormal', resultado: 'Pendiente', fecha: null, evidencia: '' }],
  hallazgosAbiertos: [
    {
      id: 4,
      numero: 'H-04',
      frase: 'El nivel 7 con pan grande choca con el tiempo máximo',
      tipo: 'Contradiccion',
      gravedad: 'Corregir',
      donde: 'diseño, 2.2 y 7.2',
      queSeVe: 'El nivel 7 llega a 240 s, y ningún ciclo puede pasar de 240 s.',
      pregunta: '¿Se baja el nivel 7 o se sube el máximo?',
      requisito: 'R-08',
      decision: null,
      decididoPor: null,
      decididoEl: null,
    },
  ],
};
