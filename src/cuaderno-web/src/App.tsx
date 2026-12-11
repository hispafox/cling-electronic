import { useEffect, useState } from 'react';
import { NavLink, Route, Routes, useMatch, useParams } from 'react-router-dom';
import { listarProyectos, type Proyecto } from './api';
import Aviso from './componentes/Aviso';
import Ficha from './paginas/Ficha';
import Productos from './paginas/Productos';
import Requisitos from './paginas/Requisitos';
import Revision from './paginas/Revision';

export default function App() {
  const [proyectos, setProyectos] = useState<Proyecto[] | null>(null);
  const [error, setError] = useState('');
  const codigo = useMatch('/:codigo/*')?.params.codigo;
  const enFicha = useMatch('/:codigo/requisitos/:numero');
  const proyecto = proyectos?.find((p) => p.codigo === codigo);

  // Se vuelve a pedir al cambiar de producto, para que la lista enseñe lo que se acaba de guardar.
  useEffect(() => {
    listarProyectos()
      .then(setProyectos)
      .catch((e: Error) => setError(e.message));
  }, [codigo]);

  return (
    <>
      <header className="cabecera">
        <div>
          <strong>Cuaderno de proyecto</strong>
          <span>{proyecto ? `${proyecto.codigo} · ${proyecto.nombre}` : 'Línea de electrodomésticos'}</span>
        </div>
        <nav aria-label="Pantallas">
          <NavLink to="/" end>
            Productos
          </NavLink>
          {proyecto && (
            <>
              <NavLink to={`/${proyecto.codigo}/requisitos`} end>
                Requisitos
              </NavLink>
              {enFicha && <NavLink to={enFicha.pathname}>Ficha</NavLink>}
              <NavLink to={`/${proyecto.codigo}/revision`}>Revisión</NavLink>
            </>
          )}
        </nav>
      </header>
      <main>
        <Aviso motivo={error} />
        {!proyectos && !error && <p role="status">Cargando los productos…</p>}
        {proyectos && !codigo && <Productos proyectos={proyectos} />}
        {proyectos && codigo && !proyecto && <p>{`No hay ningún producto con el código ${codigo}.`}</p>}
        {proyecto && (
          <Routes>
            <Route path="/:codigo/requisitos" element={<DelProducto pantalla={Requisitos} />} />
            <Route path="/:codigo/requisitos/:numero" element={<DelProducto pantalla={Ficha} />} />
            <Route path="/:codigo/revision" element={<DelProducto pantalla={Revision} />} />
            <Route path="*" element={<p>Esta pantalla no existe.</p>} />
          </Routes>
        )}
      </main>
    </>
  );
}

/** Cada producto empieza con su pantalla limpia, sin los filtros del anterior. */
function DelProducto({ pantalla: Pantalla }: { pantalla: (props: { codigo: string }) => React.ReactNode }) {
  const { codigo = '' } = useParams();
  return <Pantalla key={codigo} codigo={codigo} />;
}
