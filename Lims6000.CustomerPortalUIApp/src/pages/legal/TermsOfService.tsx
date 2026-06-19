import React from 'react';
import { motion } from 'framer-motion';
import { Link } from 'react-router-dom';
import { ArrowLeft, FileText, Scale, AlertCircle, CheckCircle, Ban, Users, DollarSign } from 'lucide-react';
import { NCButton, NCCard, NCCardBody } from '../../components/base';

const TermsOfService: React.FC = () => {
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
                <FileText className="w-8 h-8 text-primary-600 dark:text-primary-400" />
              </div>
              <div>
                <h1 className="text-3xl font-bold text-foreground">Terms of Service</h1>
                <p className="text-default-500">Effective Date: {new Date().toLocaleDateString('en-US', { year: 'numeric', month: 'long', day: 'numeric' })}</p>
              </div>
            </div>
          </motion.div>

          {/* Content */}
          <motion.div variants={itemVariants}>
            <NCCard>
              <NCCardBody className="p-8 space-y-8">
                {/* Agreement */}
                <section>
                  <h2 className="text-2xl font-semibold text-foreground mb-4">1. Agreement to Terms</h2>
                  <p className="text-default-600 leading-relaxed">
                    By accessing or using the Northcoast Customers Portal Laboratory Information Management System 
                    ("Service"), you agree to be bound by these Terms of Service ("Terms"). If you disagree with 
                    any part of these terms, you do not have permission to access the Service.
                  </p>
                </section>

                {/* Definitions */}
                <section>
                  <div className="flex items-center gap-2 mb-4">
                    <Scale className="w-5 h-5 text-primary-600" />
                    <h2 className="text-2xl font-semibold text-foreground">2. Definitions</h2>
                  </div>
                  <div className="space-y-2 text-default-600">
                    <p><strong className="text-foreground">"Service"</strong> refers to the NCCP LIMS platform and all related services.</p>
                    <p><strong className="text-foreground">"User"</strong> means any individual or entity accessing the Service.</p>
                    <p><strong className="text-foreground">"Laboratory"</strong> refers to the licensed testing facility using our Service.</p>
                    <p><strong className="text-foreground">"Sample Data"</strong> includes all testing results, analysis, and related information.</p>
                    <p><strong className="text-foreground">"Compliance Documents"</strong> means certificates, reports, and regulatory filings.</p>
                  </div>
                </section>

                {/* Use of Service */}
                <section>
                  <div className="flex items-center gap-2 mb-4">
                    <Users className="w-5 h-5 text-primary-600" />
                    <h2 className="text-2xl font-semibold text-foreground">3. Use of Service</h2>
                  </div>
                  <div className="space-y-3">
                    <h3 className="font-medium text-foreground">3.1 Eligibility</h3>
                    <p className="text-default-600 ml-4">
                      You must be at least 18 years old and authorized by your laboratory to use this Service. 
                      You represent that you have the authority to bind your organization to these Terms.
                    </p>
                    
                    <h3 className="font-medium text-foreground">3.2 Account Responsibilities</h3>
                    <ul className="list-disc list-inside space-y-1 text-default-600 ml-4">
                      <li>Maintain accurate account information</li>
                      <li>Safeguard login credentials</li>
                      <li>Notify us immediately of unauthorized access</li>
                      <li>Responsible for all activities under your account</li>
                    </ul>

                    <h3 className="font-medium text-foreground">3.3 Acceptable Use</h3>
                    <p className="text-default-600 ml-4">
                      The Service must be used solely for legitimate laboratory testing and compliance purposes 
                      in accordance with applicable laws and regulations.
                    </p>
                  </div>
                </section>

                {/* Prohibited Uses */}
                <section>
                  <div className="flex items-center gap-2 mb-4">
                    <Ban className="w-5 h-5 text-danger-600" />
                    <h2 className="text-2xl font-semibold text-foreground">4. Prohibited Uses</h2>
                  </div>
                  <p className="text-default-600 mb-3">You may not:</p>
                  <ul className="list-disc list-inside space-y-2 text-default-600 ml-4">
                    <li>Use the Service for any illegal or unauthorized purpose</li>
                    <li>Violate any laws, regulations, or compliance requirements</li>
                    <li>Falsify or manipulate testing data or results</li>
                    <li>Attempt to breach or test system security</li>
                    <li>Interfere with or disrupt the Service</li>
                    <li>Scrape, mine, or harvest data without permission</li>
                    <li>Impersonate another user or laboratory</li>
                    <li>Share account credentials with unauthorized parties</li>
                    <li>Use the Service to transmit malware or harmful code</li>
                  </ul>
                </section>

                {/* Data and Privacy */}
                <section>
                  <h2 className="text-2xl font-semibold text-foreground mb-4">5. Data Ownership and Privacy</h2>
                  <div className="space-y-3 text-default-600">
                    <p>
                      <strong className="text-foreground">5.1 Your Data:</strong> You retain ownership of all 
                      sample data, testing results, and other information you input into the Service.
                    </p>
                    <p>
                      <strong className="text-foreground">5.2 License to Use:</strong> You grant us a limited 
                      license to use your data solely to provide the Service and as described in our Privacy Policy.
                    </p>
                    <p>
                      <strong className="text-foreground">5.3 Data Security:</strong> We implement 
                      industry-standard security measures but cannot guarantee absolute security.
                    </p>
                  </div>
                </section>

                {/* Compliance */}
                <section>
                  <div className="flex items-center gap-2 mb-4">
                    <CheckCircle className="w-5 h-5 text-success-600" />
                    <h2 className="text-2xl font-semibold text-foreground">6. Regulatory Compliance</h2>
                  </div>
                  <div className="space-y-3 text-default-600">
                    <p>
                      You acknowledge that cannabis testing is subject to federal, state, and local regulations. 
                      You are solely responsible for:
                    </p>
                    <ul className="list-disc list-inside space-y-1 ml-4">
                      <li>Maintaining required licenses and permits</li>
                      <li>Ensuring testing procedures meet regulatory standards</li>
                      <li>Accurate reporting to regulatory agencies</li>
                      <li>Compliance with chain of custody requirements</li>
                      <li>Meeting state-specific testing requirements</li>
                    </ul>
                  </div>
                </section>

                {/* Fees and Payment */}
                <section>
                  <div className="flex items-center gap-2 mb-4">
                    <DollarSign className="w-5 h-5 text-primary-600" />
                    <h2 className="text-2xl font-semibold text-foreground">7. Fees and Payment</h2>
                  </div>
                  <div className="space-y-3 text-default-600">
                    <p>
                      <strong className="text-foreground">7.1 Subscription Fees:</strong> Paid according to 
                      your selected plan and billing cycle.
                    </p>
                    <p>
                      <strong className="text-foreground">7.2 Payment Terms:</strong> All fees are due in 
                      advance and non-refundable except as required by law.
                    </p>
                    <p>
                      <strong className="text-foreground">7.3 Price Changes:</strong> We may adjust prices 
                      with 30 days notice for monthly plans or at renewal for annual plans.
                    </p>
                    <p>
                      <strong className="text-foreground">7.4 Taxes:</strong> You are responsible for all 
                      applicable taxes except those we are legally required to collect.
                    </p>
                  </div>
                </section>

                {/* Intellectual Property */}
                <section>
                  <h2 className="text-2xl font-semibold text-foreground mb-4">8. Intellectual Property</h2>
                  <p className="text-default-600 leading-relaxed">
                    The Service, including its original content, features, and functionality, is owned by 
                    Northcoast Customers Portal and protected by international copyright, trademark, patent, 
                    trade secret, and other intellectual property laws.
                  </p>
                </section>

                {/* Disclaimers */}
                <section>
                  <div className="flex items-center gap-2 mb-4">
                    <AlertCircle className="w-5 h-5 text-warning-600" />
                    <h2 className="text-2xl font-semibold text-foreground">9. Disclaimers</h2>
                  </div>
                  <div className="bg-warning-50 dark:bg-warning-900/30 p-4 rounded-lg text-default-600">
                    <p className="font-medium mb-2">THE SERVICE IS PROVIDED "AS IS" WITHOUT WARRANTIES OF ANY KIND.</p>
                    <p>
                      We do not warrant that the Service will be uninterrupted, secure, or error-free. 
                      We are not responsible for the accuracy of testing results or compliance with regulations.
                    </p>
                  </div>
                </section>

                {/* Limitation of Liability */}
                <section>
                  <h2 className="text-2xl font-semibold text-foreground mb-4">10. Limitation of Liability</h2>
                  <p className="text-default-600 leading-relaxed">
                    To the maximum extent permitted by law, Northcoast Customers Portal shall not be liable for 
                    any indirect, incidental, special, consequential, or punitive damages, including loss of 
                    profits, data, or business opportunities, even if advised of the possibility of such damages.
                  </p>
                </section>

                {/* Indemnification */}
                <section>
                  <h2 className="text-2xl font-semibold text-foreground mb-4">11. Indemnification</h2>
                  <p className="text-default-600 leading-relaxed">
                    You agree to indemnify and hold harmless Northcoast Customers Portal from any claims, 
                    damages, losses, or expenses arising from your use of the Service, violation of these 
                    Terms, or infringement of any third-party rights.
                  </p>
                </section>

                {/* Termination */}
                <section>
                  <h2 className="text-2xl font-semibold text-foreground mb-4">12. Termination</h2>
                  <div className="space-y-3 text-default-600">
                    <p>
                      Either party may terminate these Terms with 30 days written notice. We may suspend or 
                      terminate immediately for:
                    </p>
                    <ul className="list-disc list-inside space-y-1 ml-4">
                      <li>Violation of these Terms</li>
                      <li>Non-payment of fees</li>
                      <li>Suspected illegal or fraudulent activity</li>
                      <li>Request by law enforcement or regulatory agencies</li>
                    </ul>
                  </div>
                </section>

                {/* Governing Law */}
                <section>
                  <h2 className="text-2xl font-semibold text-foreground mb-4">13. Governing Law</h2>
                  <p className="text-default-600 leading-relaxed">
                    These Terms shall be governed by the laws of Ohio, United States, without regard to its 
                    conflict of law provisions. Any disputes shall be resolved in the courts of Cuyahoga County, Ohio.
                  </p>
                </section>

                {/* Changes to Terms */}
                <section>
                  <h2 className="text-2xl font-semibold text-foreground mb-4">14. Changes to Terms</h2>
                  <p className="text-default-600 leading-relaxed">
                    We reserve the right to modify these Terms at any time. Material changes will be notified 
                    via email or Service announcement. Continued use after changes constitutes acceptance.
                  </p>
                </section>

                {/* Contact */}
                <section className="border-t pt-8">
                  <h2 className="text-2xl font-semibold text-foreground mb-4">15. Contact Information</h2>
                  <div className="bg-gray-100 dark:bg-gray-900 p-4 rounded-lg">
                    <p className="text-default-600 mb-2">For questions about these Terms, contact us at:</p>
                    <div className="space-y-1 text-default-600">
                      <p>Email: legal@nccustomersportal.com</p>
                      <p>Phone: 1-800-NCCP-LAB</p>
                      <p>Address: 123 Laboratory Way, Cleveland, OH 44101</p>
                    </div>
                  </div>
                </section>

                {/* Acceptance */}
                <section className="text-sm text-default-500 border-t pt-6">
                  <p className="font-medium">
                    By using the Service, you acknowledge that you have read, understood, and agree to be 
                    bound by these Terms of Service.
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

export default TermsOfService;