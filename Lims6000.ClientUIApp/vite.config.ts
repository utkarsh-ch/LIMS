import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  base: '/client/',
  server: {
    port: 3000,
    open: true
  },
  build: {
    outDir: 'dist',
    sourcemap: false, // Disabled for faster builds
    // Set chunk size warning limit to 2MB (reasonable for admin apps)
    chunkSizeWarningLimit: 2000,
    rollupOptions: {
      output: {
        // Ensure React loads first by not splitting it into chunks
        manualChunks: {
          'react-vendor': ['react', 'react-dom', 'react-router-dom'],
          'antd': ['antd'],
          'antd-icons': ['@ant-design/icons'],
          'utils': ['axios', 'dayjs']
        }
      }
    }
  }
})