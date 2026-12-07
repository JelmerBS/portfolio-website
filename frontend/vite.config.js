import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    // Verzoeken naar /api stuurt Vite door naar de ASP.NET Core-API.
    // Zo komt voor de browser alles van één adres: geen CORS-problemen en de cookie werkt.
    proxy: {
      '/api': {
        target: 'http://localhost:5080',
        changeOrigin: true,
      },
    },
  },
})