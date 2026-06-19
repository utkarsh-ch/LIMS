export interface IManifestsStats {
    totalRecords: number;
}
export interface IMetrcManifestsStats {
    totalRecords: number;
    inTansitRecords: number;
    receivedRecords: number;
}
export interface IManifestsPaginatedResponse {
    totalRecords: number;
    manifests: IManifest[]
}
export interface IManifest {
    id: number;
    metrcManifestId: number;
    clientName: string;
    clientLicense: string;
    clientCategory: string;
    clientType: string;
    neededBy: string;
    receivedOn: string;
    samples: IManifestSample[]
}
export interface IManifestSample {
    id: number;
    confidentCannabisId: string;
    labSampleNr: number
    metrcPackageNr: string;
    sourcePackageNr: string;
    strain: string;
    itemBrand: string;
    location: string;
    neededBy: string;
}
export interface IMetrcManifestsPaginatedResponse {
    totalRecords: number;
    metrcManifests: IMetrcManifest[]
}
export interface IMetrcManifest {
    id: number;
    manifestNumber: string;
    shipmentLicenseType: string;
    shipperFacilityLicenseNumber: string;
    shipperFacilityName: string;
    transporterFacilityLicenseNumber: string;
    transporterFacilityName: string;
    packageCount: number;
    createdDateTime: string;
    recipientFacilityLicenseNumber: string;
    recipientFacilityName: string;
    status: string;
}
export interface IMetrcManifestsImportResponse {
    isSuccess: boolean;
    messages: string[];
    isRecordsFetched: boolean;
}