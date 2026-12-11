import { useState } from 'react';

/** Manda algo al servidor y se queda con el motivo si lo rechaza. */
export function useEnvio() {
  const [motivo, setMotivo] = useState('');

  async function enviar(accion: () => Promise<void>) {
    setMotivo('');
    try {
      await accion();
    } catch (error) {
      setMotivo((error as Error).message);
    }
  }

  return { motivo, enviar };
}
