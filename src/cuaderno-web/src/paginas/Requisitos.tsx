import { useEffect, useRef, useState, type ChangeEvent } from 'react';
import { Link } from 'react-router-dom';
import { importarMatriz, listarRequisitos, type Filtros, type ListaDeRequisitos } from '../api';
import Aviso from '../componentes/Aviso';
import Etiqueta from '../componentes/Etiqueta';
import { TEXTO } from '../textos';
import { useEnvio } from '../useEnvio';

const SIN_FILTROS: Filtros = { cobertura: '', origen: '' };

const RECUENTO = [
  { cobertura: '', cifra: 'total', texto: 'Todos' },
  { cobertura: 'ConEnsayo', cifra: 'conEnsayo', texto: TEXTO.ConEnsayo },
  { cobertura: 'Parcial', cifra: 'parcial', texto: TEXTO.Parcial },
  { cobertura: 'SinEnsayo', cifra: 'sinEnsayo', texto: TEXTO.SinEnsayo },
] as const;

export default function Requisitos({ codigo }: { codigo: string }) {
  const [filtros, setFiltros] = useState(SIN_FILTROS);
  const [lista, setLista] = useState<ListaDeRequisitos | null>(null);
  const [error, setError] = useState('');
  const importacion = useEnvio();
  const fichero = useRef<HTMLInputElement>(null);

  useEffect(() => {
    // Si se cambia de filtro antes de que llegue la respuesta, la vieja se descarta.
    let vigente = true;
    listarRequisitos(codigo, filtros)
      .then((nueva) => vigente && setLista(nueva))
      .catch((e: Error) => vigente && setError(e.message));
    return () => {
      vigente = false;
    };
  }, [codigo, filtros]);

  function importar(evento: ChangeEvent<HTMLInputElement>) {
    const elegido = evento.target.files?.[0];
    evento.target.value = ''; // Para poder elegir otra vez el mismo fichero, ya corregido.
    if (!elegido) return;

    importacion.enviar(async () => {
      await importarMatriz(codigo, elegido);
      setFiltros({ ...SIN_FILTROS });
    });
  }

  return (
    <>
      <div className="titulo">
        <div>
          <h1>Requisitos</h1>
          <p>Pulsa un recuento para ver solo esos requisitos.</p>
        </div>
        <div className="botones">
          <input ref={fichero} type="file" accept=".csv" hidden aria-label="Matriz en CSV" onChange={importar} />
          <button type="button" onClick={() => fichero.current?.click()}>
            Importar matriz
          </button>
          {lista && lista.recuento.total > 0 && (
            <a className="boton principal" href={`/api/proyectos/${codigo}/matriz.xlsx`} download>
              Descargar Excel
            </a>
          )}
        </div>
      </div>

      <Aviso motivo={importacion.motivo || error} />
      {!lista && !error && <p role="status">Cargando los requisitos…</p>}
      {lista?.recuento.total === 0 && <SinRequisitos />}
      {lista && lista.recuento.total > 0 && (
        <>
          <div className="recuento" role="group" aria-label="Filtrar por cobertura">
            {RECUENTO.map(({ cobertura, cifra, texto }) => (
              <button
                key={cifra}
                type="button"
                aria-pressed={filtros.cobertura === cobertura}
                onClick={() => setFiltros({ ...filtros, cobertura })}
              >
                <span className="cifra">{lista.recuento[cifra]}</span> {texto}
              </button>
            ))}
          </div>

          <div className="filtro">
            <label htmlFor="origen">De dónde sale</label>
            <select id="origen" value={filtros.origen} onChange={(e) => setFiltros({ ...filtros, origen: e.target.value })}>
              <option value="">Todos los orígenes</option>
              {lista.origenes.map((origen) => (
                <option key={origen}>{origen}</option>
              ))}
            </select>
            <span role="status">{`Se ven ${lista.requisitos.length} de ${lista.recuento.total} requisitos.`}</span>
          </div>

          <Tabla codigo={codigo} requisitos={lista.requisitos} />
        </>
      )}
    </>
  );
}

function SinRequisitos() {
  return (
    <section className="panel">
      <h2>Todavía no hay requisitos</h2>
      <p>
        Pulsa «Importar matriz» y elige el fichero CSV. El de ejemplo está en este repositorio: <code>datos/matriz.csv</code>.
      </p>
      <p>
        Lleva un requisito por línea, con las columnas separadas por punto y coma. Si una línea está mal no entra ninguna, y
        aquí verás cuál es y por qué.
      </p>
    </section>
  );
}

function Tabla({ codigo, requisitos }: { codigo: string } & Pick<ListaDeRequisitos, 'requisitos'>) {
  if (requisitos.length === 0) return <p>Ningún requisito cumple los dos filtros a la vez.</p>;

  return (
    <div className="tabla">
      <table className="requisitos">
        <thead>
          <tr>
            <th scope="col">N.º</th>
            <th scope="col">Qué tiene que cumplir</th>
            <th scope="col">De dónde sale</th>
            <th scope="col">Ensayo que lo comprueba</th>
            <th scope="col">Cobertura</th>
            <th scope="col">Resultado</th>
          </tr>
        </thead>
        <tbody>
          {requisitos.map((r) => (
            <tr key={r.numero}>
              <th scope="row" className="numero">
                <Link to={`/${codigo}/requisitos/${encodeURIComponent(r.numero)}`}>{r.numero}</Link>
              </th>
              <td>{r.texto}</td>
              <td className="suave">{r.origen}</td>
              <td>{r.ensayo || 'Sin asignar'}</td>
              <td>
                <Etiqueta valor={r.cobertura} />
              </td>
              <td className="suave">{r.resultado ? TEXTO[r.resultado] : '—'}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
