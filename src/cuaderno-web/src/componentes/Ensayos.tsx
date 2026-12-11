import { useState, type FormEvent } from 'react';
import { añadirEnsayo, anotarEnsayo, type Ensayo, type Ficha, type Resultado } from '../api';
import { fecha, TEXTO } from '../textos';
import { useEnvio } from '../useEnvio';
import Aviso from './Aviso';

interface Propiedades {
  codigo: string;
  ficha: Ficha;
  alGuardar: (ficha: Ficha) => void;
}

export default function Ensayos({ codigo, ficha, alGuardar }: Propiedades) {
  /** El formulario abierto: el de un ensayo nuevo, el de anotar uno que ya está o ninguno. */
  const [abierto, setAbierto] = useState<'nuevo' | Ensayo | null>(null);

  function guardado(nueva: Ficha) {
    alGuardar(nueva);
    setAbierto(null);
  }

  return (
    <>
      <div className="titulo">
        <h2>Ensayos</h2>
        <button type="button" onClick={() => setAbierto('nuevo')}>
          Añadir ensayo
        </button>
      </div>

      {ficha.ensayos.length === 0 ? (
        <p className="suave">Todavía no tiene ningún ensayo.</p>
      ) : (
        <div className="tabla">
          <table className="ensayos">
            <thead>
              <tr>
                <th scope="col">Método</th>
                <th scope="col">Fecha</th>
                <th scope="col">Resultado</th>
                <th scope="col">Evidencia</th>
                <th scope="col">Anotar</th>
              </tr>
            </thead>
            <tbody>
              {ficha.ensayos.map((ensayo) => (
                <tr key={ensayo.id}>
                  <th scope="row">{ensayo.metodo}</th>
                  <td className="suave">{ensayo.fecha ? fecha(ensayo.fecha) : 'Sin hacer'}</td>
                  <td>{TEXTO[ensayo.resultado]}</td>
                  <td className="suave">
                    <Evidencia texto={ensayo.evidencia} />
                  </td>
                  <td>
                    <button type="button" aria-label={`Anotar el resultado de ${ensayo.metodo}`} onClick={() => setAbierto(ensayo)}>
                      Anotar
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {abierto === 'nuevo' && (
        <EnsayoNuevo codigo={codigo} numero={ficha.numero} alGuardar={guardado} alCancelar={() => setAbierto(null)} />
      )}
      {abierto && abierto !== 'nuevo' && (
        <AnotarResultado key={abierto.id} ensayo={abierto} alGuardar={guardado} alCancelar={() => setAbierto(null)} />
      )}
    </>
  );
}

/** Un enlace se puede pulsar; lo demás es texto. */
function Evidencia({ texto }: { texto: string }) {
  if (/^https?:\/\//.test(texto)) return <a href={texto}>{texto}</a>;
  return <>{texto || 'Sin adjuntar'}</>;
}

interface DeFormulario {
  alGuardar: (ficha: Ficha) => void;
  alCancelar: () => void;
}

function EnsayoNuevo({ codigo, numero, alGuardar, alCancelar }: DeFormulario & { codigo: string; numero: string }) {
  const [metodo, setMetodo] = useState('');
  const { motivo, enviar } = useEnvio();

  function guardar(evento: FormEvent) {
    evento.preventDefault();
    enviar(async () => alGuardar(await añadirEnsayo(codigo, numero, metodo)));
  }

  return (
    <form className="formulario" onSubmit={guardar}>
      <h3>Ensayo nuevo</h3>
      <label className="campo">
        Cómo se hace
        <input autoFocus value={metodo} onChange={(e) => setMetodo(e.target.value)} />
      </label>
      <Aviso motivo={motivo} />
      <Botones texto="Guardar ensayo" alCancelar={alCancelar} />
    </form>
  );
}

function AnotarResultado({ ensayo, alGuardar, alCancelar }: DeFormulario & { ensayo: Ensayo }) {
  const [resultado, setResultado] = useState(ensayo.resultado);
  const [dia, setDia] = useState(ensayo.fecha ?? '');
  const [evidencia, setEvidencia] = useState(ensayo.evidencia);
  const { motivo, enviar } = useEnvio();

  function guardar(evento: FormEvent) {
    evento.preventDefault();
    enviar(async () => alGuardar(await anotarEnsayo(ensayo.id, { resultado, fecha: dia || null, evidencia })));
  }

  return (
    <form className="formulario" onSubmit={guardar}>
      <h3>{ensayo.metodo}</h3>
      <label className="campo">
        Resultado
        <select autoFocus value={resultado} onChange={(e) => setResultado(e.target.value as Resultado)}>
          <option value="Pendiente">{TEXTO.Pendiente}</option>
          <option value="Cumple">{TEXTO.Cumple}</option>
          <option value="NoCumple">{TEXTO.NoCumple}</option>
        </select>
      </label>
      <label className="campo">
        Fecha
        <input type="date" value={dia} onChange={(e) => setDia(e.target.value)} />
      </label>
      <label className="campo">
        Evidencia, como texto o como enlace
        <input value={evidencia} onChange={(e) => setEvidencia(e.target.value)} />
      </label>
      <Aviso motivo={motivo} />
      <Botones texto="Guardar resultado" alCancelar={alCancelar} />
    </form>
  );
}

function Botones({ texto, alCancelar }: { texto: string; alCancelar: () => void }) {
  return (
    <div className="botones">
      <button className="principal">{texto}</button>
      <button type="button" onClick={alCancelar}>
        Cancelar
      </button>
    </div>
  );
}
