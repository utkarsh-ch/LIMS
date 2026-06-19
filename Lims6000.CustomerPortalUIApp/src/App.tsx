import './App.css'
import {Routes, Route} from "react-router-dom";
import Home from "./pages/home/Home.tsx";
import PotencyTargetReviewQueue from "./pages/potency-target-queue/PotencyTargetReviewQueue.tsx";
import Clients from "./pages/clients/Clients.tsx";
import Users from "./pages/Users/Users.tsx";
import Manifests from "./pages/manifests/Manifests.tsx";
import MetrcManifests from "./pages/metrc-manifests/MetrcManifests.tsx";
import Samples from "./pages/samples/Samples.tsx";
import Orders from "./pages/orders/Orders.tsx";
import OrderDetail from "./pages/orders/order-detail/OrderDetail.tsx";
import SampleDetail from "./pages/samples/SampleDetails.tsx";
import Analytics from "./pages/analytics/Analytics.tsx";
import TestAppControls from "./pages/test-app-controls/TestAppControls.tsx";
import Settings from "./pages/settings/Settings.tsx";
import Login from "./pages/auth/Login.tsx";
import Unauthorized from "./pages/auth/Unauthorized.tsx";
import PrivacyPolicy from "./pages/legal/PrivacyPolicy.tsx";
import TermsOfService from "./pages/legal/TermsOfService.tsx";
import {useClientStore} from "./stores/useClientStore.ts";
import {useAuthStore} from "./stores/useAuthStore.ts";
import {useEffect} from "react";
import { AppLayout } from "./components/layout";
import { ProtectedRoute } from "./components/auth/ProtectedRoute.tsx";

function App() {
    const fetchLicenseTypes = useClientStore((s) => s.fetchLicenseTypes);
    const initializeAuth = useAuthStore((s) => s.initializeAuth);

    useEffect(() => {
        // Initialize authentication on app start
        initializeAuth();
        fetchLicenseTypes();
    }, [initializeAuth, fetchLicenseTypes]);

  return (
    <>
        <Routes>
            {/* Public Routes - Outside of AppLayout */}
            <Route path="/login" element={<Login />} />
            <Route path="/unauthorized" element={<Unauthorized />} />
            <Route path="/privacy" element={<PrivacyPolicy />} />
            <Route path="/terms" element={<TermsOfService />} />
            
            {/* Protected Routes - Inside AppLayout */}
            <Route path="/" element={
                <ProtectedRoute>
                    <AppLayout />
                </ProtectedRoute>
            }>
                <Route index element={<Home />} />
                <Route path="potency-target-queue" element={<PotencyTargetReviewQueue />} />
                <Route path="clients" element={<Clients />} />
                <Route path="clients/:clientId" element={<Clients />} />
                <Route path="users" element={
                    <ProtectedRoute requiredRole="ClientAdmin">
                        <Users />
                    </ProtectedRoute>
                } />
                <Route path="metrc-manifests" element={<MetrcManifests />} />
                <Route path="manifests" element={<Manifests />} />
                <Route path="samples" element={<Samples />} />
                <Route path="orders" element={<Orders />} />
                <Route path="orders/:orderId" element={<OrderDetail />} />
                <Route path="samples/:sampleId" element={<SampleDetail />} />
                <Route path="analytics" element={<Analytics />} />
                <Route path="test-app-controls" element={
                    <ProtectedRoute requiredRole="ClientAdmin">
                        <TestAppControls />
                    </ProtectedRoute>
                } />
                <Route path="settings" element={<Settings />} />
            </Route>
        </Routes>
    </>
  )
}

export default App
