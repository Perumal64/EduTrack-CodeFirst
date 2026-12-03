import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';
export default defineConfig({
  plugins: [react()],
  base: '/edutrack/',
  server: { host: 'localhost', port: 5173, strictPort: true,
    proxy: { '/api': { target: 'https://localhost:7162', changeOrigin: true, secure: false } }
  }
});
