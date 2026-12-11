import type { Cobertura, Gravedad, Resultado } from './api';

export const TEXTO: Record<Cobertura | Resultado | Gravedad, string> = {
  ConEnsayo: 'Con ensayo',
  Parcial: 'Parcial',
  SinEnsayo: 'Sin ensayo',
  Pendiente: 'Pendiente',
  Cumple: 'Cumple',
  NoCumple: 'No cumple',
  Bloquea: 'Bloquea',
  Corregir: 'Corregir',
  Observacion: 'Observación',
};

const formato = new Intl.DateTimeFormat('es-ES', { day: '2-digit', month: '2-digit', year: 'numeric' });

/** Un día suelto, «2026-12-11», se lee como hora local para que no salga el día anterior. */
export const fecha = (texto: string) => formato.format(new Date(texto.length === 10 ? `${texto}T00:00` : texto));
