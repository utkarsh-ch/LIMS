import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5163,
    proxy: {
      "/api": {
        /*target: "https://lims5000-qa.azurewebsites.net",*/
        target: "http://localhost:5051/",
        changeOrigin: true,
        secure: false,
      },
    },
  },
  build: {
    outDir: 'dist',
    sourcemap: false, // Disabled for faster builds
    // Set chunk size warning limit to 2MB (reasonable for large apps with AG-Grid)
    chunkSizeWarningLimit: 2000,
    rollupOptions: {
      output: {
        // Manual chunking to optimize bundle sizes and prevent Rollup issues
        manualChunks: {
          'react-vendor': ['react', 'react-dom', 'react-router-dom'],
          'heroui': ['@heroui/react', 'framer-motion'],
          'ag-grid': ['ag-grid-enterprise', 'ag-grid-react', 'ag-charts-react'],
          'query-state': ['@tanstack/react-query', 'zustand'],
          'utils': ['axios', 'date-fns', 'lucide-react']
        }
      }
    }
  }
})
