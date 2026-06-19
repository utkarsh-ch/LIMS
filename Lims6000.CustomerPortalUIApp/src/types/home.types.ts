import type { ReactNode } from 'react';

export interface HomeQuickAction {
  id: string;
  title: string;
  description: string;
  icon: ReactNode;
  path: string;
  colorClass: string;
}

export interface HomeStat {
  value: number | string;
  label: string;
}

export interface AnalyticsData {
  placed: number;
  processing: number;
  completed: number;
}

export interface HomeStatusSection {
  title: string;
  status: 'placed' | 'in-progress' | 'completed' | 'analytics';
  stats: HomeStat[];
  analyticsData?: AnalyticsData;
}