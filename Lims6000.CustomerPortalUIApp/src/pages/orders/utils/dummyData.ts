import type { NCOrder } from '../../../types/orders.types';

const clients = ['Green Valley Dispensary', 'Wellness Center LLC', 'Nature\'s Medicine', 'Healing Herbs Co', 'Cannabis Care'];
const statuses = ['Processing', 'Completed', 'Pending', 'Cancelled'];
const deliveries = ['Pickup', 'Courier', 'Shipped'];

export const generateDummyOrders = (count: number = 250): NCOrder[] => {
  const orders: NCOrder[] = [];
  for (let i = 1; i <= count; i++) {
    const order: NCOrder = {
      id: i,
      orderNumber: `ORD-${String(i).padStart(6,'0')}`,
      clientName: clients[Math.floor(Math.random()*clients.length)],
      sampleNumber: `LAB-2024-${String(Math.floor(Math.random()*50000)).padStart(6,'0')}`,
      status: statuses[Math.floor(Math.random()*statuses.length)],
      paid: Math.random() > 0.4,
      delivery: deliveries[Math.floor(Math.random()*deliveries.length)],
      lastUpdated: new Date(Date.now() - Math.floor(Math.random()*20)*86400000).toISOString(),
      dateCreated: new Date(Date.now() - Math.floor(Math.random()*60)*86400000).toISOString(),
      dateVerified: Math.random()>0.5 ? new Date(Date.now() - Math.floor(Math.random()*30)*86400000).toISOString() : null,
      dateCompleted: Math.random()>0.5 ? new Date(Date.now() - Math.floor(Math.random()*10)*86400000).toISOString() : null,
    };
    orders.push(order);
  }
  return orders;
};

