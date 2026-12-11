import { useState, type FormEvent } from 'react';
import { apuntarHallazgo, type Gravedad, type Hallazgo, type HallazgoNuevo, type Tipo } from '../api';
import { TEXTO } from '../textos';
import { useEnvio } from '../useEnvio';
import Aviso from './Aviso';

const TIPOS: Tipo[] = ['Contradiccion', 'Hueco', 'DudaTecnica'];
const GRAVEDADES: Gravedad[] = ['Bloquea', 'Corregir', 'Observacion'];

const VACIO: HallazgoNuevo = { frase: '', tipo: null, gravedad: null, donde: '', queSeVe: '', pregunta: '', requisito: '' };

interface Propiedades {
  codigo: string;
  alGuardar: (nuevo: Hallazgo) => Promise<void>;
  alCancelar: () => void;
}

export default function FormularioHallazgo({ codigo, alGuardar, alCancelar }: Propiedades) {
  const [datos, setDatos] = useState(VACIO);
  const { motivo, enviar } = useEnvio();

  const cambiar = (cambio: Partial<HallazgoNuevo>) => setDatos({ ...datos, ...cambio });

  function guardar(evento: FormEvent) {
    evento.preventDefault();
    enviar(async () => alGuardar(await apuntarHallazgo(codigo, datos)));
  }

  return (
    <form className="panel" onSubmit={guardar}>
      <h2>Hallazgo nuevo</h2>
      <label className="campo">
        Qué pasa, en una frase
        <input autoFocus value={datos.frase} onChange={(e) => cambiar({ frase: e.target.value })} />
      </label>
      <label className="campo">
        Tipo
        <select value={datos.tipo ?? ''} onChange={(e) => cambiar({ tipo: (e.target.value || null) as Tipo | null })}>
          <option value="">Elige uno</option>
          {TIPOS.map((tipo) => (
            <option key={tipo} value={tipo}>
              {TEXTO[tipo]}
            </option>
          ))}
        </select>
      </label>
      <label className="campo">
        Gravedad
        <select value={datos.gravedad ?? ''} onChange={(e) => cambiar({ gravedad: (e.target.value || null) as Gravedad | null })}>
          <option value="">Elige una</option>
          {GRAVEDADES.map((gravedad) => (
            <option key={gravedad} value={gravedad}>
              {TEXTO[gravedad]}
            </option>
          ))}
        </select>
      </label>
      <label className="campo">
        Dónde
        <input placeholder="Documento y sección" value={datos.donde} onChange={(e) => cambiar({ donde: e.target.value })} />
      </label>
      <label className="campo">
        Qué se ve
        <textarea rows={3} value={datos.queSeVe} onChange={(e) => cambiar({ queSeVe: e.target.value })} />
      </label>
      <label className="campo">
        Pregunta para el equipo
        <textarea rows={2} value={datos.pregunta} onChange={(e) => cambiar({ pregunta: e.target.value })} />
      </label>
      <label className="campo">
        Requisito al que afecta, si afecta a uno
        <input placeholder="R-08" value={datos.requisito} onChange={(e) => cambiar({ requisito: e.target.value })} />
      </label>
      <Aviso motivo={motivo} />
      <div className="botones">
        <button className="principal">Guardar hallazgo</button>
        <button type="button" onClick={alCancelar}>
          Cancelar
        </button>
      </div>
    </form>
  );
}
