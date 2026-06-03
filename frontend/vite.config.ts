import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

export default defineConfig({
  plugins: [react()],
  server: {
    allowedHosts: ['09da-45-179-0-210.ngrok-free.app'],
    proxy: {
      '/api': {
        target: 'http://localhost:5098',
        changeOrigin: true,
      },
    },
  },
});
