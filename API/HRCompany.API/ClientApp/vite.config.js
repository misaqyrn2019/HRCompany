import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      '/api': 'https://localhost:7181',
      '/swagger': 'https://localhost:7181'
    }
  },
  build: {
    outDir: '../wwwroot',
    emptyOutDir: true
  }
});
