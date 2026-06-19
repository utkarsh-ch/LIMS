// src/components/BlazorWebComponent.tsx - Blazor via Web Components
import React, { useEffect, useRef } from 'react';

interface BlazorWebComponentProps {
  pagePath: string;
  parameters?: Record<string, string>;
}

const BlazorWebComponent: React.FC<BlazorWebComponentProps> = ({ 
  pagePath, 
  parameters = {} 
}) => {
  const containerRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    if (!containerRef.current) return;

    // Create a custom element for the Blazor content
    const blazorElement = document.createElement('blazor-content');
    blazorElement.setAttribute('data-page', pagePath);
    
    // Set parameters as attributes
    Object.entries(parameters).forEach(([key, value]) => {
      blazorElement.setAttribute(`data-${key}`, value);
    });

    containerRef.current.appendChild(blazorElement);

    // Cleanup
    return () => {
      if (containerRef.current?.contains(blazorElement)) {
        containerRef.current.removeChild(blazorElement);
      }
    };
  }, [pagePath, parameters]);

  return (
    <div 
      ref={containerRef}
      style={{ 
        height: '100%', 
        width: '100%',
        overflow: 'hidden'
      }}
    />
  );
};

export default BlazorWebComponent;