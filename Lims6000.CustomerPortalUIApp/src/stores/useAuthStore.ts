import { create } from 'zustand';
import { devtools, persist } from 'zustand/middleware';
import { clientAuthService, ClientUser } from '../services/auth/clientAuthService';

interface AuthState {
  // State
  user: ClientUser | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  loginError: string | null;
  
  // Actions
  login: (email: string, password: string) => Promise<{ success: boolean; message?: string }>;
  logout: () => void;
  refreshUser: () => Promise<void>;
  validateSession: () => Promise<boolean>;
  initializeAuth: () => Promise<void>;
  clearError: () => void;
  
  // Helpers
  hasRole: (role: string) => boolean;
  isAdmin: () => boolean;
}

export const useAuthStore = create<AuthState>()(
  devtools(
    persist(
      (set, get) => ({
        // Initial state
        user: null,
        isAuthenticated: false,
        isLoading: false,
        loginError: null,

        // Login action
        login: async (email: string, password: string) => {
          set({ isLoading: true, loginError: null });
          
          try {
            const result = await clientAuthService.login(email, password);
            
            if (result.success && result.user) {
              set({ 
                user: result.user, 
                isAuthenticated: true,
                isLoading: false,
                loginError: null 
              });
            } else {
              set({ 
                user: null, 
                isAuthenticated: false,
                isLoading: false,
                loginError: result.message || 'Login failed' 
              });
            }
            
            return result;
          } catch (error) {
            const errorMessage = 'An unexpected error occurred';
            set({ 
              user: null, 
              isAuthenticated: false,
              isLoading: false,
              loginError: errorMessage 
            });
            return { success: false, message: errorMessage };
          }
        },

        // Logout action
        logout: () => {
          clientAuthService.logout();
          set({ 
            user: null, 
            isAuthenticated: false,
            loginError: null 
          });
          // Redirect to login
          if (window.location.pathname !== '/login') {
            window.location.href = '/login';
          }
        },

        // Refresh user data from server
        refreshUser: async () => {
          try {
            const currentUser = await clientAuthService.getCurrentUser();
            if (currentUser) {
              set({ 
                user: currentUser, 
                isAuthenticated: true 
              });
            }
          } catch (error) {
            console.error('Failed to refresh user:', error);
          }
        },

        // Validate current session
        validateSession: async () => {
          if (!clientAuthService.isAuthenticated()) {
            set({ user: null, isAuthenticated: false });
            return false;
          }

          try {
            const isValid = await clientAuthService.validateToken();
            
            if (isValid) {
              // Try to get fresh user data
              const currentUser = await clientAuthService.getCurrentUser();
              if (currentUser) {
                set({ 
                  user: currentUser, 
                  isAuthenticated: true 
                });
              } else {
                // Use stored user if can't fetch
                const storedUser = clientAuthService.getUser();
                if (storedUser) {
                  set({ 
                    user: storedUser, 
                    isAuthenticated: true 
                  });
                }
              }
              return true;
            } else {
              // Invalid token, clear auth
              get().logout();
              return false;
            }
          } catch (error) {
            console.error('Session validation failed:', error);
            return false;
          }
        },

        // Initialize auth on app start
        initializeAuth: async () => {
          set({ isLoading: true });
          
          try {
            clientAuthService.initialize();
            
            if (clientAuthService.isAuthenticated()) {
              await get().validateSession();
            } else {
              set({ 
                user: null, 
                isAuthenticated: false 
              });
            }
          } catch (error) {
            console.error('Auth initialization failed:', error);
            set({ 
              user: null, 
              isAuthenticated: false 
            });
          } finally {
            set({ isLoading: false });
          }
        },

        // Clear error
        clearError: () => {
          set({ loginError: null });
        },

        // Check if user has a specific role
        hasRole: (role: string) => {
          const { user } = get();
          return user?.roles?.includes(role) || false;
        },

        // Check if user is admin
        isAdmin: () => {
          return get().hasRole('ClientAdmin');
        },
      }),
      {
        name: 'auth-storage',
        // Only persist user and isAuthenticated
        partialize: (state) => ({ 
          user: state.user,
          isAuthenticated: state.isAuthenticated 
        }),
      }
    ),
    {
      name: 'AuthStore',
    }
  )
);