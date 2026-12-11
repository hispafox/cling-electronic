import { useState, type FormEvent } from 'react';
import { decidirHallazgo, type Hallazgo } from '../api';
import { fecha, TEXTO } from '../textos';
import { useEnvio } from '../useEnvio';
import Aviso from './Aviso';
import Etiqueta from './Etiqueta';

const DECISIONES = ['Se cambia el diseño', 'Se cambia el requisito', 'Se acepta'];

interface Propiedades {
  hallazgo: Hallazgo;
  alDecidir: () => Promise<void>;
}

export default function HallazgoElegido({ hallazgo, alDecidir }: Propiedades) {
  return (
    <section className="panel detalle" aria-label={`Hallazgo ${hallazgo.numero}`}>
      <div className="titulo">
        <span className="numero">{hallazgo.numero}</span>
        <Etiqueta valor={hallazgo.gravedad} />
      </div>
      <h2>{hallazgo.frase}</h2>
      <dl>
        <div>
          <dt>Tipo</dt>
          <dd>{TEXTO[hallazgo.tipo]}</dd>
        </div>
        <div>
          <dt>Dónde</dt>
          <dd>{hallazgo.donde}</dd>
        </div>
        <div>
          <dt>Qué se ve</dt>
          <dd>{hallazgo.queSeVe}</dd>
        </div>
        <div>
          <dt>Pregunta para el equipo</dt>
          <dd className="pregunta">{hallazgo.pregunta}</dd>
        </div>
        {hallazgo.decision && (
          <div>
            <dt>Decisión</dt>
            <dd>{hallazgo.decision}</dd>
            <dd>{`${hallazgo.decididoPor} · ${fecha(hallazgo.decididoEl!)}`}</dd>
          </div>
        )}
      </dl>
      {!hallazgo.decision && <Decidir id={hallazgo.id} alDecidir={alDecidir} />}
    </section>
  );
}

function Decidir({ id, alDecidir }: { id: number; alDecidir: () => Promise<void> }) {
  const [decision, setDecision] = useState('');
  const [persona, setPersona] = useState('');
  const { motivo, enviar } = useEnvio();

  function guardar(evento: FormEvent) {
    evento.preventDefault();
    enviar(async () => {
      await decidirHallazgo(id, decision, persona);
      await alDecidir();
    });
  }

  return (
    <form onSubmit={guardar}>
      <label className="campo">
        Decisión
        <select value={decision} onChange={(e) => setDecision(e.target.value)}>
          <option value="">Elige una</option>
          {DECISIONES.map((opcion) => (
            <option key={opcion}>{opcion}</option>
          ))}
        </select>
      </label>
      <label className="campo">
        Quién decide
        <input placeholder="Nombre y área" value={persona} onChange={(e) => setPersona(e.target.value)} />
      </label>
      <Aviso motivo={motivo} />
      <button className="principal">Guardar decisión</button>
    </form>
  );
}
