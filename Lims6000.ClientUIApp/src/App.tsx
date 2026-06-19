// src/App.tsx
import React, { useEffect } from 'react';
import { ConfigProvider, App as AntApp } from 'antd';
import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom';

// Import authentication components
import { authService } from '../src/sections/admin/auth/authService';
import PrivateRoute from '../src/sections/admin/auth/PrivateRoute';

// Import layout components
import { limsTheme } from './config/theme';
import { NavigationProtectionProvider } from './contexts/NavigationProtectionContext';
import { ThemeProvider, useTheme } from './contexts/ThemeContext';
import './styles/global.css';
import { AuthProvider } from './sections/admin/auth/AuthContext';
import Login from './sections/admin/auth/Login';
import Unauthorized from './sections/admin/auth/Unauthorized';
import Dashboard from './sections/admin/dashboard/Dashboard';
import AnalyticalBatchSopDetail from './sections/admin/analyticalBatchSop/AnalyticalBatchSopDetail';
import AnalyticalBatchSopManagement from './sections/admin/analyticalBatchSop/AnalyticalBatchSopManagement';
import CcCompoundManagement from './sections/admin/basicTables/CcCompoundManagement';
import CompoundManagement from './sections/admin/basicTables/CompoundManagement';
import ControlSampleSpecificationManagement from './sections/admin/basicTables/ControlSampleSpecificationManagement';
import DBEnumManagement from './sections/admin/basicTables/DBEnumManagement';
import FileParserManagement from './sections/admin/basicTables/FileParserManagement';
import ItemTypeManagement from './sections/admin/basicTables/ItemTypeManagement';
import NavMenuItemManagement from './sections/admin/basicTables/NavMenuItemManagement';
import NeededByManagement from './sections/admin/basicTables/NeededByManagement';
import PanelGroupManagement from './sections/admin/basicTables/PanelGroupManagement';
import PanelManagement from './sections/admin/basicTables/PanelManagement';
import PotencyCategoryManagement from './sections/admin/basicTables/PotencyCategoryManagement';
import TestCategoryManagement from './sections/admin/basicTables/TestCategoryManagement';
import ClientLicenseCategoryManagement from './sections/admin/clients/ClientLicenseCategoryManagement';
import ClientLicenseTypeManagement from './sections/admin/clients/ClientLicenseTypeManagement';
import ClientManagement from './sections/admin/clients/ClientManagement';
import InstrumentManagement from './sections/admin/labAssets/InstrumentManagement';
import { LabAssetVendorManagement, LabAssetTypeManagement, PurchasedReagentLabAssetManagement, PreparedReagentLabAssetManagement, DurableLabAssetManagement } from './sections/admin/labAssets';
import PrepBatchSopDetail from './sections/admin/prepBatchSop/PrepBatchSopDetail';
import PrepBatchSopManagement from './sections/admin/prepBatchSop/PrepBatchSopManagement';
import ReagentPrepLogBatchSopDetail from './sections/admin/reagentPrepLogBatchSop/ReagentPrepLogBatchSopDetail';
import ReagentPrepLogBatchSopManagement from './sections/admin/reagentPrepLogBatchSop/ReagentPrepLogBatchSopManagement';
import RoleManagement from './sections/admin/users/RoleManagement';
import UserManagement from './sections/admin/users/UserManagement';
import PermissionManagement from './sections/admin/users/PermissionManagement';
import AppLayout from './sections/shared/components/AppLayout';
import MainLayout from './components/MainLayout';
import ErrorBoundary from './sections/shared/components/ErrorBoundary';
import NotFound from './sections/shared/pages/NotFound';
import MainDashboard from './sections/main/MainDashboard';
import PlaceholderPage from './sections/main/PlaceholderPage';
import DebugLabContext from './components/DebugLabContext';
import BlazorPageRedirect from './components/BlazorPageRedirect';
import MetrcReceiving from './sections/receiving/MetrcReceiving';
import ImportManifestFromFile from './sections/receiving/ImportManifestFromFile';
import { PrepBatchManagement, PrepBatchBenchSheet } from './sections/batch/prepBatch';
import { SampleReporting } from './sections/reporting';
import TerpenesAnalysis from './sections/analysis/terpenes/TerpenesAnalysis';

// Internal component that uses theme context
const AppContent: React.FC = () => {
    const { currentTheme, themeMode } = useTheme();

    // Debug logging for AppContent
    console.log('🎨 AppContent: Rendering with theme:', themeMode);

    // Apply theme-specific CSS classes to body
    React.useEffect(() => {
        const body = document.body;

        // Remove all theme classes
        body.classList.remove('material-theme', 'dark-theme');

        // Add appropriate theme classes
        if (themeMode.startsWith('material')) {
            body.classList.add('material-theme');
        }
        if (themeMode.includes('dark')) {
            body.classList.add('dark-theme');
        }

        return () => {
            // Cleanup on unmount
            body.classList.remove('material-theme', 'dark-theme');
        };
    }, [themeMode]);

    return (
        <ConfigProvider theme={currentTheme}>
            <AuthProvider>
                <AntApp>
                    <ErrorBoundary>
                        <Router>
                            <NavigationProtectionProvider>
                                <Routes>
                                    {/* Public routes */}
                                    <Route path="/client/login" element={<Login />} />
                                    <Route path="/client/unauthorized" element={<Unauthorized />} />

                                    {/* Protected routes - all routes that require authentication */}
                                    <Route path="/client" element={<PrivateRoute />}>
                                        {/* Root redirect to admin */}
                                        <Route index element={<Navigate to="/client/admin" replace />} />

                                        {/* All routes wrapped in MainLayout */}
                                        <Route element={<MainLayout />}>
                                            {/* Main workflow sections */}
                                            <Route path="receiving/import-metrc" element={<MetrcReceiving />} />
                                            <Route path="ImportManifest" element={<ImportManifestFromFile />} />
                                            <Route path="receiving/current-manifests" element={<PlaceholderPage title="Current Manifests" />} />
                                            <Route path="receiving/manifest-archive" element={<PlaceholderPage title="Manifest Archive" />} />
                                            <Route path="metrc-reporting" element={<SampleReporting />} />
                                            <Route path="prep-pending" element={<PlaceholderPage title="Prep - Pending" />} />
                                            <Route path="analysis-pending" element={<PlaceholderPage title="Analysis-Pending" />} />
                                            <Route path="primary-review-pending" element={<PlaceholderPage title="Primary Review-Pending" />} />

                                            {/* Analysis sections */}
                                            <Route path="analysis/terpenes" element={<TerpenesAnalysis />} />

                                            {/* Admin section */}
                                            <Route path="admin" element={<PrivateRoute requiredRoles={['Admin']} />}>
                                                <Route element={<AppLayout />}>
                                                    <Route index element={<Dashboard />} />
                                                    <Route path="prep-batch-sop" element={<PrepBatchSopManagement />} />
                                                    <Route path="prep-batch-sop/:id" element={<PrepBatchSopDetail />} />
                                                    <Route path="reagent-prep-log-batch-sop" element={<ReagentPrepLogBatchSopManagement />} />
                                                    <Route path="reagent-prep-log-batch-sop/:id" element={<ReagentPrepLogBatchSopDetail />} />
                                                    <Route path="analytical-batch-sop" element={<AnalyticalBatchSopManagement />} />
                                                    <Route path="analytical-batch-sop/:id" element={<AnalyticalBatchSopDetail />} />
                                                    <Route path="compound-management" element={<CompoundManagement />} />
                                                    <Route path="cc-compound-management" element={<CcCompoundManagement />} />
                                                    <Route path="db-enum-management" element={<DBEnumManagement />} />
                                                    <Route path="file-parser-management" element={<FileParserManagement />} />
                                                    <Route path="nav-menu-management" element={<NavMenuItemManagement />} />
                                                    <Route path="panel-management" element={<PanelManagement />} />
                                                    <Route path="item-type-management" element={<ItemTypeManagement />} />
                                                    <Route path="instrument-management" element={<InstrumentManagement />} />
                                                    <Route path="lab-asset-vendors" element={<LabAssetVendorManagement />} />
                                                    <Route path="lab-asset-types" element={<LabAssetTypeManagement />} />
                                                    <Route path="purchased-reagent-lab-assets" element={<PurchasedReagentLabAssetManagement />} />
                                                    <Route path="prepared-reagent-lab-assets" element={<PreparedReagentLabAssetManagement />} />
                                                    <Route path="durable-lab-assets" element={<DurableLabAssetManagement />} />
                                                    <Route path="needed-by-management" element={<NeededByManagement />} />
                                                    <Route path="panel-group-management" element={<PanelGroupManagement />} />
                                                    <Route path="test-category-management" element={<TestCategoryManagement />} />
                                                    <Route path="clients" element={<ClientManagement />} />
                                                    <Route path="client-license-category" element={<ClientLicenseCategoryManagement />} />
                                                    <Route path="client-license-type" element={<ClientLicenseTypeManagement />} />
                                                    <Route path="potency-category-management" element={<PotencyCategoryManagement />} />
                                                    <Route path="control-sample-specification-management" element={<ControlSampleSpecificationManagement />} />
                                                    <Route path="role-management" element={<RoleManagement />} />
                                                    <Route path="user-management" element={<UserManagement />} />
                                                    <Route path="permission-management" element={<PermissionManagement />} />
                                                    <Route path="debug/lab-context" element={<DebugLabContext />} />
                                                </Route>
                                            </Route>

                                            {/* Prep Batch Management - Generic for all assay types */}
                                            <Route path="prep-batch/:assayType" element={<PrepBatchManagement />} />
                                            <Route path="prep-batch/:assayType/:sopId" element={<PrepBatchManagement />} />
                                            
                                            {/* Prep Batch Bench Sheet */}
                                            <Route path="prep-batch/bench-sheet/:batchId" element={<PrepBatchBenchSheet />} />

                                            {/* Catch-all route for Blazor pages accessed through React navigation */}
                                            <Route path="*" element={<BlazorPageRedirect />} />
                                        </Route>
                                    </Route>

                                    {/* Default route - redirect to login */}
                                    <Route path="*" element={<Navigate to="/client/login" />} />
                                </Routes>
                            </NavigationProtectionProvider>
                        </Router>
                    </ErrorBoundary>
                </AntApp>
            </AuthProvider>
        </ConfigProvider>
    );
};

const App: React.FC = () => {
    // Initialize authentication when the app loads
    useEffect(() => {
        authService.initializeAuth();
    }, []);

    return (
        <ThemeProvider>
            <AppContent />
        </ThemeProvider>
    );
};

export default App;