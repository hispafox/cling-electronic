import { useState } from 'react';
import { Link } from 'react-router-dom';
import type { Proyecto } from '../api';

const suma = (proyectos: Proyecto[], cifra: (p: Proyecto) => number) => proyectos.reduce((total, p) => total + cifra(p), 0);

export default function Productos({ proyectos }: { proyectos: Proyecto[] }) {
  const [texto, setTexto] = useState('');
  const [fase, setFase] = useState('');

  const fases = [...new Set(proyectos.map((p) => p.fase))].sort();
  const buscado = texto.trim().toLowerCase();
  const visibles = proyectos.filter(
    (p) => (!fase || p.fase === fase) && `${p.codigo} ${p.nombre}`.toLowerCase().includes(buscado),
  );

  return (
    <>
      <div className="titulo">
        <div>
          <h1>Productos</h1>
          <p>Cómo va cada uno. Entra en un producto para ver sus requisitos.</p>
        </div>
      </div>

      <dl>
        <Cifra nombre="Requisitos" valor={suma(visibles, (p) => p.recuento.total)} />
        <Cifra nombre="Sin ensayo" valor={suma(visibles, (p) => p.recuento.sinEnsayo)} />
        <Cifra nombre="No cumplen" valor={suma(visibles, (p) => p.noCumplen)} />
        <Cifra nombre="Hallazgos que bloquean" valor={suma(visibles, (p) => p.bloquean)} />
      </dl>

      <div className="filtro">
        <label htmlFor="buscar">Buscar</label>
        <input id="buscar" type="search" value={texto} onChange={(e) => setTexto(e.target.value)} />
        <label htmlFor="fase">Fase</label>
        <select id="fase" value={fase} onChange={(e) => setFase(e.target.value)}>
          <option value="">Todas las fases</option>
          {fases.map((f) => (
            <option key={f}>{f}</option>
          ))}
        </select>
        <span role="status">{`Se ven ${visibles.length} de ${proyectos.length} productos.`}</span>
      </div>

      {visibles.length === 0 ? (
        <p>Ningún producto cumple lo que buscas.</p>
      ) : (
        <div className="tabla">
          <table className="productos">
            <thead>
              <tr>
                <th scope="col">Código</th>
                <th scope="col">Producto</th>
                <th scope="col">Fase</th>
                <th scope="col">Requisitos</th>
                <th scope="col">Sin ensayo</th>
                <th scope="col">No cumplen</th>
                <th scope="col">Bloquean</th>
              </tr>
            </thead>
            <tbody>
              {visibles.map((p) => (
                <tr key={p.codigo}>
                  <th scope="row" className="numero">
                    <Link to={`/${p.codigo}/requisitos`}>{p.codigo}</Link>
                  </th>
                  <td>{p.nombre}</td>
                  <td className="suave">{p.fase}</td>
                  <td className="numero">{p.recuento.total}</td>
                  <td className="numero">{p.recuento.sinEnsayo}</td>
                  <td className="numero">{p.noCumplen}</td>
                  <td className="numero">{p.bloquean}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </>
  );
}

function Cifra({ nombre, valor }: { nombre: string; valor: number }) {
  return (
    <div>
      <dt>{nombre}</dt>
      <dd>{valor.toLocaleString('es-ES')}</dd>
    </div>
  );
}
