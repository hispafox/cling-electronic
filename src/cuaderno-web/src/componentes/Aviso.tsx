/** El motivo de un error. No ocupa nada si no hay ninguno. */
export default function Aviso({ motivo }: { motivo: string }) {
  return motivo ? (
    <p role="alert" className="aviso">
      {motivo}
    </p>
  ) : null;
}
