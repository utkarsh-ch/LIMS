import React from 'react';
import { motion } from 'framer-motion';
import { Link } from 'react-router-dom';
import { ArrowLeft, Shield, Lock, Eye, Database, Globe, Mail, Phone } from 'lucide-react';
import { NCButton, NCCard, NCCardBody } from '../../components/base';

const PrivacyPolicy: React.FC = () => {
  const containerVariants = {
    hidden: { opacity: 0, y: 20 },
    visible: {
      opacity: 1,
      y: 0,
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

  return (
    <div className="min-h-screen bg-gray-50 dark:bg-black">
      <div className="container mx-auto px-4 py-8 max-w-4xl">
        <motion.div
          variants={containerVariants}
          initial="hidden"
          animate="visible"
        >
          {/* Header */}
          <motion.div variants={itemVariants} className="mb-8">
            <Link to="/login">
              <NCButton
                variant="light"
                startContent={<ArrowLeft className="w-4 h-4" />}
                className="mb-6"
              >
                Back to Login
              </NCButton>
            </Link>
            
            <div className="flex items-center gap-3 mb-4">
              <div className="p-3 bg-primary-100 dark:bg-primary-900/30 rounded-xl">
                <Shield className="w-8 h-8 text-primary-600 dark:text-primary-400" />
              </div>
              <div>
                <h1 className="text-3xl font-bold text-foreground">Privacy Policy</h1>
                <p className="text-default-500">Last updated: {new Date().toLocaleDateString('en-US', { year: 'numeric', month: 'long', day: 'numeric' })}</p>
              </div>
            </div>
          </motion.div>

          {/* Content */}
          <motion.div variants={itemVariants}>
            <NCCard>
              <NCCardBody className="p-8 space-y-8">
                {/* Introduction */}
                <section>
                  <h2 className="text-2xl font-semibold text-foreground mb-4">Introduction</h2>
                  <p className="text-default-600 leading-relaxed">
                    Northcoast Customers Portal ("we," "our," or "us") is committed to protecting your privacy. 
                    This Privacy Policy explains how we collect, use, disclose, and safeguard your information 
                    when you use our Laboratory Information Management System (LIMS) platform.
                  </p>
                </section>

                {/* Information We Collect */}
                <section>
                  <div className="flex items-center gap-2 mb-4">
                    <Database className="w-5 h-5 text-primary-600" />
                    <h2 className="text-2xl font-semibold text-foreground">Information We Collect</h2>
                  </div>
                  <div className="space-y-3 text-default-600">
                    <div>
                      <h3 className="font-medium text-foreground mb-2">Personal Information</h3>
                      <ul className="list-disc list-inside space-y-1 ml-4">
                        <li>Name and contact information</li>
                        <li>Email address and phone number</li>
                        <li>Company/laboratory affiliation</li>
                        <li>Account credentials</li>
                      </ul>
                    </div>
                    <div>
                      <h3 className="font-medium text-foreground mb-2">Laboratory Data</h3>
                      <ul className="list-disc list-inside space-y-1 ml-4">
                        <li>Sample testing results</li>
                        <li>Potency analysis data</li>
                        <li>Compliance documentation</li>
                        <li>Quality control records</li>
                      </ul>
                    </div>
                    <div>
                      <h3 className="font-medium text-foreground mb-2">Usage Information</h3>
                      <ul className="list-disc list-inside space-y-1 ml-4">
                        <li>Login times and activity logs</li>
                        <li>Features accessed</li>
                        <li>System performance metrics</li>
                      </ul>
                    </div>
                  </div>
                </section>

                {/* How We Use Your Information */}
                <section>
                  <div className="flex items-center gap-2 mb-4">
                    <Eye className="w-5 h-5 text-primary-600" />
                    <h2 className="text-2xl font-semibold text-foreground">How We Use Your Information</h2>
                  </div>
                  <ul className="list-disc list-inside space-y-2 text-default-600 ml-4">
                    <li>To provide and maintain our LIMS services</li>
                    <li>To process and analyze laboratory samples</li>
                    <li>To generate compliance reports and certificates</li>
                    <li>To communicate important updates and notifications</li>
                    <li>To improve our platform and develop new features</li>
                    <li>To ensure regulatory compliance</li>
                    <li>To provide customer support</li>
                  </ul>
                </section>

                {/* Data Security */}
                <section>
                  <div className="flex items-center gap-2 mb-4">
                    <Lock className="w-5 h-5 text-primary-600" />
                    <h2 className="text-2xl font-semibold text-foreground">Data Security</h2>
                  </div>
                  <p className="text-default-600 leading-relaxed mb-3">
                    We implement industry-standard security measures to protect your data:
                  </p>
                  <ul className="list-disc list-inside space-y-2 text-default-600 ml-4">
                    <li>256-bit SSL encryption for data transmission</li>
                    <li>Encrypted data storage with regular backups</li>
                    <li>Multi-factor authentication options</li>
                    <li>Regular security audits and penetration testing</li>
                    <li>Role-based access controls</li>
                    <li>HIPAA-compliant infrastructure</li>
                  </ul>
                </section>

                {/* Data Sharing */}
                <section>
                  <div className="flex items-center gap-2 mb-4">
                    <Globe className="w-5 h-5 text-primary-600" />
                    <h2 className="text-2xl font-semibold text-foreground">Data Sharing and Disclosure</h2>
                  </div>
                  <p className="text-default-600 leading-relaxed mb-3">
                    We do not sell your personal information. We may share your data only in the following circumstances:
                  </p>
                  <ul className="list-disc list-inside space-y-2 text-default-600 ml-4">
                    <li>With your explicit consent</li>
                    <li>To comply with legal obligations and regulatory requirements</li>
                    <li>With trusted service providers who assist in our operations</li>
                    <li>To protect against fraud or security threats</li>
                    <li>In connection with a merger, acquisition, or sale of assets</li>
                  </ul>
                </section>

                {/* Your Rights */}
                <section>
                  <h2 className="text-2xl font-semibold text-foreground mb-4">Your Rights</h2>
                  <p className="text-default-600 leading-relaxed mb-3">
                    You have the following rights regarding your personal information:
                  </p>
                  <ul className="list-disc list-inside space-y-2 text-default-600 ml-4">
                    <li>Access and obtain a copy of your data</li>
                    <li>Request correction of inaccurate information</li>
                    <li>Request deletion of your data (subject to legal requirements)</li>
                    <li>Object to or restrict certain processing</li>
                    <li>Data portability</li>
                    <li>Withdraw consent at any time</li>
                  </ul>
                </section>

                {/* Cookies */}
                <section>
                  <h2 className="text-2xl font-semibold text-foreground mb-4">Cookies and Tracking</h2>
                  <p className="text-default-600 leading-relaxed">
                    We use essential cookies to maintain your session and preferences. We do not use 
                    third-party tracking cookies or advertising cookies. You can manage cookie preferences 
                    through your browser settings.
                  </p>
                </section>

                {/* Contact Information */}
                <section className="border-t pt-8">
                  <h2 className="text-2xl font-semibold text-foreground mb-4">Contact Us</h2>
                  <p className="text-default-600 mb-4">
                    If you have questions about this Privacy Policy or our data practices, please contact us:
                  </p>
                  <div className="bg-gray-100 dark:bg-gray-900 p-4 rounded-lg space-y-2">
                    <div className="flex items-center gap-2 text-default-600">
                      <Mail className="w-4 h-4" />
                      <span>privacy@nccustomersportal.com</span>
                    </div>
                    <div className="flex items-center gap-2 text-default-600">
                      <Phone className="w-4 h-4" />
                      <span>1-800-NCCP-LAB</span>
                    </div>
                    <div className="text-default-600">
                      <p className="font-medium">Northcoast Customers Portal</p>
                      <p>123 Laboratory Way</p>
                      <p>Cleveland, OH 44101</p>
                    </div>
                  </div>
                </section>

                {/* Updates */}
                <section className="text-sm text-default-500 border-t pt-6">
                  <p>
                    We may update this Privacy Policy from time to time. We will notify you of any 
                    changes by posting the new Privacy Policy on this page and updating the "Last updated" 
                    date.
                  </p>
                </section>
              </NCCardBody>
            </NCCard>
          </motion.div>
        </motion.div>
      </div>
    </div>
  );
};

export default PrivacyPolicy;