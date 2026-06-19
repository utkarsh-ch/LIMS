import { useState } from 'react';

export const useOrdersView = () => {
  const [isClientFacing, setIsClientFacing] = useState(true);

  const toggleView = () => {
    setIsClientFacing(!isClientFacing);
  };

  return {
    isClientFacing,
    setIsClientFacing,
    toggleView
  };
};