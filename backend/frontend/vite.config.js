import { defineConfig } from 'vite';
export default defineConfig({
  server: { port: 5173, strictPort: true, proxy: { '/api': 'http://localhost:5207' } },
  build: { outDir: 'dist' },
  esbuild: { jsx: 'automatic' }
});
