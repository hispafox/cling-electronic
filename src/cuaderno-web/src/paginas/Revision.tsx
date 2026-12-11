import { useEffect, useState } from 'react';
import { listarHallazgos, type Hallazgo } from '../api';
import Aviso from '../componentes/Aviso';
import Etiqueta from '../componentes/Etiqueta';
import { fecha } from '../textos';

export default function Revision({ codigo }: { codigo: string }) {
  const [hallazgos, setHallazgos] = useState<Hallazgo[] | null>(null);
  const [error, setError] = useState('');

  useEffect(() => {
    listarHallazgos(codigo)
      .then(setHallazgos)
      .catch((e: Error) => setError(e.message));
  }, [codigo]);

  if (!hallazgos) return error ? <Aviso motivo={error} /> : <p role="status">Cargando los hallazgos…</p>;

  const sinDecidir = hallazgos.filter((h) => !h.decision).length;

  return (
    <>
      <div className="titulo">
        <div>
          <h1>Revisión del diseño base</h1>
          <p>{`${hallazgos.length} hallazgos, ${sinDecidir} sin decidir. Los que bloquean van primero.`}</p>
        </div>
      </div>

      <div className="tabla">
        <table className="hallazgos">
          <thead>
            <tr>
              <th scope="col">N.º</th>
              <th scope="col">Hallazgo</th>
              <th scope="col">Gravedad</th>
              <th scope="col">Decisión</th>
            </tr>
          </thead>
          <tbody>
            {hallazgos.map((h) => (
              <tr key={h.id}>
                <th scope="row" className="numero">
                  {h.numero}
                </th>
                <td>{h.frase}</td>
                <td>
                  <Etiqueta valor={h.gravedad} />
                </td>
                <td className="suave">
                  {h.decision ? `${h.decision} · ${h.decididoPor} · ${fecha(h.decididoEl!)}` : 'Sin decidir'}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </>
  );
}
