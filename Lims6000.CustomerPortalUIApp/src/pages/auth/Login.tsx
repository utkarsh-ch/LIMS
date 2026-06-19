import React from 'react';
import { motion } from 'framer-motion';
import { Link } from 'react-router-dom';
import { 
  Eye, EyeOff, Package, FlaskConical, TestTube, Shield, Activity, CheckCircle
} from 'lucide-react';
import { NCInput, NCButton, NCCheckbox, NCCard, NCCardBody } from '../../components/base';
import { useLogin } from './useLogin';
import loginBackgroundImage from '../../assets/images/login-background.jpg';

const Login: React.FC = () => {
  const {
    formData,
    errors,
    isLoading,
    showPassword,
    handleInputChange,
    handleSubmit,
    handleForgotPassword,
    togglePasswordVisibility,
  } = useLogin();

  // Animation variants
  const containerVariants = {
    hidden: { opacity: 0 },
    visible: {
      opacity: 1,
      transition: {
        duration: 0.5,
        staggerChildren: 0.1,
      },
    },
  };

  const itemVariants = {
    hidden: { opacity: 0, y: 20 },
    visible: {
      opacity: 1,
      y: 0,
      transition: { duration: 0.5 },
    },
  };

  // Remove the as const and properly type the animation
  const floatingAnimation = {
    y: [0, -10, 0],
    transition: {
      duration: 3,
      repeat: Infinity,
      ease: 'easeInOut' as const,
    },
  };

  return (
    <div className="min-h-screen bg-white dark:bg-gray-900 flex">
      {/* Left Side - Branding and Graphics */}
      <motion.div
        initial={{ opacity: 0, x: -50 }}
        animate={{ opacity: 1, x: 0 }}
        transition={{ duration: 0.8 }}
        className="hidden lg:flex lg:w-1/2 relative overflow-hidden"
        style={{
          backgroundImage: `url(${loginBackgroundImage})`,
          backgroundSize: 'cover',
          backgroundPosition: 'center',
          backgroundRepeat: 'no-repeat'
        }}
      >
        {/* Elegant overlay for better text readability */}
        <div className="absolute inset-0 bg-gradient-to-br from-black/30 via-transparent to-black/20" />
        {/* Subtle animated elements to enhance the gradient background */}
        <div className="absolute inset-0 overflow-hidden">
          {/* Floating particles for elegant depth */}
          <motion.div
            animate={{ 
              y: [0, -20, 0],
              opacity: [0.3, 0.6, 0.3]
            }}
            transition={{ duration: 6, repeat: Infinity, ease: 'easeInOut' }}
            className="absolute top-1/4 right-1/4 w-4 h-4 bg-white/40 rounded-full blur-sm"
          />
          <motion.div
            animate={{ 
              y: [0, -30, 0],
              opacity: [0.2, 0.5, 0.2]
            }}
            transition={{ duration: 8, repeat: Infinity, ease: 'easeInOut', delay: 1 }}
            className="absolute top-1/3 right-1/3 w-3 h-3 bg-white/30 rounded-full blur-sm"
          />
          <motion.div
            animate={{ 
              y: [0, -15, 0],
              opacity: [0.4, 0.7, 0.4]
            }}
            transition={{ duration: 5, repeat: Infinity, ease: 'easeInOut', delay: 2 }}
            className="absolute bottom-1/3 left-1/4 w-2 h-2 bg-white/50 rounded-full blur-sm"
          />
        </div>

        {/* Content */}
        <div className="flex flex-col justify-center items-center w-full p-12 relative z-10">
          <motion.div
            initial={{ scale: 0.5, opacity: 0 }}
            animate={{ scale: 1, opacity: 1 }}
            transition={{ duration: 0.8, delay: 0.3 }}
            className="text-center max-w-md"
          >
            {/* Logo */}
            <motion.div
              animate={floatingAnimation}
              className="w-32 h-32 bg-white/25 backdrop-blur-xl rounded-3xl flex items-center justify-center mx-auto mb-8 shadow-2xl border border-white/20"
            >
              <Package className="w-16 h-16 text-white drop-shadow-lg" />
            </motion.div>

            {/* Title */}
            <motion.h1
              initial={{ opacity: 0, y: 20 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ delay: 0.5 }}
              className="text-4xl font-bold text-white mb-4 drop-shadow-lg"
            >
              Northcoast Customers Portal
            </motion.h1>

            <motion.p
              initial={{ opacity: 0, y: 20 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ delay: 0.6 }}
              className="text-white/95 text-lg mb-12 drop-shadow-md font-medium"
            >
              Advanced Laboratory Information Management System
            </motion.p>

            {/* Feature Icons */}
            <motion.div
              initial={{ opacity: 0, y: 30 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ delay: 0.7 }}
              className="grid grid-cols-2 gap-6 mt-12"
            >
              <div className="flex flex-col items-center">
                <div className="w-12 h-12 bg-white/25 backdrop-blur-md rounded-xl flex items-center justify-center mb-3 border border-white/20 shadow-lg">
                  <FlaskConical className="w-6 h-6 text-white drop-shadow-sm" />
                </div>
                <span className="text-white/90 text-sm font-medium drop-shadow-sm">Sample Testing</span>
              </div>
              <div className="flex flex-col items-center">
                <div className="w-12 h-12 bg-white/25 backdrop-blur-md rounded-xl flex items-center justify-center mb-3 border border-white/20 shadow-lg">
                  <TestTube className="w-6 h-6 text-white drop-shadow-sm" />
                </div>
                <span className="text-white/90 text-sm font-medium drop-shadow-sm">Potency Analysis</span>
              </div>
              <div className="flex flex-col items-center">
                <div className="w-12 h-12 bg-white/25 backdrop-blur-md rounded-xl flex items-center justify-center mb-3 border border-white/20 shadow-lg">
                  <Shield className="w-6 h-6 text-white drop-shadow-sm" />
                </div>
                <span className="text-white/90 text-sm font-medium drop-shadow-sm">Secure Platform</span>
              </div>
              <div className="flex flex-col items-center">
                <div className="w-12 h-12 bg-white/25 backdrop-blur-md rounded-xl flex items-center justify-center mb-3 border border-white/20 shadow-lg">
                  <Activity className="w-6 h-6 text-white drop-shadow-sm" />
                </div>
                <span className="text-white/90 text-sm font-medium drop-shadow-sm">Real-time Tracking</span>
              </div>
            </motion.div>

            {/* Trust Indicators */}
            <motion.div
              initial={{ opacity: 0 }}
              animate={{ opacity: 1 }}
              transition={{ delay: 0.9 }}
              className="mt-12 pt-8 border-t border-white/30"
            >
              <div className="flex items-center justify-center space-x-2 text-white/90">
                <CheckCircle className="w-5 h-5 drop-shadow-sm" />
                <span className="text-sm font-medium drop-shadow-sm">Trusted by 500+ laboratories nationwide</span>
              </div>
            </motion.div>
          </motion.div>
        </div>
      </motion.div>

      {/* Right Side - Login Form */}
      <motion.div
        initial={{ opacity: 0, x: 50 }}
        animate={{ opacity: 1, x: 0 }}
        transition={{ duration: 0.8 }}
        className="flex-1 flex items-center justify-center p-8 bg-gradient-to-br from-gray-50 to-gray-100 dark:from-gray-900 dark:to-gray-800"
      >
        <motion.div
          variants={containerVariants}
          initial="hidden"
          animate="visible"
          className="w-full max-w-lg"
        >
          <NCCard className="shadow-2xl border border-gray-200 dark:border-gray-700 bg-white dark:bg-gray-800/90 backdrop-blur-sm">
            <NCCardBody className="p-8">
              {/* Form Header */}
              <motion.div variants={itemVariants} className="text-center mb-8">
                <h2 className="text-3xl font-bold text-foreground mb-2">Welcome Back</h2>
                <p className="text-default-500">Sign in to access your dashboard</p>
              </motion.div>

              {/* Login Form */}
              <form onSubmit={handleSubmit} className="space-y-6">
                {/* Email Field */}
                <motion.div variants={itemVariants}>
                  <NCInput
                    type="email"
                    label="Email Address"
                    placeholder="admin@nccp.com"
                    value={formData.email}
                    onChange={(e) => handleInputChange('email', e.target.value)}
                    isInvalid={!!errors.email}
                    errorMessage={errors.email}
                    startContent={
                      <span className="text-default-400 text-sm">@</span>
                    }
                  />
                </motion.div>

                {/* Password Field */}
                <motion.div variants={itemVariants}>
                  <NCInput
                    type={showPassword ? 'text' : 'password'}
                    label="Password"
                    placeholder="Enter your password"
                    value={formData.password}
                    onChange={(e) => handleInputChange('password', e.target.value)}
                    isInvalid={!!errors.password}
                    errorMessage={errors.password}
                    endContent={
                      <button
                        type="button"
                        onClick={togglePasswordVisibility}
                        className="text-default-400 hover:text-default-600 transition-colors"
                      >
                        {showPassword ? (
                          <EyeOff className="w-5 h-5" />
                        ) : (
                          <Eye className="w-5 h-5" />
                        )}
                      </button>
                    }
                  />
                </motion.div>

                {/* Remember Me & Forgot Password */}
                <motion.div variants={itemVariants} className="flex items-center justify-between">
                  <NCCheckbox
                    isSelected={formData.rememberMe}
                    onValueChange={(value) => handleInputChange('rememberMe', value)}
                    size="sm"
                  >
                    <span className="text-sm text-default-600">Remember me</span>
                  </NCCheckbox>
                  <button
                    type="button"
                    onClick={handleForgotPassword}
                    className="text-sm text-primary hover:text-primary-600 transition-colors"
                  >
                    Forgot password?
                  </button>
                </motion.div>

                {/* Submit Button */}
                <motion.div variants={itemVariants}>
                  <NCButton
                    type="submit"
                    color="primary"
                    size="lg"
                    fullWidth
                    isLoading={isLoading}
                    className="font-semibold"
                  >
                    {isLoading ? 'Signing in...' : 'Sign In'}
                  </NCButton>
                </motion.div>

                {/* Demo Credentials */}
                <motion.div 
                  variants={itemVariants}
                  className="p-4 bg-blue-50 dark:bg-blue-900/30 rounded-lg border border-blue-200 dark:border-blue-700"
                >
                  <p className="text-xs text-primary-600 dark:text-primary-400 font-medium mb-2">
                    Demo Credentials:
                  </p>
                  <div className="space-y-1">
                    <p className="text-xs text-default-600">
                      <span className="font-medium">Email:</span> admin@nccp.com
                    </p>
                    <p className="text-xs text-default-600">
                      <span className="font-medium">Password:</span> password123
                    </p>
                  </div>
                </motion.div>

                {/* Sign Up Link */}
                <motion.div variants={itemVariants} className="text-center pt-4">
                  <p className="text-sm text-default-500">
                    Don't have an account?{' '}
                    <Link
                      to="/signup"
                      className="text-primary hover:text-primary-600 font-medium transition-colors"
                    >
                      Sign up
                    </Link>
                  </p>
                </motion.div>
              </form>
            </NCCardBody>
          </NCCard>

          {/* Footer */}
          <motion.div
            variants={itemVariants}
            className="mt-8 text-center"
          >
            <p className="text-xs text-default-400">
              © {new Date().getFullYear()} Northcoast Customers Portal. All rights reserved.
            </p>
            <div className="mt-2 space-x-4">
              <Link to="/privacy" className="text-xs text-default-400 hover:text-primary transition-colors">
                Privacy Policy
              </Link>
              <Link to="/terms" className="text-xs text-default-400 hover:text-primary transition-colors">
                Terms of Service
              </Link>
            </div>
          </motion.div>
        </motion.div>
      </motion.div>
    </div>
  );
};

export default Login;