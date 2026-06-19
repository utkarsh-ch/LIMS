// src/config/appConfig.ts

// Determine API base URL based on environment
const getApiBaseUrl = () => {
  // In production (when built with Vite), use relative path
  if (import.meta.env.PROD) {
    return '/api';
  }
  // In development, use localhost with IIS Express port
  return 'https://localhost:50511/api';
};

const appConfig = {
  // API Configuration
  api: {
    baseUrl: getApiBaseUrl(),
  },
};

export default appConfig;
