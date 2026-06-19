export interface NCOrder {
    id: number;
    orderNumber: string;
    clientName: string;
    sampleNumber: string;
    status: string; // e.g., Processing, Completed, Cancelled
    paid: boolean;
    delivery: string; // e.g., Pickup, Courier, Shipped
    lastUpdated?: string | null;
    dateCreated?: string | null;
    dateVerified?: string | null;
    dateCompleted?: string | null;
    // Lab face specific fields
    manifest?: string | null;
    dueDate?: string | null;
    orderDue?: string | null;
    rushDue?: string | null;
    samplesCount?: number;
    completedCount?: number;
}

export interface OrdersPagedResult {
    items: NCOrder[];
    totalCount: number;
}