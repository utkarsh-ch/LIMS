import React from 'react';
import { Outlet } from 'react-router-dom';
import { TopNav } from '../topnav';
import { Sidebar } from '../sidebar';
import { useAppLayout } from './useAppLayout';

const AppLayout: React.FC = () => {
    const {
        isSidebarOpen,
        toggleSidebar,
        closeSidebar,
        userData
    } = useAppLayout();

    return (
        <div className="min-h-screen bg-background">
            {/* Sidebar */}
            <Sidebar
                isOpen={isSidebarOpen}
                onClose={closeSidebar}
                {...userData}
            />

            {/* Main Content Area */}
            <div className="flex flex-col h-screen">
                {/* TopNav - Fixed at top */}
                <header className="flex-shrink-0 sticky top-0 z-30">
                    <TopNav
                        onMenuClick={toggleSidebar}
                        {...userData}
                    />
                </header>

                {/* Page Content - Fills remaining space below TopNav */}
                <main className="flex-1 flex flex-col min-h-0 bg-default-100 dark:bg-black">
                    <Outlet />
                </main>
            </div>
        </div>
    );
};

export default AppLayout;
