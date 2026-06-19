import React, { useEffect, useRef, useState } from 'react';
import { motion, AnimatePresence, Variants } from 'framer-motion';
import { Link, useLocation } from 'react-router-dom';
import { X, FlaskConical, Users, Package, FileText, Settings, ChevronRight, BarChart3, Shield, Beaker, ClipboardList, Hash, Calendar, Bell, HelpCircle, LogOut, TestTube, TrendingUp } from 'lucide-react';
import { NCIconButton, NCAvatar } from '../base';

interface SidebarProps {
  isOpen: boolean;
  onClose: () => void;
  userName?: string;
  userEmail?: string;
  userAvatar?: string;
}

interface NavItem {
  id: string;
  label: string;
  icon: React.ReactNode;
  path: string;
  badge?: number | string;
  description?: string;
}

interface NavSection {
  id: string;
  title: string;
  items: NavItem[];
}

const Sidebar: React.FC<SidebarProps> = ({ isOpen, onClose, userName = 'John Doe', userEmail = 'john.doe@example.com', userAvatar }) => {
  const location = useLocation();
  const navRef = useRef<HTMLElement>(null);
  const [showScrollIndicator, setShowScrollIndicator] = useState(false);

  // Close sidebar on route change
  useEffect(() => {
    onClose();
  }, [location.pathname]);

  // Close on Escape key
  useEffect(() => {
    const handleEscape = (e: KeyboardEvent) => {
      if (e.key === 'Escape' && isOpen) {
        onClose();
      }
    };

    document.addEventListener('keydown', handleEscape);
    return () => document.removeEventListener('keydown', handleEscape);
  }, [isOpen, onClose]);

  // Lock body scroll when sidebar is open on mobile
  useEffect(() => {
    if (isOpen && window.innerWidth < 768) {
      document.body.style.overflow = 'hidden';
    } else {
      document.body.style.overflow = '';
    }

    return () => {
      document.body.style.overflow = '';
    };
  }, [isOpen]);

  // Check if content is scrollable and update scroll indicator
  useEffect(() => {
    const checkScrollable = () => {
      if (navRef.current) {
        const hasScroll = navRef.current.scrollHeight > navRef.current.clientHeight;
        const isAtBottom = navRef.current.scrollTop + navRef.current.clientHeight >= navRef.current.scrollHeight - 5;
        setShowScrollIndicator(hasScroll && !isAtBottom);
      }
    };

    const handleScroll = () => {
      checkScrollable();
    };

    // Initial check
    if (isOpen) {
      setTimeout(checkScrollable, 100);
    }

    const navElement = navRef.current;
    if (navElement) {
      navElement.addEventListener('scroll', handleScroll);
    }

    return () => {
      if (navElement) {
        navElement.removeEventListener('scroll', handleScroll);
      }
    };
  }, [isOpen, location.pathname]);

  const navSections: NavSection[] = [
    {
      id: 'quick-actions',
      title: 'Quick Actions',
      items: [
        {
          id: 'samples',
          label: 'Samples',
          icon: <FileText className="w-5 h-5" />,
          path: '/samples',
          description: 'View all your test results in one place'
        },
        {
          id: 'clients',
          label: 'Clients',
          icon: <Users className="w-5 h-5" />,
          path: '/clients',
          description: 'View all your clients in one place'
        },
        {
          id: 'orders',
          label: 'Orders',
          icon: <Package className="w-5 h-5" />,
          path: '/orders',
          description: 'View all your orders in one place'
        },
        {
          id: 'analytics',
          label: 'Analytics',
          icon: <TrendingUp className="w-5 h-5" />,
          path: '/analytics',
          description: 'Comprehensive test results and analysis data'
        },
        {
          id: 'settings',
          label: 'Settings',
          icon: <Settings className="w-5 h-5" />,
          path: '/settings',
          description: 'Manage your account'
        }
      ]
    },
    {
      id: 'main',
      title: 'Main',
      items: [
        {
          id: 'dashboard',
          label: 'Dashboard',
          icon: <BarChart3 className="w-5 h-5" />,
          path: '/',
          description: 'Overview and analytics'
        },
        {
          id: 'potency-target-queue',
          label: 'Potency Queue',
          icon: <Beaker className="w-5 h-5" />,
          path: '/potency-target-queue',
          badge: '12',
          description: 'Review potency targets'
        },
        {
          id: 'samples',
          label: 'Samples',
          icon: <FlaskConical className="w-5 h-5" />,
          path: '/samples',
          description: 'Manage lab samples'
        },
        {
          id: 'manifests',
          label: 'Manifests',
          icon: <ClipboardList className="w-5 h-5" />,
          path: '/manifests',
          description: 'Sample manifests'
        },
        {
          id: 'metrc-manifests',
          label: 'Metrc Manifests',
          icon: <Hash className="w-5 h-5" />,
          path: '/metrc-manifests',
          description: 'Metrc integration'
        }
      ]
    },
    {
      id: 'management',
      title: 'Management',
      items: [
        {
          id: 'users',
          label: 'Users',
          icon: <Shield className="w-5 h-5" />,
          path: '/users',
          description: 'User administration'
        },
        {
          id: 'reports',
          label: 'Reports',
          icon: <FileText className="w-5 h-5" />,
          path: '/reports',
          description: 'Generate reports'
        },
        {
          id: 'calendar',
          label: 'Calendar',
          icon: <Calendar className="w-5 h-5" />,
          path: '/calendar',
          description: 'Schedule management'
        }
      ]
    },
    {
      id: 'settings',
      title: 'Settings',
      items: [
        {
          id: 'notifications',
          label: 'Notifications',
          icon: <Bell className="w-5 h-5" />,
          path: '/notifications',
          badge: '3',
          description: 'Notification preferences'
        },
        {
          id: 'settings',
          label: 'Settings',
          icon: <Settings className="w-5 h-5" />,
          path: '/settings',
          description: 'System configuration'
        },
        {
          id: 'help',
          label: 'Help & Support',
          icon: <HelpCircle className="w-5 h-5" />,
          path: '/help',
          description: 'Get assistance'
        },
        {
          id: 'test-app-controls',
          label: 'Test Components',
          icon: <TestTube className="w-5 h-5" />,
          path: '/test-app-controls',
          description: 'Test base components'
        }
      ]
    }
  ];

  const isActiveRoute = (path: string) => {
    if (path === '/' && location.pathname === '/') return true;
    if (path !== '/' && location.pathname.startsWith(path)) return true;
    return false;
  };

  const sidebarVariants: Variants = {
    open: {
      x: 0,
      transition: {
        type: "spring",
        stiffness: 400,
        damping: 40
      }
    },
    closed: {
      x: '-100%',
      transition: {
        type: "spring",
        stiffness: 400,
        damping: 40
      }
    }
  };

  const overlayVariants: Variants = {
    open: {
      opacity: 1,
      transition: {
        duration: 0.3
      }
    },
    closed: {
      opacity: 0,
      transition: {
        duration: 0.3
      }
    }
  };

  const itemVariants: Variants = {
    open: {
      opacity: 1,
      x: 0,
      transition: {
        type: "spring",
        stiffness: 300,
        damping: 24
      }
    },
    closed: {
      opacity: 0,
      x: -20,
      transition: {
        duration: 0.2
      }
    }
  };

  return (
      <AnimatePresence>
        {isOpen && (
            <>
              {/* Overlay for closing sidebar when clicking outside */}
              <motion.div
                  className="fixed inset-0 bg-black/50 backdrop-blur-sm z-40"
                  variants={overlayVariants}
                  initial="closed"
                  animate="open"
                  exit="closed"
                  onClick={onClose}
                  aria-hidden="true"
              />

              {/* Sidebar */}
              <motion.aside
                  className="fixed top-0 left-0 h-full w-72 bg-content1 border-r border-divider shadow-xl z-50 overflow-hidden dark:bg-content1"
                  variants={sidebarVariants}
                  initial="closed"
                  animate="open"
                  exit="closed"
              >
                <div className="flex flex-col h-full">
                  {/* Header */}
                  <div className="flex items-center justify-between p-4 border-b border-divider">
                    <div className="flex items-center gap-3">
                      <Package className="w-8 h-8 text-primary" />
                      <div>
                        <h2 className="text-lg font-semibold text-foreground">NCCP Portal</h2>
                        <p className="text-xs text-default-500">LIMS System</p>
                      </div>
                    </div>
                    <NCIconButton
                        variant="light"
                        size="sm"
                        onPress={onClose}
                        aria-label="Close sidebar"
                    >
                      <X className="w-5 h-5" />
                    </NCIconButton>
                  </div>

                  {/* User Profile Section */}
                  <div className="p-4 border-b border-divider">
                    <div className="flex items-center gap-3">
                      <NCAvatar
                          src={userAvatar}
                          name={userName}
                          size="md"
                          isBordered
                          color="primary"
                      />
                      <div className="flex-1 min-w-0">
                        <p className="text-sm font-medium text-foreground truncate">{userName}</p>
                        <p className="text-xs text-default-500 truncate">{userEmail}</p>
                      </div>
                      <ChevronRight className="w-4 h-4 text-default-400" />
                    </div>
                  </div>

                  {/* Navigation with scroll indicator */}
                  <div className="flex-1 relative overflow-hidden">
                    {/* Navigation scrollable area */}
                    <nav ref={navRef} className="h-full overflow-y-auto py-4 px-3 hide-scrollbar">
                      {navSections.map((section, sectionIndex) => (
                          <motion.div
                              key={section.id}
                              initial="closed"
                              animate="open"
                              exit="closed"
                              variants={{
                                open: {
                                  transition: {
                                    staggerChildren: 0.05,
                                    delayChildren: sectionIndex * 0.1
                                  }
                                }
                              }}
                              className="mb-6"
                          >
                            <motion.h3
                                variants={itemVariants}
                                className="text-xs font-semibold text-default-500 uppercase tracking-wider px-3 mb-2"
                            >
                              {section.title}
                            </motion.h3>
                            <div className="space-y-1">
                              {section.items.map((item) => (
                                  <motion.div key={item.id} variants={itemVariants}>
                                    <Link
                                        to={item.path}
                                        className={`flex items-center gap-3 px-3 py-2.5 rounded-lg transition-all duration-200 group relative ${
                                            isActiveRoute(item.path)
                                                ? "bg-primary/10 text-primary"
                                                : "text-default-700 hover:bg-default-100 hover:text-foreground"
                                        }`}
                                    >
                                      {/* Active Indicator */}
                                      {isActiveRoute(item.path) && (
                                          <motion.div
                                              className="absolute left-0 top-1/2 -translate-y-1/2 w-1 h-8 bg-primary rounded-r-full"
                                              layoutId="activeIndicator"
                                              transition={{
                                                type: "spring",
                                                stiffness: 400,
                                                damping: 30
                                              }}
                                          />
                                      )}

                                      {/* Icon */}
                                      <div className={`flex items-center justify-center w-10 h-10 rounded-lg transition-colors ${
                                          isActiveRoute(item.path)
                                              ? "bg-primary/20 text-primary"
                                              : "bg-default-100 text-default-500 group-hover:bg-primary/10 group-hover:text-primary"
                                      }`}>
                                        {item.icon}
                                      </div>

                                      {/* Label & Description */}
                                      <div className="flex-1 min-w-0">
                                        <p className="text-sm font-medium text-foreground">{item.label}</p>
                                        {item.description && (
                                            <p className="text-xs text-default-500 truncate">{item.description}</p>
                                        )}
                                      </div>

                                      {/* Badge */}
                                      {item.badge && (
                                          <span className="px-2 py-0.5 text-xs font-medium bg-primary text-primary-foreground rounded-full">
                                {item.badge}
                              </span>
                                      )}
                                    </Link>
                                  </motion.div>
                              ))}
                            </div>
                          </motion.div>
                      ))}
                    </nav>

                    {/* Bottom fade/blur indicator - only show when scrollable */}
                    <AnimatePresence>
                      {showScrollIndicator && (
                          <motion.div
                              className="absolute bottom-0 left-0 right-0 h-24 pointer-events-none bg-gradient-to-t from-content1 via-content1/95 to-transparent"
                              initial={{ opacity: 0 }}
                              animate={{ opacity: 1 }}
                              exit={{ opacity: 0 }}
                              transition={{ duration: 0.2 }}
                          />
                      )}
                    </AnimatePresence>
                  </div>

                  {/* Footer */}
                  <div className="p-4 border-t border-divider">
                    <motion.button
                        className="flex items-center gap-3 w-full px-3 py-2.5 rounded-lg text-default-700 hover:bg-danger/10 hover:text-danger transition-colors"
                        whileHover={{ scale: 1.02 }}
                        whileTap={{ scale: 0.98 }}
                        onClick={() => console.log('Logout')}
                    >
                      <LogOut className="w-5 h-5" />
                      <span className="text-sm font-medium">Logout</span>
                    </motion.button>
                  </div>
                </div>
              </motion.aside>
            </>
        )}
      </AnimatePresence>
  );
};

export default Sidebar;