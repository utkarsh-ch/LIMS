// src/components/BlazorComponent.tsx - Render Blazor Components Inside React
import React, { useEffect, useRef } from 'react';

interface BlazorComponentProps {
  componentName: string;
  parameters?: Record<string, any>;
  height?: string;
}

declare global {
  interface Window {
    Blazor: {
      start(): Promise<void>;
      renderComponent(componentName: string, element: HTMLElement, parameters?: any): Promise<void>;
    };
  }
}

const BlazorComponent: React.FC<BlazorComponentProps> = ({ 
  componentName, 
  parameters = {}, 
  height = '100%' 
}) => {
  const blazorRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    const renderBlazorComponent = async () => {
      if (!blazorRef.current) return;

      try {
        // Wait for Blazor to be available
        if (window.Blazor) {
          await window.Blazor.renderComponent(componentName, blazorRef.current, parameters);
          console.log(`Blazor component ${componentName} rendered successfully`);
        } else {
          console.error('Blazor runtime not available');
        }
      } catch (error) {
        console.error('Error rendering Blazor component:', error);
      }
    };

    renderBlazorComponent();
  }, [componentName, parameters]);

  return (
    <div 
      ref={blazorRef}
      style={{ 
        height, 
        width: '100%',
        overflow: 'auto'
      }}
      data-blazor-component={componentName}
    />
  );
};

export default BlazorComponent;