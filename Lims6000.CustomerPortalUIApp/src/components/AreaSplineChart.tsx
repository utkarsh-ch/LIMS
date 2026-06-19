import React from 'react';
import type { AnalyticsData } from '../types/home.types';

interface AreaSplineChartProps {
  data: AnalyticsData;
  isLoading?: boolean;
}

export const AreaSplineChart: React.FC<AreaSplineChartProps> = ({ isLoading }) => {
  // TODO: Implement data visualization using the data prop
  if (isLoading) {
    return (
      <div className="bg-default-100 rounded-lg h-36 animate-pulse"></div>
    );
  }

  return (
    <div className="bg-[#F4F9C9] rounded-lg h-36 flex items-end overflow-hidden">
      <svg viewBox="0 0 100 40" preserveAspectRatio="none" className="w-full h-full">
        <path
          d="M0,30 Q20,10 40,20 T80,10 T100,25 V40 H0 Z"
          fill="#EEF7B5"
        />
      </svg>
    </div>
  );
};