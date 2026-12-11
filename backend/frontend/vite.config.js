import { defineConfig } from 'vite';
export default defineConfig({
  server: { port: 5173, strictPort: true, proxy: { '/api': process.env.SAM_API_URL || 'http://localhost:5207' } },
  build: { outDir: '../obj/frontend-dist', emptyOutDir: true },
  esbuild: { jsx: 'automatic' }
});
