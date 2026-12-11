import type { Cobertura, Gravedad } from '../api';
import { TEXTO } from '../textos';

export default function Etiqueta({ valor }: { valor: Cobertura | Gravedad }) {
  return <span className={`etiqueta ${valor}`}>{TEXTO[valor]}</span>;
}
