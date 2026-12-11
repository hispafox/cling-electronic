/// <reference types="vitest/config" />
import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    // El servidor va por HTTPS con el certificado de desarrollo de .NET, por eso «secure: false».
    proxy: {
      '/api': { target: 'https://localhost:5001', secure: false },
    },
  },
  test: {
    environment: 'jsdom',
    setupFiles: './src/preparar-pruebas.ts',
  },
});
