import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

// Dev: React on :5173, /api calls are proxied to the ASP.NET Core API (Kestrel profile, port 5073).
export default defineConfig({
  plugins: [react()],
  server: { port: 5173, proxy: { '/api': { target: 'http://localhost:5073', changeOrigin: true } } },
  // Production build goes straight into the API's wwwroot so IIS Express serves UI + API together.
  build: { outDir: '../backend/StudentTeacher.Api/wwwroot', emptyOutDir: true }
});
