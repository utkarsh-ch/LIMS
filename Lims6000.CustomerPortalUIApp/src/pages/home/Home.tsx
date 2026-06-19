import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { NCCard, NCCardBody, NCButton, NCSwitch } from '../../components/base';
import { Avatar } from '@heroui/react';
import { User, Headphones, Settings, UserCheck, Clock4, Check, ChartNoAxesColumnIncreasing, Tally1, FileText, Users, FolderOpen } from 'lucide-react';
import { useHome } from './useHome';
import LatestOrdersTable from '../../components/LatestOrdersTable';
import { AreaSplineChart } from '../../components/AreaSplineChart';

const Home: React.FC = () => {
  const { userName, statusSections, isLoading, error } = useHome();
  const [isClientFace, setIsClientFace] = useState(true);
  const navigate = useNavigate();

  // Lab Face View Component
  const LabFaceView = () => (
    <div className="w-full max-w-6xl mx-auto space-y-6 py-6 px-6">
      {/* Welcome Section */}
      <div className="mb-6">
        <h1 className="text-2xl font-semibold text-foreground">Welcome, {userName}</h1>
        <p className="text-default-500">What do you want to do next?</p>
      </div>

      {/* Top Grid Cards */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-2 gap-5 mb-8">
        {/* Samples */}
        <NCCard 
          className="p-6 hover:shadow-md transition-shadow cursor-pointer hover:bg-default-50"
          isPressable
          onPress={() => navigate('/samples')}
        >
          <div className="flex items-center gap-3 mb-3">
            <div className="p-3 bg-green-50 rounded-lg">
              <FileText className="w-5 h-5 text-green-500" />
            </div>
          </div>
          <h2 className="text-lg font-semibold text-foreground text-left">Samples</h2>
          <p className="text-default-500 text-left">View all your test results in one place</p>
        </NCCard>

        {/* Clients */}
        <NCCard 
          className="p-6 hover:shadow-md transition-shadow cursor-pointer hover:bg-default-50"
          isPressable
          onPress={() => navigate('/clients')}
        >
          <div className="flex items-center gap-3 mb-3">
            <div className="p-3 bg-purple-50 rounded-lg">
              <Users className="w-5 h-5 text-purple-500" />
            </div>
          </div>
          <h2 className="text-lg font-semibold text-foreground text-left">Clients</h2>
          <p className="text-default-500 text-left">View all your clients in one place</p>
        </NCCard>

        {/* Orders */}
        <NCCard 
          className="p-6 hover:shadow-md transition-shadow cursor-pointer hover:bg-default-50"
          isPressable
          onPress={() => navigate('/orders')}
        >
          <div className="flex items-center gap-3 mb-3">
            <div className="p-3 bg-blue-50 rounded-lg">
              <FolderOpen className="w-5 h-5 text-blue-500" />
            </div>
          </div>
          <h2 className="text-lg font-semibold text-foreground text-left">Orders</h2>
          <p className="text-default-500 text-left">View all your orders in one place</p>
        </NCCard>

        {/* Settings */}
        <NCCard 
          className="p-6 hover:shadow-md transition-shadow cursor-pointer hover:bg-default-50"
          isPressable
          onPress={() => navigate('/settings')}
        >
          <div className="flex items-center gap-3 mb-3">
            <div className="p-3 bg-pink-50 rounded-lg">
              <Settings className="w-5 h-5 text-pink-500" />
            </div>
          </div>
          <h2 className="text-lg font-semibold text-foreground text-left">Settings</h2>
          <p className="text-default-500 text-left">Manage your account</p>
        </NCCard>
      </div>

      {/* Bottom Summary Stats */}
      <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
        {/* Placed */}
        <NCCard className="p-5">
          <span className="text-xs text-green-600 bg-green-50 px-2 py-1 rounded-full font-medium">
            Placed
          </span>
          <div className="mt-3 flex items-center gap-8">
            <div>
              <div className="text-2xl font-semibold text-foreground">
                {statusSections[0]?.stats[0]?.value || '13'}
              </div>
              <p className="text-default-500 text-sm">Orders</p>
            </div>
            <div>
              <div className="text-2xl font-semibold text-foreground">
                {statusSections[0]?.stats[1]?.value || '92'}
              </div>
              <p className="text-default-500 text-sm">Samples</p>
            </div>
          </div>
        </NCCard>

        {/* In Progress */}
        <NCCard className="p-5">
          <span className="text-xs text-orange-600 bg-orange-50 px-2 py-1 rounded-full font-medium">
            In Progress
          </span>
          <div className="mt-3 flex items-center gap-8">
            <div>
              <div className="text-2xl font-semibold text-foreground">
                {statusSections[1]?.stats[0]?.value || '114'}
              </div>
              <p className="text-default-500 text-sm">Orders</p>
            </div>
            <div>
              <div className="text-2xl font-semibold text-foreground">
                {statusSections[1]?.stats[1]?.value || '861'}
              </div>
              <p className="text-default-500 text-sm">Samples</p>
            </div>
          </div>
        </NCCard>

        {/* Completed */}
        <NCCard className="p-5">
          <span className="text-xs text-indigo-600 bg-indigo-50 px-2 py-1 rounded-full font-medium">
            Completed
          </span>
          <div className="mt-3 flex items-center gap-8">
            <div>
              <div className="text-2xl font-semibold text-foreground">
                {statusSections[2]?.stats[0]?.value || '13,623'}
              </div>
              <p className="text-default-500 text-sm">Orders</p>
            </div>
            <div>
              <div className="text-2xl font-semibold text-foreground">
                {statusSections[2]?.stats[1]?.value || '89,291'}
              </div>
              <p className="text-default-500 text-sm">Samples</p>
            </div>
          </div>
        </NCCard>
      </div>
    </div>
  );

  // If Lab Face is selected, show the lab view without header
  if (!isClientFace) {
    return (
      <div className="w-full max-w-7xl mx-auto space-y-6 py-6 px-6">
        {/* Toggle Button Only - Positioned at top right */}
        <div className="flex justify-end mb-4">
          <div className="flex items-center gap-3 px-4 py-2 bg-default-50 rounded-lg border border-default-200">
            <span className={`text-sm font-medium ${isClientFace ? 'text-foreground' : 'text-default-500'}`}>
              Client Face
            </span>
            <NCSwitch
              isSelected={!isClientFace}
              onValueChange={(checked) => setIsClientFace(!checked)}
              color="primary"
              size="sm"
            />
            <span className={`text-sm font-medium ${!isClientFace ? 'text-foreground' : 'text-default-500'}`}>
              Lab Face
            </span>
          </div>
        </div>
        
        <LabFaceView />
      </div>
    );
  }

  return (
    <div className="w-full max-w-7xl mx-auto space-y-6 py-6 px-6">
      {/* Toggle Button Only - Positioned at top right */}
      <div className="flex justify-end mb-4">
        <div className="flex items-center gap-3 px-4 py-2 bg-default-50 rounded-lg border border-default-200">
          <span className={`text-sm font-medium ${isClientFace ? 'text-foreground' : 'text-default-500'}`}>
            Client Face
          </span>
          <NCSwitch
            isSelected={!isClientFace}
            onValueChange={(checked) => setIsClientFace(!checked)}
            color="primary"
            size="sm"
          />
          <span className={`text-sm font-medium ${!isClientFace ? 'text-foreground' : 'text-default-500'}`}>
            Lab Face
          </span>
        </div>
      </div>

      {/* Welcome Section */}
      <NCCard className="p-6">
        <div className="flex items-center justify-between">
          {/* Left section */}
          <div className="flex items-center gap-4">
            <Avatar
              name={userName}
              size="lg"
              className="w-12 h-12"
              showFallback
              fallback={
                <User className="w-6 h-6 text-default-500" />
              }
            />
            <div>
              <h2 className="text-lg font-semibold text-foreground">
                Welcome back, {userName}
              </h2>
              <p className="text-sm text-default-400">
                {new Date().toLocaleDateString('en-US', { 
                  weekday: 'long', 
                  day: '2-digit',
                  month: 'long', 
                  year: 'numeric' 
                })}
              </p>
            </div>
          </div>
          {/* Right section */}
          <div className="flex items-center gap-4">
            <NCButton
              variant="bordered"
              size="sm"
              startContent={<Headphones className="w-4 h-4" />}
              className="text-default-600 border-default-200 hover:bg-default-50"
            >
              Support
            </NCButton>
            <NCButton
              variant="bordered"
              size="sm"
              startContent={<Settings className="w-4 h-4" />}
              className="text-default-600 border-default-200 hover:bg-default-50"
            >
              Settings
            </NCButton>
          </div>
        </div>
      </NCCard>

      {/* Status Cards */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-6">
        {statusSections.map((section) => (
          <NCCard key={section.status} variant={isLoading ? "elevated" : "default"}>
            <NCCardBody className="p-8">
              <div className="space-y-4">
                {/* Title */}
                <div className="flex items-center gap-2">
                  {section.status === 'placed' && (
                    <UserCheck className="w-5 h-5 text-blue-400" />
                  )}
                  {section.status === 'in-progress' && (
                    <Clock4 className="w-5 h-5 text-yellow-600" />
                  )}
                  {section.status === 'completed' && (
                    <Check className="w-5 h-5 text-blue-800" />
                  )}
                  {section.status === 'analytics' && (
                    <ChartNoAxesColumnIncreasing className="w-5 h-5 text-black dark:text-white" />
                  )}
                  <h3 className="text-sm font-semibold text-foreground">
                    {section.title}
                  </h3>
                </div>
                
                {/* Analytics Chart or Stats Row */}
                {section.status === 'analytics' && section.analyticsData ? (
                  <AreaSplineChart 
                    data={section.analyticsData} 
                    isLoading={isLoading} 
                  />
                ) : (
                  <div className="flex items-center justify-center gap-3 mt-8">
                    <div className="flex flex-col items-center">
                      <span className={`text-3xl font-bold ${isLoading ? 'text-default-400' : 'text-foreground'}`}>
                        {section.stats[0]?.value}
                      </span>
                      <span className="text-sm text-default-500">
                        {section.stats[0]?.label}
                      </span>
                    </div>
                    <Tally1 className="w-6 h-14 text-default-400" />
                    <div className="flex flex-col items-center">
                      <span className={`text-3xl font-bold ${isLoading ? 'text-default-400' : 'text-foreground'}`}>
                        {section.stats[1]?.value}
                      </span>
                      <span className="text-sm text-default-500">
                        {section.stats[1]?.label}
                      </span>
                    </div>
                  </div>
                )}
              </div>
            </NCCardBody>
          </NCCard>
        ))}
      </div>

      {/* Latest Orders Section */}
      <LatestOrdersTable limit={5} />

      {/* Status Cards */}
      <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
        {error && (
          <div className="col-span-full">
            <NCCard variant="elevated">
              <NCCardBody className="p-4 text-center">
                <p className="text-danger mb-2">Failed to load statistics</p>
                <p className="text-default-500 text-sm">
                  {error instanceof Error ? error.message : 'An error occurred'}
                </p>
              </NCCardBody>
            </NCCard>
          </div>
        )}
        
        
      </div>
    </div>
  );
};

export default Home;