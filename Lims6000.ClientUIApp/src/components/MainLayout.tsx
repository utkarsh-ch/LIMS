// src/components/MainLayout.tsx - Phase 3: New Navigation Structure
import React from 'react';
import { Layout, Typography, theme, Dropdown, Button, Avatar, Space } from 'antd';
import { Outlet } from 'react-router-dom';
import { UserOutlined, LogoutOutlined, BulbOutlined } from '@ant-design/icons';
import TopNavigation from './TopNavigation';
import { useTheme } from '../contexts/ThemeContext';
import { useAuth } from '../sections/admin/auth/AuthContext';
import LabContextDisplay from '../sections/admin/auth/LabContextDisplay';
import LabSelector from '../sections/admin/auth/LabSelector';

const { Header, Content } = Layout;
const { Title, Text } = Typography;

const MainLayout: React.FC = () => {
  const { token } = theme.useToken();
  const { user, logout, currentLab, isAuthenticated } = useAuth();
  const { themeMode, toggleTheme, getThemeDisplayName, getNextTheme } = useTheme();

  // Handle logout
  const handleLogout = () => {
    logout();
  };

  // User dropdown menu items
  const userMenuItems = [
    {
      key: 'context',
      label: (
        <LabContextDisplay
          compact
          showUserInfo={false}
          style={{ border: 'none', boxShadow: 'none' }}
        />
      ),
      disabled: true,
    },
    {
      type: 'divider' as const,
    },
    {
      key: 'theme',
      icon: <BulbOutlined />,
      label: (
        <div>
          <div style={{ fontSize: '12px', color: token.colorTextSecondary }}>
            Current: {getThemeDisplayName(themeMode)}
          </div>
          <div>Switch to {getThemeDisplayName(getNextTheme())}</div>
        </div>
      ),
      onClick: toggleTheme,
    },
    {
      key: 'logout',
      icon: <LogoutOutlined />,
      label: 'Logout',
      onClick: handleLogout,
    },
  ];

  if (!isAuthenticated) {
    return <Outlet />; // Login page, etc.
  }

  return (
    <Layout style={{ minHeight: '100vh', display: 'flex', flexDirection: 'row' }}>
      <Layout style={{ flex: 1 }}>
        <Header style={{ 
          background: token.colorBgContainer,
          padding: '0 24px',
          boxShadow: '0 1px 4px rgba(0,21,41,.08)',
          display: 'flex',
          alignItems: 'center',
          justifyContent: 'space-between',
        }}>
          <div style={{ display: 'flex', alignItems: 'center', flex: 1, gap: 12 }}>
            <img 
              src="https://static1.squarespace.com/static/5b4e0bc770e802facf27e787/t/5cd049007208440001ea86fc/1557154051187/White+Letters.png?format=1000w" 
              alt="NC Lab Logo" 
              style={{ 
                height: 35,
                objectFit: 'contain',
                backgroundColor: '#000000',
                padding: '6px 12px',
                borderRadius: '4px'
              }} 
            />
            <TopNavigation />
          </div>

          <div style={{ display: 'flex', alignItems: 'center', gap: 16 }}>
            {/* Lab Selector */}
            <LabSelector size="middle" showRefreshButton={false} />

            {/* User profile dropdown */}
            <Dropdown menu={{ items: userMenuItems }} placement="bottomRight">
              <Button
                type="text"
                style={{
                  height: 40,
                  padding: '4px 12px',
                  display: 'flex',
                  alignItems: 'center',
                  borderRadius: 20,
                }}
              >
                <Space align="center" size={8}>
                  <Avatar
                    icon={<UserOutlined />}
                    size={32}
                    style={{
                      backgroundColor: token.colorPrimary,
                      flexShrink: 0,
                    }}
                  />
                  {user && (
                    <Text
                      style={{
                        maxWidth: 150,
                        overflow: 'hidden',
                        textOverflow: 'ellipsis',
                        whiteSpace: 'nowrap',
                      }}
                    >
                      {user.username}
                    </Text>
                  )}
                </Space>
              </Button>
            </Dropdown>
          </div>
        </Header>
        
        <Content className="main-content" style={{ 
          background: token.colorBgContainer,
          borderRadius: token.borderRadius,
          minHeight: 280,
          overflow: 'auto'
        }}>
          <Outlet />
        </Content>
      </Layout>
    </Layout>
  );
};

export default MainLayout;