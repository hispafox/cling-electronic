export type Cobertura = 'ConEnsayo' | 'Parcial' | 'SinEnsayo';
export type Resultado = 'Pendiente' | 'Cumple' | 'NoCumple';
export type Gravedad = 'Bloquea' | 'Corregir' | 'Observacion';
export type Tipo = 'Contradiccion' | 'Hueco' | 'DudaTecnica';

export interface Recuento {
  total: number;
  conEnsayo: number;
  parcial: number;
  sinEnsayo: number;
}

export interface Proyecto {
  codigo: string;
  nombre: string;
  fase: string;
  recuento: Recuento;
  noCumplen: number;
  bloquean: number;
}

export interface RequisitoEnLista {
  numero: string;
  texto: string;
  origen: string;
  ensayo: string;
  cobertura: Cobertura;
  resultado: Resultado | null;
}

export interface ListaDeRequisitos {
  recuento: Recuento;
  origenes: string[];
  requisitos: RequisitoEnLista[];
}

export interface Filtros {
  cobertura: Cobertura | '';
  origen: string;
}

export interface Ensayo {
  id: number;
  metodo: string;
  resultado: Resultado;
  fecha: string | null;
  evidencia: string;
}

export interface Hallazgo {
  id: number;
  numero: string;
  frase: string;
  tipo: Tipo;
  gravedad: Gravedad;
  donde: string;
  queSeVe: string;
  pregunta: string;
  requisito: string | null;
  decision: string | null;
  decididoPor: string | null;
  decididoEl: string | null;
}

/** Como sale del formulario: lo que no se ha elegido va vacío, y el servidor dice qué falta. */
export interface HallazgoNuevo {
  frase: string;
  tipo: Tipo | null;
  gravedad: Gravedad | null;
  donde: string;
  queSeVe: string;
  pregunta: string;
  requisito: string;
}

export interface Ficha {
  numero: string;
  texto: string;
  origen: string;
  seccion: string;
  componentes: string;
  cobertura: Cobertura;
  queFalta: string;
  resultado: Resultado | null;
  ensayos: Ensayo[];
  hallazgosAbiertos: Hallazgo[];
}

/** Si el servidor rechaza algo, el error lleva su motivo, tal cual. */
async function pedir<T>(ruta: string, opciones?: RequestInit): Promise<T> {
  const respuesta = await fetch(`/api${ruta}`, opciones).catch(() => null);
  if (!respuesta?.ok) {
    const problema = await respuesta?.json().catch(() => null);
    throw new Error(problema?.detail ?? sinMotivo(respuesta?.status));
  }
  return respuesta.json();
}

function sinMotivo(estado?: number) {
  if (estado === 400) return 'El servidor no entiende alguno de los datos. Revísalos.';
  if (estado === 404) return 'No está en este proyecto.';
  return 'El servidor no contesta. Comprueba que está arrancado.';
}

const conCuerpo = (method: string, cuerpo: unknown): RequestInit => ({
  method,
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify(cuerpo),
});

const rutaDe = (codigo: string, numero: string) => `/proyectos/${codigo}/requisitos/${encodeURIComponent(numero)}`;

export const listarProyectos = () => pedir<Proyecto[]>('/proyectos');

export const importarMatriz = (codigo: string, fichero: File) =>
  pedir<Recuento>(`/proyectos/${codigo}/importar`, {
    method: 'POST',
    headers: { 'Content-Type': 'text/csv' },
    body: fichero,
  });

export function listarRequisitos(codigo: string, filtros: Filtros) {
  const puestos = new URLSearchParams(Object.entries(filtros).filter(([, valor]) => valor));
  return pedir<ListaDeRequisitos>(`/proyectos/${codigo}/requisitos?${puestos}`);
}

export const leerFicha = (codigo: string, numero: string) => pedir<Ficha>(rutaDe(codigo, numero));

export const cambiarCobertura = (codigo: string, numero: string, cambio: Pick<Ficha, 'cobertura' | 'queFalta'>) =>
  pedir<Ficha>(rutaDe(codigo, numero), conCuerpo('PUT', cambio));

export const añadirEnsayo = (codigo: string, numero: string, metodo: string) =>
  pedir<Ficha>(`${rutaDe(codigo, numero)}/ensayos`, conCuerpo('POST', { metodo }));

export const anotarEnsayo = (id: number, anotado: Pick<Ensayo, 'resultado' | 'fecha' | 'evidencia'>) =>
  pedir<Ficha>(`/ensayos/${id}`, conCuerpo('PUT', anotado));

export const listarHallazgos = (codigo: string) => pedir<Hallazgo[]>(`/proyectos/${codigo}/hallazgos`);

export const apuntarHallazgo = (codigo: string, nuevo: HallazgoNuevo) =>
  pedir<Hallazgo>(`/proyectos/${codigo}/hallazgos`, conCuerpo('POST', nuevo));

export const decidirHallazgo = (id: number, decision: string, persona: string) =>
  pedir<Hallazgo>(`/hallazgos/${id}/decision`, conCuerpo('PUT', { decision, persona }));
