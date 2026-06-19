import type { NCSample } from '../../../types/samples.types';

// Generate dummy data for testing all columns
export const generateDummySamples = (count: number = 100): NCSample[] => {
  const statuses = ['Pass', 'Fail', 'Complete', 'In Progress'];
  const strains = ['Blue Dream', 'OG Kush', 'Sour Diesel', 'Purple Haze', 'Green Crack', 'Girl Scout Cookies'];
  const productNames = ['Premium Flower', 'Top Shelf Indica', 'Sativa Gold', 'Hybrid Special', 'CBD Rich Flower', 'THC Concentrate'];
  const clients = ['Green Valley Dispensary', 'Wellness Center LLC', 'Nature\'s Medicine', 'Healing Herbs Co', 'Cannabis Care'];
  const categories = ['Flower', 'Concentrate', 'Edible', 'Topical', 'Tincture'];
  const types = ['Indoor', 'Outdoor', 'Greenhouse', 'Hydroponic'];
  const tests = ['Potency', 'Pesticides', 'Heavy Metals', 'Microbials', 'Mycotoxins', 'Terpenes', 'Moisture', 'Foreign Matter'];
  
  const samples: NCSample[] = [];
  
  for (let i = 1; i <= count; i++) {
    const randomTests = tests
      .sort(() => 0.5 - Math.random())
      .slice(0, Math.floor(Math.random() * 6) + 2); // 2-7 tests
    
    const sample: NCSample = {
      id: i,
      sampleNumber: `LAB-2024-${String(i).padStart(6, '0')}`,
      coa: Math.random() > 0.5 ? 'Available' : 'Pending',
      name: productNames[Math.floor(Math.random() * productNames.length)],
      strain: strains[Math.floor(Math.random() * strains.length)],
      clientName: clients[Math.floor(Math.random() * clients.length)],
      order: `ORD-${String(Math.floor(Math.random() * 9999)).padStart(4, '0')}`,
      orderStatus: Math.random() > 0.3 ? 'Completed' : 'Processing',
      status: statuses[Math.floor(Math.random() * statuses.length)],
      tests: randomTests,
      lastUpdated: new Date(Date.now() - Math.floor(Math.random() * 30) * 24 * 60 * 60 * 1000).toISOString(),
      compliance: Math.random() > 0.2 ? 'Compliant' : 'Non-Compliant',
      metrcSample: `1A4060300002199000${String(Math.floor(Math.random() * 99999)).padStart(5, '0')}`,
      metrcStatus: Math.random() > 0.4 ? 'Submitted' : 'Pending',
      secondaryClientName: Math.random() > 0.7 ? clients[Math.floor(Math.random() * clients.length)] : undefined,
      manifestId: `MAN-2024-${String(Math.floor(Math.random() * 999)).padStart(3, '0')}`,
      category: categories[Math.floor(Math.random() * categories.length)],
      type: types[Math.floor(Math.random() * types.length)],
      production: Math.random() > 0.6 ? `BATCH-${String(Math.floor(Math.random() * 999)).padStart(3, '0')}` : undefined,
      externalBatchId: Math.random() > 0.5 ? `EXT-${String(Math.floor(Math.random() * 9999)).padStart(4, '0')}` : undefined,
      batchSize: Math.random() > 0.5 ? `${Math.floor(Math.random() * 1000) + 100}g` : undefined,
      lotId: Math.random() > 0.6 ? `LOT-${String(Math.floor(Math.random() * 9999)).padStart(4, '0')}` : undefined,
      lotSize: Math.random() > 0.6 ? `${Math.floor(Math.random() * 500) + 50}g` : undefined,
      productionRunId: Math.random() > 0.7 ? `PRD-${String(Math.floor(Math.random() * 999)).padStart(3, '0')}` : undefined,
      productionRunSize: Math.random() > 0.7 ? `${Math.floor(Math.random() * 2000) + 500}g` : undefined,
      weightOnHand: Math.random() > 0.5 ? `${Math.floor(Math.random() * 100) + 10}g` : undefined,
      dateCreated: new Date(Date.now() - Math.floor(Math.random() * 60) * 24 * 60 * 60 * 1000).toISOString(),
      dateReceived: new Date(Date.now() - Math.floor(Math.random() * 45) * 24 * 60 * 60 * 1000).toISOString(),
      dateCompleted: Math.random() > 0.5 
        ? new Date(Date.now() - Math.floor(Math.random() * 10) * 24 * 60 * 60 * 1000).toISOString() 
        : null,
      thcTotal: Math.random() > 0.3 ? `${(Math.random() * 30 + 5).toFixed(2)}%` : undefined,
      cbdTotal: Math.random() > 0.3 ? `${(Math.random() * 15).toFixed(2)}%` : undefined,
      licenseNumber: `LIC-${String(Math.floor(Math.random() * 999999)).padStart(6, '0')}`,
      labId: `LAB-${String(i).padStart(8, '0')}`,
    };
    
    samples.push(sample);
  }
  
  return samples;
};
