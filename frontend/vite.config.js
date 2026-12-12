import { defineConfig } from 'vite';
import { fileURLToPath } from 'node:url';

export default defineConfig({
  resolve: {
    alias: {
      '@': fileURLToPath(new URL('./src', import.meta.url)),
    },
  },
  server: {
    port: 5173,
    strictPort: true,
    proxy: {
      '/api': process.env.SAM_API_URL || 'http://localhost:5207',
    },
  },
  build: {
    outDir: '../backend/obj/frontend-dist',
    emptyOutDir: true,
  },
  esbuild: {
    jsx: 'automatic',
  },
});
