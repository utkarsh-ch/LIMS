// src/components/BlazorPageRedirect.tsx - Seamless Blazor Integration
import React, { useState, useEffect, useRef } from 'react';
import { useLocation } from 'react-router-dom';
import { Spin, message, Typography, theme } from 'antd';
import { LoadingOutlined } from '@ant-design/icons';
import apiClient from '../api/client';
import { useTheme } from '../contexts/ThemeContext';

const { Title } = Typography;

interface LocationState {
  pageTitle?: string;
}

const BlazorPageRedirect: React.FC = () => {
  const { token } = theme.useToken();
  const { themeMode } = useTheme();
  const location = useLocation();
  const [loading, setLoading] = useState(true);
  const [blazorPath, setBlazerPath] = useState('');
  const [sessionReady, setSessionReady] = useState(false);
  const iframeRef = useRef<HTMLIFrameElement>(null);

  // Get page title from navigation state
  const locationState = location.state as LocationState;
  const pageTitle = locationState?.pageTitle || '';

  useEffect(() => {
    console.log('BlazorPageRedirect mounted for path:', location.pathname);
    console.log('Page title from navigation state:', pageTitle);
    
    const establishSessionAndLoad = async () => {
      try {
        // First, establish a cookie session using the JWT token
        console.log('Establishing cookie session for Blazor...');
        console.log('Current location:', location.pathname);
        
        const response = await apiClient.post('/authbridge/establish-session');
        
        console.log('Establish session response:', response.data);
        
        if (response.data.success) {
          console.log('Cookie session established successfully');
          
          // Check if session is actually working
          const checkResponse = await apiClient.get('/authbridge/check-session');
          console.log('Check session response:', checkResponse.data);
          
          // Extract the path after /client/
          const clientPath = location.pathname;
          const blazorPath = clientPath.replace('/client', '');

          // Preserve any existing query params and add embedded=true and theme
          const searchParams = new URLSearchParams(location.search);
          searchParams.set('embedded', 'true');
          // Pass theme mode to Blazor - 'dark' if any dark theme is active
          const isDarkMode = themeMode.includes('dark');
          searchParams.set('theme', isDarkMode ? 'dark' : 'light');

          const fullBlazorPath = `${blazorPath}?${searchParams.toString()}`;
          
          console.log('Loading Blazor content:', fullBlazorPath);
          console.log('Full URL will be:', window.location.origin + fullBlazorPath);
          
          setBlazerPath(fullBlazorPath);
          setSessionReady(true);
        } else {
          console.error('Failed to establish session:', response.data);
          message.error('Failed to establish session for embedded content');
          setLoading(false);
        }
      } catch (error: any) {
        console.error('Error establishing session:', error);
        console.error('Error details:', error.response?.data || error.message);
        message.error('Failed to setup embedded authentication');
        setLoading(false);
      }
    };

    establishSessionAndLoad();
  }, [location, themeMode]);

  const handleIframeLoad = () => {
    setLoading(false);
    
    // Attempt to make iframe seamless
    if (iframeRef.current?.contentWindow) {
      try {
        // Remove iframe borders and scrollbars for seamless integration
        const iframeDoc = iframeRef.current.contentDocument;
        if (iframeDoc) {
          // Add CSS to remove body margins/padding for seamless look
          const style = iframeDoc.createElement('style');
          style.textContent = `
            body { 
              margin: 0 !important; 
              padding: 0 !important; 
              overflow-x: hidden;
            }
            .content-only-app {
              padding: 0 !important;
            }
          `;
          iframeDoc.head.appendChild(style);
        }
      } catch (error) {
        // CORS restrictions - this is expected for cross-origin content
        console.log('Cannot access iframe content (CORS restriction)');
      }
    }
  };

  const handleIframeError = () => {
    setLoading(false);
    console.error('Failed to load Blazor content:', blazorPath);
  };

  return (
    <div style={{ height: '100%', display: 'flex', flexDirection: 'column' }}>
      {/* Unobtrusive page title header */}
      {pageTitle && (
        <div style={{
          padding: '12px 24px',
          borderBottom: `1px solid ${token.colorBorderSecondary}`,
          backgroundColor: token.colorBgLayout
        }}>
          <Title level={4} style={{ margin: 0, fontWeight: 400, color: token.colorTextSecondary }}>
            {pageTitle}
          </Title>
        </div>
      )}
      
      {/* Content area */}
      <div style={{ flex: 1, position: 'relative', overflow: 'hidden' }}>
        {loading && (
          <>
            {/* Semi-transparent overlay */}
            <div style={{
              position: 'absolute',
              top: 0,
              left: 0,
              right: 0,
              bottom: 0,
              backgroundColor: token.colorBgMask,
              zIndex: 999
            }} />
            
            {/* Loading spinner */}
            <div style={{
              position: 'absolute',
              top: '50%',
              left: '50%',
              transform: 'translate(-50%, -50%)',
              zIndex: 1000,
              textAlign: 'center'
            }}>
              <Spin 
                size="large" 
                indicator={<LoadingOutlined style={{ fontSize: 48 }} spin />}
                tip={sessionReady ? 'Loading page...' : 'Setting up authentication...'}
              >
                <div style={{ padding: 50 }} />
              </Spin>
            </div>
          </>
        )}
        
        {sessionReady && (
          <iframe
            ref={iframeRef}
            src={blazorPath}
            style={{
              width: '100%',
              height: '100%',
              border: 'none',
              margin: 0,
              padding: 0,
              display: loading ? 'none' : 'block',
              overflow: 'hidden'
            }}
            onLoad={handleIframeLoad}
            onError={handleIframeError}
            title={pageTitle || `Blazor Content: ${blazorPath}`}
            // Allow full access - no sandbox restrictions
            // This allows cookies to be shared properly
          />
        )}
      </div>
    </div>
  );
};

export default BlazorPageRedirect;