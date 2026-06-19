import React from 'react';
import type { AnalyticsData } from '../types/home.types';

interface AnalyticsChartProps {
  data: AnalyticsData;
  isLoading?: boolean;
}

export const AnalyticsChart: React.FC<AnalyticsChartProps> = ({ data, isLoading }) => {
  if (isLoading) {
    return (
      <div className="h-20 flex items-end justify-center gap-2">
        <div className="w-8 bg-default-200 rounded animate-pulse" style={{ height: '60%' }} />
        <div className="w-8 bg-default-200 rounded animate-pulse" style={{ height: '80%' }} />
        <div className="w-8 bg-default-200 rounded animate-pulse" style={{ height: '40%' }} />
      </div>
    );
  }

  const maxValue = Math.max(data.placed, data.processing, data.completed, 1);
  
  const bars = [
    { 
      label: 'Placed', 
      value: data.placed, 
      color: 'bg-blue-500',
      height: (data.placed / maxValue) * 100 
    },
    { 
      label: 'In Progress', 
      value: data.processing, 
      color: 'bg-amber-500',
      height: (data.processing / maxValue) * 100 
    },
    { 
      label: 'Completed', 
      value: data.completed, 
      color: 'bg-emerald-500',
      height: (data.completed / maxValue) * 100 
    }
  ];

  return (
    <div className="h-20 flex items-end justify-center gap-3">
      {bars.map((bar, index) => (
        <div key={index} className="flex flex-col items-center gap-1">
          <div 
            className={`w-6 ${bar.color} rounded-t transition-all duration-500 ease-out`}
            style={{ 
              height: `${Math.max(bar.height, 8)}%`,
              minHeight: '4px'
            }}
            title={`${bar.label}: ${bar.value}`}
          />
          <span className="text-xs text-default-500 font-medium truncate">
            {bar.label.split(' ')[0]}
          </span>
        </div>
      ))}
    </div>
  );
};