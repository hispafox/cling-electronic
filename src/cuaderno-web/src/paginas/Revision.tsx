import { useCallback, useEffect, useState } from 'react';
import { Link, useSearchParams } from 'react-router-dom';
import { listarHallazgos, type Hallazgo } from '../api';
import Aviso from '../componentes/Aviso';
import Etiqueta from '../componentes/Etiqueta';
import FormularioHallazgo from '../componentes/FormularioHallazgo';
import HallazgoElegido from '../componentes/HallazgoElegido';
import { fecha } from '../textos';

export default function Revision({ codigo }: { codigo: string }) {
  const [hallazgos, setHallazgos] = useState<Hallazgo[] | null>(null);
  const [error, setError] = useState('');
  const [apuntando, setApuntando] = useState(false);
  // El hallazgo elegido va en la dirección, para poder llegar a él desde la ficha.
  const [parametros, setParametros] = useSearchParams();

  const cargar = useCallback(
    () =>
      listarHallazgos(codigo)
        .then(setHallazgos)
        .catch((e: Error) => setError(e.message)),
    [codigo],
  );

  useEffect(() => {
    cargar();
  }, [cargar]);

  if (!hallazgos) return error ? <Aviso motivo={error} /> : <p role="status">Cargando los hallazgos…</p>;

  const sinDecidir = hallazgos.filter((h) => !h.decision).length;
  const elegido = apuntando ? undefined : (hallazgos.find((h) => h.numero === parametros.get('hallazgo')) ?? hallazgos[0]);

  async function apuntado(nuevo: Hallazgo) {
    await cargar();
    setParametros({ hallazgo: nuevo.numero });
    setApuntando(false);
  }

  return (
    <>
      <div className="titulo">
        <div>
          <h1>Revisión del diseño base</h1>
          <p>{`${hallazgos.length} hallazgos, ${sinDecidir} sin decidir. Los que bloquean van primero.`}</p>
        </div>
        <div className="botones">
          <button type="button" onClick={() => setApuntando(true)}>
            Apuntar hallazgo
          </button>
          <a className="boton principal" href={`/api/proyectos/${codigo}/revision.docx`} download>
            Descargar Word
          </a>
        </div>
      </div>
      <Aviso motivo={error} />

      <div className="columnas">
        <div className="tabla ancho">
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
                <tr key={h.id} className={h === elegido ? 'elegida' : undefined}>
                  <th scope="row" className="numero">
                    <Link
                      to={`?hallazgo=${h.numero}`}
                      aria-current={h === elegido ? 'true' : undefined}
                      onClick={() => setApuntando(false)}
                    >
                      {h.numero}
                    </Link>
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
        {apuntando && <FormularioHallazgo codigo={codigo} alGuardar={apuntado} alCancelar={() => setApuntando(false)} />}
        {elegido && <HallazgoElegido key={elegido.id} hallazgo={elegido} alDecidir={cargar} />}
      </div>
    </>
  );
}
