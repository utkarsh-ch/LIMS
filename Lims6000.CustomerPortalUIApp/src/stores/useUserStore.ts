import {create} from "zustand/index";
import agent from "../api/agent.ts";
import {IRole} from "../types/users.type.ts";

interface IUserStore {
    userAddedOrUpdated: number;
    roles: IRole[];
    isFetchingRoles: boolean;

    triggerUserGridReload: () => void;

    fetchRoles: () => Promise<void>;
}

export const useUserStore = create<IUserStore>((set) => ({
    userAddedOrUpdated: 0,
    roles: [],
    isFetchingRoles: false,

    triggerUserGridReload: () =>
        set((state) => ({ userAddedOrUpdated: state.userAddedOrUpdated + 1 })),

    fetchRoles: async () => {
        set({ isFetchingRoles: true });
        try {
            const data = await agent.get<IRole[]>(
                '/api/v1/fetch-all-roles'
            );
            set({ roles: data });
        } catch (error) {
            console.error('Failed to fetch roles:', error);
        } finally {
            set({ isFetchingRoles: false });
        }
    },
}));