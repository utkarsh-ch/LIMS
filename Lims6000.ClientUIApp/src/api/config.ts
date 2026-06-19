// src/api/config.ts
import appConfig from '../config/appConfig';

import client from './client';

// Base URL from your API documentation
export const BASE_URL = appConfig.api.baseUrl;


// Export the client
export const apiClient = client;
