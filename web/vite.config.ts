import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// En desarrollo (npm run dev) el navegador habla solo con Vite, y Vite reenvía /api/* al Gateway
// quitando el prefijo. Así no hace falta CORS: para el navegador, la web y la API tienen el mismo origen.
// En Docker hace lo mismo nginx (ver nginx.conf).
const gateway = process.env.GATEWAY_URL ?? 'http://localhost:5000'

export default defineConfig({
  plugins: [react()],
  server: {
    port: 3000,
    proxy: {
      '/api': {
        target: gateway,
        rewrite: (ruta) => ruta.replace(/^\/api/, ''),
      },
    },
  },
})
