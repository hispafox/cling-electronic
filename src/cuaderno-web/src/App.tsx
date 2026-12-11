import { useEffect, useState } from 'react';
import { Navigate, NavLink, Route, Routes } from 'react-router-dom';
import { listarProyectos, type Proyecto } from './api';
import Aviso from './componentes/Aviso';
import Requisitos from './paginas/Requisitos';
import Revision from './paginas/Revision';

export default function App() {
  const [proyecto, setProyecto] = useState<Proyecto | null>(null);
  const [error, setError] = useState('');

  useEffect(() => {
    listarProyectos()
      .then(([primero]) => setProyecto(primero))
      .catch((e: Error) => setError(e.message));
  }, []);

  return (
    <>
      <header className="cabecera">
        <div>
          <strong>Cuaderno de proyecto</strong>
          {proyecto && <span>{`${proyecto.codigo} · ${proyecto.nombre}`}</span>}
        </div>
        <nav aria-label="Pantallas">
          <NavLink to="/requisitos" end>
            Requisitos
          </NavLink>
          <NavLink to="/revision">Revisión</NavLink>
        </nav>
      </header>
      <main>
        <Aviso motivo={error} />
        {!proyecto && !error && <p role="status">Cargando el proyecto…</p>}
        {proyecto && (
          <Routes>
            <Route path="/requisitos" element={<Requisitos codigo={proyecto.codigo} />} />
            <Route path="/revision" element={<Revision codigo={proyecto.codigo} />} />
            <Route path="*" element={<Navigate to="/requisitos" replace />} />
          </Routes>
        )}
      </main>
    </>
  );
}
