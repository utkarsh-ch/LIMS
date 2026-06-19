import { NCCard, NCCardBody, NCButton } from '../../components/base';
import { NCDropdown, NCDropdownTrigger, NCDropdownMenu, NCDropdownItem } from '../../components/base';
import { NCModal } from '../../components/base';
import SampleQrCodeModal from "./components/SampleQrCodeModal.tsx";
import SampleInfoCard from './components/SampleInfoCard';
import CannabinoidsCard from './components/CannabinoidsCard';
import SafetyCard from './components/SafetyCard';
import TerpenesCard from './components/TerpenesCard';
import OrderInformationCard from './components/OrderInformationCard';
import TestInformationCard from './components/TestInformationCard';
import { useSampleDetail } from './hooks/useSampleDetail';

const SampleDetail = () => {
    const {
        sampleData,
        isSampleLoading,
        isSampleError,
        sampleError,
        isImageOpen,
        setIsImageOpen,
        isQrOpen,
        setIsQrOpen,
        handleRefresh,
        handleExport,
        handleNavigateToOrder,
        timelineStatus,
    } = useSampleDetail();

    if (isSampleLoading) {
        return (
            <div className="p-4 bg-background min-h-screen">
                {/* Loading skeleton that matches the actual layout */}
                <div className="bg-content2 border-b border-divider rounded-none -mx-4 -mt-4 px-4 py-3 mb-4">
                    <div className="flex items-center justify-between">
                        <div className="flex items-center gap-2">
                            <div className="h-8 w-24 bg-default-100 rounded animate-pulse" />
                            <div className="h-8 w-20 bg-default-100 rounded animate-pulse" />
                        </div>
                    </div>
                </div>
                
                <div className="grid grid-cols-1 lg:grid-cols-5 gap-6">
                    {/* Left panel skeleton */}
                    <div className="lg:col-span-2 flex flex-col gap-4">
                        <NCCard className="p-0">
                            <div className="h-40 bg-default-100 animate-pulse" />
                            <NCCardBody className="p-4">
                                <div className="flex items-center justify-between">
                                    <div>
                                        <div className="h-3 w-16 bg-default-100 rounded mb-2 animate-pulse" />
                                        <div className="h-6 w-32 bg-default-100 rounded animate-pulse" />
                                    </div>
                                    <div className="h-6 w-20 bg-default-100 rounded-full animate-pulse" />
                                </div>
                            </NCCardBody>
                        </NCCard>
                        <NCCard className="p-4">
                            <div className="h-5 w-16 bg-default-100 rounded mb-2 animate-pulse" />
                            <div className="h-4 w-24 bg-default-100 rounded animate-pulse" />
                        </NCCard>
                    </div>
                    
                    <div className="lg:col-span-1" />
                    
                    {/* Right panel skeleton */}
                    <div className="lg:col-span-2 flex flex-col gap-4">
                        <NCCard className="p-4">
                            <div className="h-5 w-24 bg-default-100 rounded mb-3 animate-pulse" />
                            <div className="space-y-2">
                                <div className="h-4 w-full bg-default-100 rounded animate-pulse" />
                                <div className="h-4 w-3/4 bg-default-100 rounded animate-pulse" />
                            </div>
                        </NCCard>
                        <NCCard className="p-4">
                            <div className="h-5 w-20 bg-default-100 rounded mb-3 animate-pulse" />
                            <div className="space-y-3">
                                <div className="h-8 w-24 bg-default-100 rounded animate-pulse" />
                                <div className="h-32 w-full bg-default-100 rounded animate-pulse" />
                            </div>
                        </NCCard>
                    </div>
                </div>
            </div>
        );
    }
    
    if (isSampleError) {
        return (
            <div className="p-4 bg-background min-h-screen flex items-center justify-center">
                <NCCard className="max-w-md w-full">
                    <NCCardBody className="text-center py-8">
                        <div className="text-danger mb-4">
                            <svg className="w-12 h-12 mx-auto" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" />
                            </svg>
                        </div>
                        <h3 className="text-lg font-semibold mb-2">Failed to Load Sample</h3>
                        <p className="text-default-500 mb-4">
                            {sampleError instanceof Error ? sampleError.message : 'An error occurred while loading the sample details.'}
                        </p>
                        <NCButton color="primary" onPress={() => window.location.reload()}>
                            Try Again
                        </NCButton>
                    </NCCardBody>
                </NCCard>
            </div>
        );
    }
    
    if (!sampleData) {
        return (
            <div className="p-4 bg-background min-h-screen flex items-center justify-center">
                <NCCard className="max-w-md w-full">
                    <NCCardBody className="text-center py-8">
                        <div className="text-default-400 mb-4">
                            <svg className="w-12 h-12 mx-auto" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
                            </svg>
                        </div>
                        <h3 className="text-lg font-semibold mb-2">No Sample Found</h3>
                        <p className="text-default-500 mb-4">
                            The sample you're looking for doesn't exist or has been removed.
                        </p>
                        <NCButton color="primary" onPress={() => window.history.back()}>
                            Go Back
                        </NCButton>
                    </NCCardBody>
                </NCCard>
            </div>
        );
    }

    return (
        <div className="p-4 bg-background min-h-screen">
            {/* Page header strip (full-bleed to join top header) */}
            <div className="bg-content2 border-b border-divider rounded-none -mx-4 -mt-4 px-4 py-3 mb-4">
                <div className="flex items-center justify-between">
                    <div className="flex items-center gap-2">
                        <NCDropdown>
                            <NCDropdownTrigger>
                                <NCButton size="sm" variant="bordered" color="default">QR Code</NCButton>
                            </NCDropdownTrigger>
                            <NCDropdownMenu aria-label="QR code sizes">
                                <NCDropdownItem key="qr-1x1" onPress={() => setIsQrOpen(true)}>QR Code - 1&quot; x 1&quot;</NCDropdownItem>
                                <NCDropdownItem key="qr-small" onPress={() => setIsQrOpen(true)}>Small - 1&quot; x 2 5/8&quot;</NCDropdownItem>
                                <NCDropdownItem key="qr-medium" onPress={() => setIsQrOpen(true)}>Medium - 2&quot; x 4&quot;</NCDropdownItem>
                                <NCDropdownItem key="qr-large" onPress={() => setIsQrOpen(true)}>Large - 3 1/3&quot; x 4&quot;</NCDropdownItem>
                            </NCDropdownMenu>
                        </NCDropdown>
                        <NCDropdown>
                            <NCDropdownTrigger>
                                <NCButton size="sm" variant="bordered" color="default">Labels</NCButton>
                            </NCDropdownTrigger>
                            <NCDropdownMenu aria-label="Label sizes">
                                <NCDropdownItem key="lbl-small">Small - 1&quot; x 2 5/8&quot;</NCDropdownItem>
                                <NCDropdownItem key="lbl-medium">Medium - 2&quot; x 4&quot;</NCDropdownItem>
                                <NCDropdownItem key="lbl-large">Large - 3 1/3&quot; x 4&quot;</NCDropdownItem>
                            </NCDropdownMenu>
                        </NCDropdown>
                    </div>
                </div>
            </div>

            {/* Lab Report Dashboard - 2x3 Grid Layout */}
            <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
                {/* Row 1, Col 1: Sample Info */}
                <div>
                    <SampleInfoCard 
                        sampleData={sampleData}
                        onImageClick={() => setIsImageOpen(true)}
                    />
                </div>

                {/* Row 1, Col 2: Cannabinoids */}
                <div>
                    <CannabinoidsCard />
                </div>

                {/* Row 1, Col 3: Order Information */}
                <div>
                    <OrderInformationCard 
                        sampleData={sampleData}
                        onViewOrder={handleNavigateToOrder}
                    />
                </div>

                {/* Row 2, Col 1: Safety */}
                <div>
                    <SafetyCard />
                </div>

                {/* Row 2, Col 2: Terpenes */}
                <div>
                    <TerpenesCard />
                </div>

                {/* Row 2, Col 3: Test Information */}
                <div>
                    <TestInformationCard 
                        sampleData={sampleData}
                        onRefresh={handleRefresh}
                        onExport={handleExport}
                        timelineStatus={timelineStatus}
                    />
                </div>
            </div>




            {/* Image Viewer Modal */}
            <NCModal isOpen={isImageOpen} onOpenChange={setIsImageOpen} size="xl" title="Image Viewer">
                <div className="w-full">
                    {/*<img src={sampleImg} alt="Sample preview" className="w-full h-auto object-contain rounded" />*/}
                </div>
            </NCModal>
            <SampleQrCodeModal isOpen={isQrOpen} onOpenChange={setIsQrOpen} value={sampleData.sampleNumber} initialSize={192} />
        </div>
    );
};

export default SampleDetail;