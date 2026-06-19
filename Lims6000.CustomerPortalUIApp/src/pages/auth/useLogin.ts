import { useState, useEffect } from 'react';
import { useNavigate, useLocation } from 'react-router-dom';
import { addToast } from '@heroui/react';
import { useAuthStore } from '../../stores/useAuthStore';

interface LoginFormData {
  email: string;
  password: string;
  rememberMe: boolean;
}

export const useLogin = () => {
  const navigate = useNavigate();
  const location = useLocation();
  const { login, isAuthenticated, clearError } = useAuthStore();
  const [isLoading, setIsLoading] = useState(false);
  const [showPassword, setShowPassword] = useState(false);
  
  // Check for remembered email
  const rememberedEmail = localStorage.getItem('rememberedEmail') || '';
  
  const [formData, setFormData] = useState<LoginFormData>({
    email: rememberedEmail,
    password: '',
    rememberMe: !!rememberedEmail,
  });
  const [errors, setErrors] = useState<Partial<LoginFormData>>({});

  // Get the redirect path from location state or default to home
  const from = (location.state as { from?: { pathname: string } })?.from?.pathname || '/';

  // Check if user is already authenticated
  useEffect(() => {
    if (isAuthenticated) {
      navigate(from, { replace: true });
    }
  }, [navigate, from, isAuthenticated]);

  // Clear auth errors when component unmounts
  useEffect(() => {
    return () => {
      clearError();
    };
  }, [clearError]);

  // Validate email format
  const validateEmail = (email: string): boolean => {
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return emailRegex.test(email);
  };

  // Validate form
  const validateForm = (): boolean => {
    const newErrors: Partial<LoginFormData> = {};

    if (!formData.email.trim()) {
      newErrors.email = 'Email is required';
    } else if (!validateEmail(formData.email)) {
      newErrors.email = 'Please enter a valid email';
    }

    if (!formData.password.trim()) {
      newErrors.password = 'Password is required';
    } else if (formData.password.length < 6) {
      newErrors.password = 'Password must be at least 6 characters';
    }

    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  // Handle input changes
  const handleInputChange = (field: keyof LoginFormData, value: string | boolean) => {
    setFormData(prev => ({
      ...prev,
      [field]: value,
    }));
    // Clear error for this field when user starts typing
    if (errors[field as keyof typeof errors]) {
      setErrors(prev => ({
        ...prev,
        [field]: undefined,
      }));
    }
  };

  // Handle form submission
  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    if (!validateForm()) {
      return;
    }

    setIsLoading(true);

    try {
      // Call the auth store login method
      const result = await login(formData.email, formData.password);

      if (result.success) {
        // Remember me functionality - store email for next time
        if (formData.rememberMe) {
          localStorage.setItem('rememberedEmail', formData.email);
        } else {
          localStorage.removeItem('rememberedEmail');
        }

        addToast({
          title: 'Login Successful',
          description: 'Welcome back! Redirecting to dashboard...',
          color: 'success',
        });
        
        // Small delay for toast to be visible
        setTimeout(() => {
          navigate(from, { replace: true });
        }, 1000);
      } else {
        // Show error message from backend
        const errorMessage = result.message || 'Invalid email or password';
        addToast({
          title: 'Login Failed',
          description: errorMessage,
          color: 'danger',
        });
        setErrors({ password: errorMessage });
      }
    } catch (error) {
      console.error('Login error:', error);
      addToast({
        title: 'Error',
        description: 'An error occurred. Please try again.',
        color: 'danger',
      });
      setErrors({ password: 'An unexpected error occurred' });
    } finally {
      setIsLoading(false);
    }
  };

  // Handle forgot password
  const handleForgotPassword = async () => {
    if (!formData.email) {
      addToast({
        title: 'Email Required',
        description: 'Please enter your email first',
        color: 'primary',
      });
      setErrors({ email: 'Enter your email to reset password' });
      return;
    }

    if (!validateEmail(formData.email)) {
      addToast({
        title: 'Invalid Email',
        description: 'Please enter a valid email',
        color: 'danger',
      });
      setErrors({ email: 'Invalid email format' });
      return;
    }

    try {
      // Import the auth service
      const { clientAuthService } = await import('../../services/auth/clientAuthService');
      const result = await clientAuthService.forgotPassword(formData.email);
      
      if (result.success) {
        addToast({
          title: 'Password Reset',
          description: result.message || `Password reset link sent to ${formData.email}`,
          color: 'success',
        });
      } else {
        addToast({
          title: 'Error',
          description: result.message || 'Failed to send password reset email',
          color: 'danger',
        });
      }
    } catch (error) {
      addToast({
        title: 'Error',
        description: 'An error occurred. Please try again.',
        color: 'danger',
      });
    }
  };

  // Toggle password visibility
  const togglePasswordVisibility = () => {
    setShowPassword(prev => !prev);
  };

  return {
    formData,
    errors,
    isLoading,
    showPassword,
    handleInputChange,
    handleSubmit,
    handleForgotPassword,
    togglePasswordVisibility,
  };
};