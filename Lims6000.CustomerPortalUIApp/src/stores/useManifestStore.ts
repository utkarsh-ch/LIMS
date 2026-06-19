import {create} from "zustand/react";

interface IManifestStore {
    manifestAddedOrUpdated: number;
    metrcManifestsImported: number;

    triggerManifestGridReload: () => void;
    triggerMetrcManifestGridReload: () => void;
}

export const useManifestStore = create<IManifestStore>((set) => ({
    manifestAddedOrUpdated: 0,
    metrcManifestsImported: 0,

    triggerManifestGridReload: () => {
        set((state) => ({ manifestAddedOrUpdated: state.manifestAddedOrUpdated + 1 }))
    },
    triggerMetrcManifestGridReload: () => {
        set(state => ({ metrcManifestsImported: state.metrcManifestsImported + 1 }))
    }
}))