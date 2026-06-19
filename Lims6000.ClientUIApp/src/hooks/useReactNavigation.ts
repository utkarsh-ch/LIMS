// src/hooks/useReactNavigation.ts - Hook for React Router Navigation
import { useNavigate } from 'react-router-dom';

// Helper to check if a URL is a React route
// React routes are served under /client/* path
const isReactRoute = (url: string): boolean => {
  const normalizedUrl = url.startsWith('/') ? url : `/${url}`;
  
  // All React routes start with /client/
  // Blazor routes do not have this prefix
  return normalizedUrl.startsWith('/client/');
};

export const useReactNavigation = () => {
  const navigate = useNavigate();

  const navigateToBlazorPage = (url: string, pageTitle?: string) => {
    // Ensure the URL starts with a slash
    const normalizedUrl = url.startsWith('/') ? url : `/${url}`;
    
    // Check if this is a React route
    if (isReactRoute(normalizedUrl)) {
      console.log('React SPA navigation to:', normalizedUrl);
      navigate(normalizedUrl, { state: { pageTitle } });
    } else {
      // This is a Blazor route - navigate with /client prefix to stay within React app
      const blazorPath = `/client${normalizedUrl}`;
      console.log('Blazor iframe navigation to:', blazorPath, 'with title:', pageTitle);
      navigate(blazorPath, { state: { pageTitle } });
    }
  };

  return { navigateToBlazorPage };
};