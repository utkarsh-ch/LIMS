// src/features/shared/components/AppLayout.tsx - Simple pass-through layout
import React from 'react';
import { Outlet } from 'react-router-dom';

const AppLayout: React.FC = () => {
  return <Outlet />;
};

export default AppLayout;
