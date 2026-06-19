import { create } from 'zustand';

interface OrdersNavState {
    ids: number[];
    setList: (ids: number[]) => void;
}

export const useOrdersNavStore = create<OrdersNavState>()((set) => ({
    ids: [],
    setList: (ids: number[]) => set({ ids }),
}));