// src/api/client.ts
import axios from 'axios';

import appConfig from '../config/appConfig';
import { API_TIMEOUT, ERROR_MESSAGES } from '../config/constants';

// Create an axios instance with default configuration - updated baseURL
const baseURL = appConfig.api.baseUrl; // This points to '/api'

const apiClient = axios.create({
  baseURL,
  headers: {
    'Content-Type': 'application/json',
  },
  timeout: API_TIMEOUT,
});

// Set up authentication header immediately if token exists
const initToken = localStorage.getItem('auth_token');
if (initToken) {
  apiClient.defaults.headers.common['Authorization'] = `Bearer ${initToken}`;
}

// Function to get current lab context
// We can use a simple lazy import to avoid circular dependency issues
const getCurrentLabContext = () => {
  try {
    const currentLabIdStr = localStorage.getItem('current_lab_id');
    const userLabsJson = localStorage.getItem('user_labs');
    
    if (userLabsJson) {
      const userLabs = JSON.parse(userLabsJson);
      
      // If we have a current lab ID, find that specific lab AND verify user still has access
      if (currentLabIdStr) {
        const currentLabId = parseInt(currentLabIdStr, 10);
        const currentLab = userLabs.find((lab: any) => lab.labId === currentLabId);
        if (currentLab) {
          return currentLab;
        }
      }
      
      // Fall back to default lab if no current lab is set or current lab not accessible
      const defaultLab = userLabs.find((lab: any) => lab.isDefaultLab);
      if (defaultLab) {
        return defaultLab;
      }
      
      // If no default lab, use the first available lab
      if (userLabs.length > 0) {
        return userLabs[0];
      }
    }
  } catch (error) {
  }
  return null;
};

// Request interceptor to add lab context headers
apiClient.interceptors.request.use(
  config => {
    // Skip lab context for auth-related endpoints that don't require it
    const isAuthEndpoint = config.url?.includes('/auth/') ||
                          config.url?.includes('/FetchUserLabRss');

    if (isAuthEndpoint) {
      return config;
    }

    const currentLab = getCurrentLabContext();

    if (currentLab) {
      // Add lab ID and state ID as headers
      const labId = currentLab.labId.toString();
      const stateId = currentLab.stateId.toString();

      // Ensure headers object exists
      if (!config.headers) {
        config.headers = {};
      }

      config.headers['X-Lab-Id'] = labId;
      config.headers['X-State-Id'] = stateId;
    }

    return config;
  },
  error => {
    return Promise.reject(error);
  }
);

// Response interceptor for handling errors consistently
apiClient.interceptors.response.use(
  response => {
    return response;
  },
  error => {
    
    // Handle 401 Unauthorized errors
    if (error.response && error.response.status === 401) {
      // Use proper logout to clear all authentication data consistently
      // Import authService to avoid circular dependency by using localStorage directly
      localStorage.removeItem('auth_token');
      localStorage.removeItem('user_info');
      localStorage.removeItem('user_labs');
      localStorage.removeItem('current_lab_id');
      
      // Remove authorization header
      delete apiClient.defaults.headers.common['Authorization'];

      // Only redirect if we're not already on the login page
      if (!window.location.pathname.includes('/login')) {
        window.location.href = '/client/login';
      }
    }

    // Handle other common errors
    let errorMessage = ERROR_MESSAGES.UNKNOWN_ERROR;

    if (error.response) {
      // The request was made and the server responded with a status code
      switch (error.response.status) {
        case 400:
          errorMessage = error.response.data?.message || ERROR_MESSAGES.VALIDATION_ERROR;
          break;
        case 403:
          errorMessage = ERROR_MESSAGES.FORBIDDEN;
          break;
        case 404:
          errorMessage = ERROR_MESSAGES.NOT_FOUND;
          break;
        case 500:
          errorMessage = ERROR_MESSAGES.SERVER_ERROR;
          break;
      }
    } else if (error.request) {
      // The request was made but no response was received
      if (error.code === 'ECONNABORTED') {
        errorMessage = ERROR_MESSAGES.TIMEOUT_ERROR;
      } else {
        errorMessage = ERROR_MESSAGES.NETWORK_ERROR;
      }
    }

    // Attach a user-friendly error message
    error.userMessage = errorMessage;

    return Promise.reject(error);
  }
);

export { apiClient };
export default apiClient;
