// src/services/authTokenService.ts - Authentication Token for Iframe
import { authService } from '../sections/admin/auth/authService';

export class AuthTokenService {
  
  /**
   * Get the current authentication token for iframe communication
   */
  static getAuthToken(): string | null {
    // Get the JWT token from the auth service
    const token = authService.getToken();
    return token;
  }

  /**
   * Create URL with authentication token for iframe
   */
  static createAuthenticatedUrl(baseUrl: string): string {
    const token = this.getAuthToken();
    if (!token) {
      console.warn('No authentication token available for iframe');
      return baseUrl;
    }

    const separator = baseUrl.includes('?') ? '&' : '?';
    return `${baseUrl}${separator}token=${encodeURIComponent(token)}`;
  }
}

export const authTokenService = new AuthTokenService();