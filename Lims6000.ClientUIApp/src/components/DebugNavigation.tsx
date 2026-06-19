import React, { useEffect, useState } from 'react';
import { useNavMenuItems } from '../hooks/useNavMenuItems';

const DebugNavigation: React.FC = () => {
  const { navMenuItems, loading, error } = useNavMenuItems();

  if (loading) return <div>Loading navigation items...</div>;
  if (error) return <div>Error: {error}</div>;

  return (
    <div style={{ padding: '20px' }}>
      <h2>Database Navigation Items</h2>
      <table border={1} style={{ borderCollapse: 'collapse', width: '100%' }}>
        <thead>
          <tr>
            <th style={{ padding: '8px', textAlign: 'left' }}>Name</th>
            <th style={{ padding: '8px', textAlign: 'left' }}>URL</th>
            <th style={{ padding: '8px', textAlign: 'left' }}>Navigation URL</th>
            <th style={{ padding: '8px', textAlign: 'left' }}>Parent ID</th>
          </tr>
        </thead>
        <tbody>
          {navMenuItems.map((item) => (
            <tr key={item.id}>
              <td style={{ padding: '8px' }}>{item.name}</td>
              <td style={{ padding: '8px' }}>{item.appUrl || 'N/A'}</td>
              <td style={{ padding: '8px' }}>{item.navigationUrl}</td>
              <td style={{ padding: '8px' }}>{item.parentItemId || 'Root'}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
};

export default DebugNavigation;