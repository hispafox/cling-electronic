import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { leerFicha, type Ficha as DatosDeFicha } from '../api';
import Aviso from '../componentes/Aviso';
import Ensayos from '../componentes/Ensayos';
import Etiqueta from '../componentes/Etiqueta';
import FormularioCobertura from '../componentes/FormularioCobertura';
import { TEXTO } from '../textos';

export default function Ficha({ codigo }: { codigo: string }) {
  const { numero = '' } = useParams();
  const [ficha, setFicha] = useState<DatosDeFicha | null>(null);
  const [error, setError] = useState('');

  useEffect(() => {
    leerFicha(codigo, numero)
      .then(setFicha)
      .catch((e: Error) => setError(e.message));
  }, [codigo, numero]);

  if (!ficha)
    return (
      <>
        <Link to={`/${codigo}/requisitos`}>Volver a los requisitos</Link>
        {error ? <Aviso motivo={`${numero}: ${error}`} /> : <p role="status">Cargando la ficha…</p>}
      </>
    );

  return (
    <>
      <div className="titulo ficha">
        <div>
          <Link to={`/${codigo}/requisitos`}>Volver a los requisitos</Link>
          <h1>
            <span className="numero">{ficha.numero}</span> · {ficha.texto}
          </h1>
        </div>
        <Etiqueta valor={ficha.cobertura} />
      </div>

      <dl>
        <Dato nombre="De dónde sale" valor={ficha.origen} />
        <Dato nombre="Sección del diseño" valor={ficha.seccion} />
        <Dato nombre="Componentes" valor={ficha.componentes} />
        <Dato nombre="Resultado" valor={ficha.resultado ? TEXTO[ficha.resultado] : ''} />
      </dl>

      <div className="columnas">
        <section className="panel ancho">
          <Ensayos codigo={codigo} ficha={ficha} alGuardar={setFicha} />

          <h2>Hallazgos abiertos</h2>
          {ficha.hallazgosAbiertos.length === 0 && <p className="suave">No hay ninguno que afecte a este requisito.</p>}
          {ficha.hallazgosAbiertos.map((h) => (
            <Link key={h.id} to={`/${codigo}/revision?hallazgo=${h.numero}`} className="hallazgo">
              <span className="numero">{h.numero}</span> <span className="frase">{h.frase}</span>{' '}
              <Etiqueta valor={h.gravedad} />
            </Link>
          ))}
        </section>
        <FormularioCobertura codigo={codigo} ficha={ficha} alGuardar={setFicha} />
      </div>
    </>
  );
}

function Dato({ nombre, valor }: { nombre: string; valor: string }) {
  return (
    <div>
      <dt>{nombre}</dt>
      <dd>{valor || '—'}</dd>
    </div>
  );
}
