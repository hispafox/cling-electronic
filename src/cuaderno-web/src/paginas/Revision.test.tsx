import { screen } from '@testing-library/react';
import { expect, it } from 'vitest';
import type { Hallazgo } from '../api';
import { abrir, r08, responder } from '../servidor-falso';

it('la revisión enseña cada hallazgo con su decisión, si la tiene', async () => {
  const decidido: Hallazgo = {
    id: 8,
    numero: 'H-08',
    frase: 'El relé del escandallo no es el del diseño',
    gravedad: 'Observacion',
    decision: 'Se acepta',
    decididoPor: 'Compras',
    decididoEl: '2026-12-11T10:00:00+01:00',
  };
  responder({ 'GET /api/proyectos/P-101/hallazgos': [...r08.hallazgosAbiertos, decidido] });
  abrir('/revision');

  expect(await screen.findByText('2 hallazgos, 1 sin decidir. Los que bloquean van primero.')).toBeInTheDocument();
  expect(screen.getByRole('row', { name: /H-04 .* Corregir Sin decidir/ })).toBeInTheDocument();
  expect(screen.getByRole('row', { name: /H-08 .* Observación Se acepta · Compras · 11\/12\/2026/ })).toBeInTheDocument();
});
