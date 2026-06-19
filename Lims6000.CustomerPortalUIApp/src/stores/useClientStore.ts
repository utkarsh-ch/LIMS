import { create } from 'zustand';
import {
    IClientLicenseCategory,
    IClientLicenseType,
    IFetchClientLicenceAndCategoriesResponse
} from '../types/clients.type.ts';
import agent from "../api/agent.ts";
import {devtools} from "zustand/middleware";

interface ClientStore {
    clientAdded: number;
    clientLicenseTypes: IClientLicenseType[];
    clientLicenseCategories: IClientLicenseCategory[];
    isFetchingLicenseTypesAndCategories: boolean;

    incrementClientAdded: () => void;

    fetchLicenseTypes: () => Promise<void>;
}

export const useClientStore = create<ClientStore>()(
    devtools((set) => ({
        clientAdded: 0,
        clientLicenseTypes: [],
        clientLicenseCategories: [],
        isFetchingLicenseTypesAndCategories: false,

        incrementClientAdded: () =>
            set((state) => ({ clientAdded: state.clientAdded + 1 })),

        fetchLicenseTypes: async () => {
            set({ isFetchingLicenseTypesAndCategories: true });
            try {
                const data = await agent.get<IFetchClientLicenceAndCategoriesResponse>(
                    '/api/v1/get-clients-license-types-and-categories'
                );
                set({
                    clientLicenseTypes: data.clientLicenseTypes,
                    clientLicenseCategories: data.clientLicenseCategories,
                });
            } catch (error) {
                console.error('Failed to fetch license types:', error);
            } finally {
                set({ isFetchingLicenseTypesAndCategories: false });
            }
        },
    }), { name: 'ClientStore' })
);