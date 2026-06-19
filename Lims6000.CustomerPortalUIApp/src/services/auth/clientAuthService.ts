import axios, { AxiosInstance } from 'axios';

interface ClientUser {
  id: number;
  email: string;
  firstName: string;
  lastName: string;
  clientId: number;
  clientName: string;
  roles: string[];
  isActive: boolean;
  emailConfirmed: boolean;
  lastLoginDate?: Date;
}

interface AuthTokens {
  token: string;
  refreshToken: string;
  expiresAt: string;
}

interface LoginResponse {
  token: string;
  refreshToken: string;
  user: ClientUser;
  expiresAt: string;
}

class ClientAuthService {
  private readonly TOKEN_KEY = 'client_auth_token';
  private readonly REFRESH_KEY = 'client_refresh_token';
  private readonly USER_KEY = 'client_user';
  private refreshPromise: Promise<AuthTokens> | null = null;
  private apiClient: AxiosInstance;

  constructor() {
    // Create a dedicated axios instance for auth
    this.apiClient = axios.create({
      baseURL: '/',
      headers: {
        'Content-Type': 'application/json',
      },
    });

    this.setupInterceptors();
  }

  private setupInterceptors() {
    // Request interceptor
    this.apiClient.interceptors.request.use(
      (config) => {
        const token = this.getToken();
        if (token && !config.url?.includes('/login') && !config.url?.includes('/refresh')) {
          config.headers['Authorization'] = `Bearer ${token}`;
        }
        
        // Add client context header
        const user = this.getUser();
        if (user) {
          config.headers['X-Client-Id'] = user.clientId.toString();
        }
        
        return config;
      },
      (error) => Promise.reject(error)
    );

    // Response interceptor for token refresh
    this.apiClient.interceptors.response.use(
      (response) => response,
      async (error) => {
        const originalRequest = error.config;
        
        if (error.response?.status === 401 && !originalRequest._retry) {
          // Don't retry for login or refresh endpoints
          if (originalRequest.url?.includes('/login') || originalRequest.url?.includes('/refresh')) {
            return Promise.reject(error);
          }

          originalRequest._retry = true;
          
          try {
            await this.refreshToken();
            const token = this.getToken();
            originalRequest.headers['Authorization'] = `Bearer ${token}`;
            return this.apiClient(originalRequest);
          } catch (refreshError) {
            this.logout();
            window.location.href = '/login';
            return Promise.reject(refreshError);
          }
        }
        
        return Promise.reject(error);
      }
    );
  }

  async login(email: string, password: string): Promise<{ success: boolean; message?: string; user?: ClientUser }> {
    try {
      const response = await this.apiClient.post<LoginResponse>('/api/client-auth/login', {
        email,
        password
      });

      if (response.data) {
        this.storeAuthData(response.data);
        return { 
          success: true, 
          user: response.data.user 
        };
      }
      return { 
        success: false, 
        message: 'Invalid response from server' 
      };
    } catch (error: any) {
      console.error('Login failed:', error);
      
      // Handle specific error cases
      if (error.response?.status === 401) {
        return { 
          success: false, 
          message: 'Invalid email or password' 
        };
      } else if (error.response?.status === 423) {
        return { 
          success: false, 
          message: 'Account is locked. Please try again later or contact support.' 
        };
      } else if (error.response?.data?.message) {
        return { 
          success: false, 
          message: error.response.data.message 
        };
      }
      
      return { 
        success: false, 
        message: 'An error occurred during login. Please try again.' 
      };
    }
  }

  private storeAuthData(data: LoginResponse) {
    localStorage.setItem(this.TOKEN_KEY, data.token);
    localStorage.setItem(this.REFRESH_KEY, data.refreshToken);
    localStorage.setItem(this.USER_KEY, JSON.stringify(data.user));
    
    // Update default headers for other axios instances if needed
    if (typeof window !== 'undefined' && (window as any).apiClient) {
      (window as any).apiClient.defaults.headers.common['Authorization'] = `Bearer ${data.token}`;
    }
  }

  async refreshToken(): Promise<AuthTokens> {
    if (this.refreshPromise) {
      return this.refreshPromise;
    }

    this.refreshPromise = this.performRefresh();
    
    try {
      const result = await this.refreshPromise;
      return result;
    } finally {
      this.refreshPromise = null;
    }
  }

  private async performRefresh(): Promise<AuthTokens> {
    const refreshToken = localStorage.getItem(this.REFRESH_KEY);
    
    if (!refreshToken) {
      throw new Error('No refresh token available');
    }

    const response = await this.apiClient.post<AuthTokens>('/api/client-auth/refresh', {
      refreshToken
    });

    if (response.data) {
      localStorage.setItem(this.TOKEN_KEY, response.data.token);
      localStorage.setItem(this.REFRESH_KEY, response.data.refreshToken);
      
      // Update default headers
      if (typeof window !== 'undefined' && (window as any).apiClient) {
        (window as any).apiClient.defaults.headers.common['Authorization'] = 
          `Bearer ${response.data.token}`;
      }
      
      return response.data;
    }
    
    throw new Error('Token refresh failed');
  }

  async validateToken(): Promise<boolean> {
    try {
      const token = this.getToken();
      if (!token) return false;

      const response = await this.apiClient.post('/api/client-auth/validate-token');
      return response.data?.valid === true;
    } catch {
      return false;
    }
  }

  async getCurrentUser(): Promise<ClientUser | null> {
    try {
      const response = await this.apiClient.get<ClientUser>('/api/client-auth/me');
      if (response.data) {
        // Update stored user info
        localStorage.setItem(this.USER_KEY, JSON.stringify(response.data));
        return response.data;
      }
      return null;
    } catch {
      return null;
    }
  }

  async changePassword(currentPassword: string, newPassword: string): Promise<{ success: boolean; message?: string }> {
    try {
      await this.apiClient.post('/api/client-auth/change-password', {
        currentPassword,
        newPassword
      });
      return { success: true };
    } catch (error: any) {
      return { 
        success: false, 
        message: error.response?.data?.message || 'Failed to change password' 
      };
    }
  }

  async forgotPassword(email: string): Promise<{ success: boolean; message?: string }> {
    try {
      await this.apiClient.post('/api/client-auth/forgot-password', {
        email
      });
      return { 
        success: true, 
        message: 'Password reset instructions have been sent to your email' 
      };
    } catch (error: any) {
      return { 
        success: false, 
        message: error.response?.data?.message || 'Failed to send password reset email' 
      };
    }
  }

  async resetPassword(email: string, token: string, newPassword: string): Promise<{ success: boolean; message?: string }> {
    try {
      await this.apiClient.post('/api/client-auth/reset-password', {
        email,
        token,
        newPassword
      });
      return { success: true };
    } catch (error: any) {
      return { 
        success: false, 
        message: error.response?.data?.message || 'Failed to reset password' 
      };
    }
  }

  logout() {
    localStorage.removeItem(this.TOKEN_KEY);
    localStorage.removeItem(this.REFRESH_KEY);
    localStorage.removeItem(this.USER_KEY);
    
    // Clear default headers
    if (typeof window !== 'undefined' && (window as any).apiClient) {
      delete (window as any).apiClient.defaults.headers.common['Authorization'];
    }
  }

  getToken(): string | null {
    return localStorage.getItem(this.TOKEN_KEY);
  }

  getUser(): ClientUser | null {
    const userJson = localStorage.getItem(this.USER_KEY);
    return userJson ? JSON.parse(userJson) : null;
  }

  isAuthenticated(): boolean {
    return !!this.getToken();
  }

  hasRole(role: string): boolean {
    const user = this.getUser();
    return user?.roles?.includes(role) || false;
  }

  isAdmin(): boolean {
    return this.hasRole('ClientAdmin');
  }

  initialize() {
    // This can be called on app startup to set up existing auth state
    const token = this.getToken();
    if (token && typeof window !== 'undefined' && (window as any).apiClient) {
      (window as any).apiClient.defaults.headers.common['Authorization'] = `Bearer ${token}`;
    }
  }
}

export const clientAuthService = new ClientAuthService();
export type { ClientUser, AuthTokens };