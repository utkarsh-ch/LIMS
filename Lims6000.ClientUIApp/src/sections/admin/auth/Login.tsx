// src/features/auth/Login.tsx
import React, { useState, useMemo, useCallback, useRef } from 'react';

import { LockOutlined, UserOutlined, LoadingOutlined } from '@ant-design/icons';
import { Form, Input, Typography, message, theme } from 'antd';
import { motion, AnimatePresence, useMotionValue, useTransform, useSpring } from 'framer-motion';
import { useNavigate, useLocation } from 'react-router-dom';

import { useAuth } from './AuthContext';

const { Title, Text } = Typography;

// Custom styles to override Ant Design form label padding and browser autofill
const loginFormStyles = `
  .login-form .ant-form-item-label {
    padding: 0 !important;
  }

  /* Remove browser autofill background color - light mode */
  .login-form input:-webkit-autofill,
  .login-form input:-webkit-autofill:hover,
  .login-form input:-webkit-autofill:focus,
  .login-form input:-webkit-autofill:active,
  .login-form .ant-input:-webkit-autofill,
  .login-form .ant-input:-webkit-autofill:hover,
  .login-form .ant-input:-webkit-autofill:focus,
  .login-form .ant-input:-webkit-autofill:active,
  .login-form .ant-input-affix-wrapper input:-webkit-autofill,
  .login-form .ant-input-affix-wrapper input:-webkit-autofill:hover,
  .login-form .ant-input-affix-wrapper input:-webkit-autofill:focus,
  .login-form .ant-input-affix-wrapper input:-webkit-autofill:active {
    -webkit-box-shadow: 0 0 0 1000px white inset !important;
    box-shadow: 0 0 0 1000px white inset !important;
    -webkit-text-fill-color: rgba(0, 0, 0, 0.88) !important;
    transition: background-color 5000s ease-in-out 0s !important;
    caret-color: rgba(0, 0, 0, 0.88) !important;
  }

  /* Dark mode autofill - higher specificity to override global.css */
  .login-form.login-form-dark input:-webkit-autofill,
  .login-form.login-form-dark input:-webkit-autofill:hover,
  .login-form.login-form-dark input:-webkit-autofill:focus,
  .login-form.login-form-dark input:-webkit-autofill:active,
  .login-form.login-form-dark .ant-input:-webkit-autofill,
  .login-form.login-form-dark .ant-input:-webkit-autofill:hover,
  .login-form.login-form-dark .ant-input:-webkit-autofill:focus,
  .login-form.login-form-dark .ant-input:-webkit-autofill:active,
  .login-form.login-form-dark .ant-input-affix-wrapper input:-webkit-autofill,
  .login-form.login-form-dark .ant-input-affix-wrapper input:-webkit-autofill:hover,
  .login-form.login-form-dark .ant-input-affix-wrapper input:-webkit-autofill:focus,
  .login-form.login-form-dark .ant-input-affix-wrapper input:-webkit-autofill:active,
  .dark-theme .login-form input:-webkit-autofill,
  .dark-theme .login-form input:-webkit-autofill:hover,
  .dark-theme .login-form input:-webkit-autofill:focus,
  .dark-theme .login-form input:-webkit-autofill:active,
  .dark-theme .login-form .ant-input-affix-wrapper input:-webkit-autofill,
  .dark-theme .login-form .ant-input-affix-wrapper input:-webkit-autofill:hover,
  .dark-theme .login-form .ant-input-affix-wrapper input:-webkit-autofill:focus,
  .dark-theme .login-form .ant-input-affix-wrapper input:-webkit-autofill:active {
    -webkit-box-shadow: 0 0 0 1000px #141414 inset !important;
    box-shadow: 0 0 0 1000px #141414 inset !important;
    -webkit-text-fill-color: rgba(255, 255, 255, 0.85) !important;
    transition: background-color 5000s ease-in-out 0s !important;
    caret-color: rgba(255, 255, 255, 0.85) !important;
  }
`;

// Inject styles once
if (typeof document !== 'undefined' && !document.getElementById('login-form-styles')) {
  const style = document.createElement('style');
  style.id = 'login-form-styles';
  style.textContent = loginFormStyles;
  document.head.appendChild(style);
}

// Interactive floating orb with parallax and glow effects
const InteractiveOrb: React.FC<{
  size: number;
  color: string;
  initialX: string;
  initialY: string;
  duration: number;
  delay: number;
  depth: number; // 1 = closest (moves most), 3 = furthest (moves least)
  mouseX: ReturnType<typeof useMotionValue<number>>;
  mouseY: ReturnType<typeof useMotionValue<number>>;
  containerRef: React.RefObject<HTMLDivElement>;
}> = ({ size, color, initialX, initialY, duration, delay, depth, mouseX, mouseY, containerRef }) => {
  // Parallax intensity based on depth (closer = more movement)
  const parallaxFactor = (4 - depth) * 15; // depth 1 = 45px, depth 3 = 15px

  // Smooth spring physics for parallax movement
  const springConfig = { stiffness: 50, damping: 20, mass: 1 };

  // Transform mouse position to parallax offset
  const x = useSpring(useTransform(mouseX, (value) => {
    if (!containerRef.current) return 0;
    const rect = containerRef.current.getBoundingClientRect();
    const centerX = rect.width / 2;
    return ((value - centerX) / centerX) * parallaxFactor;
  }), springConfig);

  const y = useSpring(useTransform(mouseY, (value) => {
    if (!containerRef.current) return 0;
    const rect = containerRef.current.getBoundingClientRect();
    const centerY = rect.height / 2;
    return ((value - centerY) / centerY) * parallaxFactor;
  }), springConfig);

  // Glow intensity based on mouse proximity
  const glowOpacity = useTransform([mouseX, mouseY], ([mx, my]) => {
    if (!containerRef.current) return 0.6;
    const rect = containerRef.current.getBoundingClientRect();

    // Calculate orb center position
    const orbX = (parseFloat(initialX) / 100) * rect.width;
    const orbY = (parseFloat(initialY) / 100) * rect.height;

    // Distance from mouse to orb center
    const distance = Math.sqrt(
      Math.pow((mx as number) - orbX, 2) +
      Math.pow((my as number) - orbY, 2)
    );

    // Glow more when closer (max 300px range)
    const maxDistance = 300;
    const proximity = Math.max(0, 1 - distance / maxDistance);
    return 0.4 + proximity * 0.5; // Range: 0.4 to 0.9
  });

  const glowScale = useTransform([mouseX, mouseY], ([mx, my]) => {
    if (!containerRef.current) return 1;
    const rect = containerRef.current.getBoundingClientRect();

    const orbX = (parseFloat(initialX) / 100) * rect.width;
    const orbY = (parseFloat(initialY) / 100) * rect.height;

    const distance = Math.sqrt(
      Math.pow((mx as number) - orbX, 2) +
      Math.pow((my as number) - orbY, 2)
    );

    const maxDistance = 300;
    const proximity = Math.max(0, 1 - distance / maxDistance);
    return 1 + proximity * 0.15; // Range: 1 to 1.15
  });

  return (
    <motion.div
      style={{
        position: 'absolute',
        width: size,
        height: size,
        borderRadius: '50%',
        background: `radial-gradient(circle at 30% 30%, ${color}, transparent)`,
        filter: `blur(${35 + (3 - depth) * 5}px)`,
        opacity: glowOpacity,
        scale: glowScale,
        left: initialX,
        top: initialY,
        x,
        y,
      }}
      animate={{
        // Subtle floating animation on top of parallax
        translateX: [0, 15 / depth, -10 / depth, 5 / depth, 0],
        translateY: [0, -20 / depth, 10 / depth, -5 / depth, 0],
      }}
      transition={{
        duration,
        delay,
        repeat: Infinity,
        ease: 'easeInOut',
      }}
    />
  );
};

// Grid line component
const GridBackground: React.FC<{ isDarkMode: boolean }> = ({ isDarkMode }) => (
  <div
    style={{
      position: 'absolute',
      inset: 0,
      backgroundImage: `
        linear-gradient(${isDarkMode ? 'rgba(255,255,255,0.03)' : 'rgba(255,255,255,0.1)'} 1px, transparent 1px),
        linear-gradient(90deg, ${isDarkMode ? 'rgba(255,255,255,0.03)' : 'rgba(255,255,255,0.1)'} 1px, transparent 1px)
      `,
      backgroundSize: '50px 50px',
    }}
  />
);

const Login: React.FC = () => {
  const { token } = theme.useToken();
  const [loading, setLoading] = useState(false);
  const { login } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();

  // Mouse tracking for parallax effect
  const leftPanelRef = useRef<HTMLDivElement>(null);
  const mouseX = useMotionValue(0);
  const mouseY = useMotionValue(0);

  const handleMouseMove = useCallback((e: React.MouseEvent<HTMLDivElement>) => {
    if (!leftPanelRef.current) return;
    const rect = leftPanelRef.current.getBoundingClientRect();
    mouseX.set(e.clientX - rect.left);
    mouseY.set(e.clientY - rect.top);
  }, [mouseX, mouseY]);

  // Detect dark mode based on background color luminance
  const isDarkMode = useMemo(() => {
    const bgColor = token.colorBgLayout;
    if (bgColor.startsWith('#')) {
      const hex = bgColor.slice(1);
      const r = parseInt(hex.slice(0, 2), 16);
      const g = parseInt(hex.slice(2, 4), 16);
      const b = parseInt(hex.slice(4, 6), 16);
      const luminance = (0.299 * r + 0.587 * g + 0.114 * b) / 255;
      return luminance < 0.5;
    }
    return false;
  }, [token.colorBgLayout]);

  // Theme-aware colors
  const panelBackground = useMemo(() => {
    if (isDarkMode) {
      return 'linear-gradient(135deg, #1a1a2e 0%, #16213e 50%, #0f3460 100%)';
    }
    return `linear-gradient(135deg, ${token.colorPrimary} 0%, #667eea 50%, #764ba2 100%)`;
  }, [isDarkMode, token.colorPrimary]);

  const orbColors = useMemo(() => {
    if (isDarkMode) {
      return ['#4a90d9', '#7c3aed', '#2dd4bf', '#f472b6'];
    }
    return ['#fff', '#ffd700', '#00d4ff', '#ff6b6b'];
  }, [isDarkMode]);

  // Try to get the return URL from location state
  const fromLocation = location.state?.from;
  const from = fromLocation
    ? `${fromLocation.pathname}${fromLocation.search}${fromLocation.hash}`
    : '/client/admin';

  console.log('🔐 Login: Authentication redirect info', {
    fromLocation,
    from,
    locationState: location.state
  });

  const onFinish = async (values: { username: string; password: string }) => {
    try {
      setLoading(true);
      const success = await login(values.username, values.password);

      if (success) {
        message.success('Login successful');
        console.log('🔐 Login: Success, redirecting to:', from);
        navigate(from, { replace: true });
      } else {
        message.error('Invalid username or password');
      }
    } catch (error) {
      message.error('An error occurred during login');
      console.error('Login error:', error);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div
      style={{
        display: 'flex',
        minHeight: '100vh',
        width: '100%',
      }}
    >
      {/* Left Panel - Animated Background with Parallax */}
      <motion.div
        ref={leftPanelRef}
        onMouseMove={handleMouseMove}
        initial={{ x: -100, opacity: 0 }}
        animate={{ x: 0, opacity: 1 }}
        transition={{ duration: 0.6, ease: 'easeOut' }}
        style={{
          flex: 1,
          background: panelBackground,
          position: 'relative',
          overflow: 'hidden',
          display: 'flex',
          flexDirection: 'column',
          justifyContent: 'center',
          alignItems: 'center',
          padding: 40,
          cursor: 'default',
        }}
      >
        {/* Subtle grid overlay */}
        <GridBackground isDarkMode={isDarkMode} />

        {/* Interactive floating orbs with parallax + glow */}
        <InteractiveOrb
          size={300}
          color={orbColors[0]}
          initialX="10%"
          initialY="20%"
          duration={20}
          delay={0}
          depth={1}
          mouseX={mouseX}
          mouseY={mouseY}
          containerRef={leftPanelRef}
        />
        <InteractiveOrb
          size={200}
          color={orbColors[1]}
          initialX="60%"
          initialY="60%"
          duration={25}
          delay={2}
          depth={2}
          mouseX={mouseX}
          mouseY={mouseY}
          containerRef={leftPanelRef}
        />
        <InteractiveOrb
          size={250}
          color={orbColors[2]}
          initialX="70%"
          initialY="10%"
          duration={22}
          delay={1}
          depth={3}
          mouseX={mouseX}
          mouseY={mouseY}
          containerRef={leftPanelRef}
        />
        <InteractiveOrb
          size={180}
          color={orbColors[3]}
          initialX="20%"
          initialY="70%"
          duration={18}
          delay={3}
          depth={2}
          mouseX={mouseX}
          mouseY={mouseY}
          containerRef={leftPanelRef}
        />

        {/* Branding content */}
        <motion.div
          initial={{ y: 20, opacity: 0 }}
          animate={{ y: 0, opacity: 1 }}
          transition={{ delay: 0.3, duration: 0.5 }}
          style={{
            position: 'relative',
            zIndex: 1,
            textAlign: 'center',
            color: '#fff',
          }}
        >
          {/* NCTL Logo */}
          <motion.div
            initial={{ scale: 0.8, opacity: 0 }}
            animate={{ scale: 1, opacity: 1 }}
            transition={{
              delay: 0.3,
              duration: 0.6,
              type: 'spring',
              stiffness: 120,
            }}
            style={{
              marginBottom: 32,
              position: 'relative',
            }}
          >
            {/* Subtle glow behind logo */}
            <motion.div
              animate={{
                opacity: [0.4, 0.7, 0.4],
              }}
              transition={{
                duration: 4,
                repeat: Infinity,
                ease: 'easeInOut',
              }}
              style={{
                position: 'absolute',
                top: '50%',
                left: '50%',
                transform: 'translate(-50%, -50%)',
                width: 250,
                height: 120,
                borderRadius: '50%',
                background: 'radial-gradient(circle, rgba(255,255,255,0.3) 0%, transparent 70%)',
                filter: 'blur(30px)',
                zIndex: 0,
              }}
            />

            {/* Logo */}
            <motion.img
              src="https://static1.squarespace.com/static/5b4e0bc770e802facf27e787/t/5cd049007208440001ea86fc/1557154051187/White+Letters.png?format=1000w"
              alt="NCTL Logo"
              whileHover={{ scale: 1.05 }}
              transition={{ type: 'spring', stiffness: 300 }}
              style={{
                position: 'relative',
                zIndex: 1,
                height: 140,
                objectFit: 'contain',
                filter: 'drop-shadow(0 4px 20px rgba(0,0,0,0.3))',
                cursor: 'pointer',
              }}
            />
          </motion.div>

          <Text
            style={{
              color: 'rgba(255,255,255,0.85)',
              fontSize: 18,
              display: 'block',
              textShadow: '0 1px 10px rgba(0,0,0,0.2)',
            }}
          >
            Laboratory Information Management System
          </Text>

          {/* Decorative line */}
          <motion.div
            initial={{ width: 0 }}
            animate={{ width: 80 }}
            transition={{ delay: 0.6, duration: 0.4 }}
            style={{
              height: 3,
              background: 'rgba(255,255,255,0.5)',
              borderRadius: 2,
              margin: '24px auto',
            }}
          />

          <Text
            style={{
              color: 'rgba(255,255,255,0.7)',
              fontSize: 14,
              display: 'block',
            }}
          >
            Precision. Compliance. Efficiency.
          </Text>
        </motion.div>
      </motion.div>

      {/* Right Panel - Login Form */}
      <motion.div
        initial={{ x: 100, opacity: 0 }}
        animate={{ x: 0, opacity: 1 }}
        transition={{ duration: 0.6, ease: 'easeOut' }}
        style={{
          position: 'relative',
          width: 700,
          minWidth: 600,
          display: 'flex',
          flexDirection: 'column',
          justifyContent: 'center',
          alignItems: 'center',
          padding: '40px 60px',
          backgroundColor: isDarkMode ? '#141414' : '#fff',
          boxShadow: isDarkMode
            ? '-10px 0 40px rgba(0,0,0,0.5)'
            : '-10px 0 40px rgba(0,0,0,0.1)',
        }}
      >
        {/* Centered form container */}
        <div style={{ width: '100%', maxWidth: 400 }}>
          <div style={{ marginBottom: 32, textAlign: 'center' }}>
            <Title
              level={2}
              style={{
                marginBottom: 8,
                color: isDarkMode ? '#fff' : '#1a1a2e',
              }}
            >
              Welcome back
            </Title>
            <Text
              style={{
                color: isDarkMode ? 'rgba(255,255,255,0.65)' : 'rgba(0,0,0,0.45)',
                fontSize: 16,
              }}
            >
              Sign in to your account to continue
            </Text>
          </div>

          <Form
            name="login"
            className={`login-form ${isDarkMode ? 'login-form-dark' : ''}`}
            onFinish={onFinish}
            layout="vertical"
            size="large"
          >
          <Form.Item
            name="username"
            label={<span style={{ fontWeight: 500 }}>Username</span>}
            rules={[{ required: true, message: 'Please enter your username' }]}
            style={{ marginBottom: 20 }}
          >
            <Input
              prefix={<UserOutlined style={{ color: token.colorTextQuaternary }} />}
              placeholder="Enter your username"
              style={{ height: 48 }}
            />
          </Form.Item>

          <Form.Item
            name="password"
            label={<span style={{ fontWeight: 500 }}>Password</span>}
            rules={[{ required: true, message: 'Please enter your password' }]}
            style={{ marginBottom: 24 }}
          >
            <Input.Password
              prefix={<LockOutlined style={{ color: token.colorTextQuaternary }} />}
              placeholder="Enter your password"
              style={{ height: 48 }}
            />
          </Form.Item>

          <Form.Item style={{ marginBottom: 16 }}>
            <motion.button
              type="submit"
              disabled={loading}
              style={{
                width: '100%',
                height: 48,
                border: 'none',
                borderRadius: 8,
                backgroundColor: token.colorPrimary,
                color: '#fff',
                fontSize: 16,
                fontWeight: 500,
                cursor: loading ? 'not-allowed' : 'pointer',
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center',
              }}
              whileHover={!loading ? { scale: 1.01, brightness: 1.1 } : {}}
              whileTap={!loading ? { scale: 0.99 } : {}}
            >
              <AnimatePresence mode="wait">
                {loading ? (
                  <motion.div
                    key="loading"
                    initial={{ opacity: 0 }}
                    animate={{ opacity: 1 }}
                    exit={{ opacity: 0 }}
                    style={{ display: 'flex', alignItems: 'center', gap: 8 }}
                  >
                    <LoadingOutlined style={{ fontSize: 18 }} />
                    <span>Signing in...</span>
                  </motion.div>
                ) : (
                  <motion.span
                    key="text"
                    initial={{ opacity: 0 }}
                    animate={{ opacity: 1 }}
                    exit={{ opacity: 0 }}
                  >
                    Sign in
                  </motion.span>
                )}
              </AnimatePresence>
            </motion.button>
          </Form.Item>

          <Form.Item style={{ marginBottom: 0, textAlign: 'center' }}>
            <a
              href="/Identity/Account/ForgotPassword"
              style={{ color: token.colorPrimary }}
            >
              Forgot your password?
            </a>
          </Form.Item>
          </Form>
        </div>

        {/* Footer - at bottom of right panel */}
        <div
          style={{
            position: 'absolute',
            bottom: 24,
            left: 0,
            right: 0,
            textAlign: 'center',
          }}
        >
          <Text
            style={{
              color: isDarkMode ? 'rgba(255,255,255,0.45)' : 'rgba(0,0,0,0.35)',
              fontSize: 12,
            }}
          >
            © {new Date().getFullYear()} NCTL. All rights reserved.
          </Text>
        </div>
      </motion.div>
    </div>
  );
};

export default Login;
