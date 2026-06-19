import React from 'react';
import { useNavigate } from 'react-router-dom';
import { ShieldX, ArrowLeft, Home } from 'lucide-react';
import { NCButton, NCCard, NCCardBody } from '../../components/base';
import { motion } from 'framer-motion';

export const Unauthorized: React.FC = () => {
  const navigate = useNavigate();

  return (
    <div className="min-h-screen bg-gradient-to-br from-gray-50 to-gray-100 dark:from-gray-900 dark:to-gray-800 flex items-center justify-center p-8">
      <motion.div
        initial={{ opacity: 0, scale: 0.95 }}
        animate={{ opacity: 1, scale: 1 }}
        transition={{ duration: 0.3 }}
        className="max-w-md w-full"
      >
        <NCCard className="shadow-xl">
          <NCCardBody className="text-center py-12 px-8">
            <motion.div
              initial={{ scale: 0 }}
              animate={{ scale: 1 }}
              transition={{ 
                type: "spring",
                stiffness: 260,
                damping: 20,
                delay: 0.1 
              }}
              className="w-20 h-20 bg-danger-100 dark:bg-danger-900/30 rounded-full flex items-center justify-center mx-auto mb-6"
            >
              <ShieldX className="w-10 h-10 text-danger-500" />
            </motion.div>

            <motion.h1
              initial={{ opacity: 0, y: 20 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ delay: 0.2 }}
              className="text-2xl font-bold text-foreground mb-3"
            >
              Access Denied
            </motion.h1>

            <motion.p
              initial={{ opacity: 0, y: 20 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ delay: 0.3 }}
              className="text-default-500 mb-8"
            >
              You don't have permission to access this page. Please contact your administrator if you believe this is an error.
            </motion.p>

            <motion.div
              initial={{ opacity: 0, y: 20 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ delay: 0.4 }}
              className="flex flex-col sm:flex-row gap-3 justify-center"
            >
              <NCButton
                color="default"
                variant="flat"
                onPress={() => navigate(-1)}
                startContent={<ArrowLeft className="w-4 h-4" />}
              >
                Go Back
              </NCButton>
              
              <NCButton
                color="primary"
                onPress={() => navigate('/')}
                startContent={<Home className="w-4 h-4" />}
              >
                Go to Home
              </NCButton>
            </motion.div>

            <motion.div
              initial={{ opacity: 0 }}
              animate={{ opacity: 1 }}
              transition={{ delay: 0.5 }}
              className="mt-8 pt-6 border-t border-divider"
            >
              <p className="text-xs text-default-400">
                Error Code: 403 - Forbidden
              </p>
            </motion.div>
          </NCCardBody>
        </NCCard>
      </motion.div>
    </div>
  );
};

export default Unauthorized;