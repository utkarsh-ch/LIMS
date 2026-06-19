// src/components/PrivateRoute.tsx
import React from 'react';

import { Spin } from 'antd';
import { Navigate, Outlet, useLocation } from 'react-router-dom';

import { useAuth } from './AuthContext';

interface PrivateRouteProps {
  requiredRoles?: string[];
}

/**
 * Component for protecting routes that require authentication
 * If requiredRoles is provided, user must have at least one of the specified roles
 */
const PrivateRoute: React.FC<PrivateRouteProps> = ({ requiredRoles }) => {
  const authContext = useAuth();
  const { isAuthenticated, isLoading, user, hasInitializedAuth } = authContext;
  const location = useLocation();

  // Enhanced debug logging to see what PrivateRoute receives

  // Additional debug - check localStorage directly

  // Show loading while checking authentication
  if (isLoading || !hasInitializedAuth) {
    return (
      <div
        style={{ display: 'flex', justifyContent: 'center', alignItems: 'center', height: '100vh' }}
      >
        <Spin size="large" />
      </div>
    );
  }

  // Additional check: if we have localStorage auth data but no user, something's wrong
  const hasStorageAuth = !!localStorage.getItem('auth_token');
  if (hasStorageAuth && !isAuthenticated) {
    return (
      <div
        style={{ display: 'flex', justifyContent: 'center', alignItems: 'center', height: '100vh' }}
      >
        <Spin size="large" />
      </div>
    );
  }

  // Check if user is authenticated
  if (!isAuthenticated) {
    return <Navigate to="/client/login" state={{ from: location }} replace />;
  }


  // If roles are required, check if user has at least one of them
  if (requiredRoles && requiredRoles.length > 0) {
    const hasRequiredRole = requiredRoles.some(role => 
      user?.roles.some(userRole => userRole.name === role)
    );

    if (!hasRequiredRole) {
      // Redirect to unauthorized page
      return <Navigate to="/client/unauthorized" replace />;
    }
  }

  // If authenticated and has required roles, render the protected route
  return <Outlet />;
};

export default PrivateRoute;
