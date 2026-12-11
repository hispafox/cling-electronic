import { useState, type FormEvent } from 'react';
import { cambiarCobertura, type Cobertura, type Ficha } from '../api';
import { TEXTO } from '../textos';
import { useEnvio } from '../useEnvio';
import Aviso from './Aviso';

const COBERTURAS: Cobertura[] = ['ConEnsayo', 'Parcial', 'SinEnsayo'];

interface Propiedades {
  codigo: string;
  ficha: Ficha;
  alGuardar: (ficha: Ficha) => void;
}

export default function FormularioCobertura({ codigo, ficha, alGuardar }: Propiedades) {
  const [cobertura, setCobertura] = useState(ficha.cobertura);
  const [queFalta, setQueFalta] = useState(ficha.queFalta);
  const [guardado, setGuardado] = useState(false);
  const { motivo, enviar } = useEnvio();

  function guardar(evento: FormEvent) {
    evento.preventDefault();
    enviar(async () => {
      alGuardar(await cambiarCobertura(codigo, ficha.numero, { cobertura, queFalta }));
      setGuardado(true);
    });
  }

  return (
    <form className="panel" onSubmit={guardar} onChange={() => setGuardado(false)}>
      <h2>Cobertura</h2>
      <fieldset>
        <legend>¿Lo comprueba algún ensayo?</legend>
        {COBERTURAS.map((opcion) => (
          <label key={opcion} className="opcion">
            <input type="radio" name="cobertura" checked={cobertura === opcion} onChange={() => setCobertura(opcion)} />
            {TEXTO[opcion]}
          </label>
        ))}
      </fieldset>
      <div>
        <label className="campo">
          Qué falta
          <textarea rows={3} value={queFalta} onChange={(e) => setQueFalta(e.target.value)} aria-describedby="ayuda-falta" />
        </label>
        <p id="ayuda-falta" className="ayuda">
          Hace falta en los requisitos parciales.
        </p>
      </div>
      <Aviso motivo={motivo} />
      <button className="principal">Guardar cambios</button>
      <p role="status" className="ayuda">
        {guardado && 'Cambios guardados.'}
      </p>
    </form>
  );
}
