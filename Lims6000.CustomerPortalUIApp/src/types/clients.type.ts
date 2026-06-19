export interface IClientStateLicense {
    active: boolean;
    clientId: number;
    clientLicenseTypeId: number;
    clientLicenseType: string;
    deleted: boolean;
    id: number;
    licenseNumber: string;
    numberOfManifests: number;
    name: string;
    ccLicenseId?: number;
}

export interface IClient {
    active: boolean;
    address1: string;
    address2: string | "";
    ccClientId: number | "";
    ccPrimaryAddressId: number | "";
    city: string;
    clientType: string | "";
    contactFirstName: string;
    contactLastName: string;
    contactName: string;
    dbaName: string;
    deleted: boolean;
    email: string | "";
    id: number;
    labId: number;
    logo: string | "";
    folderPath: string | "";
    fileName: string | "";
    name: string;
    phone: string | "";
    postalCode: string;
    state: string;
    stateId: number;
    limsClientApiID: string | "";
    limsClientApiKey: string | "";
    licenseVms: IClientStateLicense[];
}

export interface IClientsApiResponse {
    clients: IClient[];
    totalRecords: number;
}

export interface IClientsStats {
    totalRecords: number;
    activeRecords: number;
    inactiveRecords: number;
}

export interface ChipLoaderProps {
    type: "success" | "danger" | "primary";
    isPending: boolean;
}

export interface IClientFormData {
    active: boolean;
    address1: string;
    address2: string | null;
    ccClientId: number | null;
    ccPrimaryAddressId: number | null;
    city: string;
    clientType: string | null;
    contactFirstName: string;
    contactLastName: string;
    dbaName: string;
    deleted: boolean;
    email: string | null;
    id: number | null;
    labId: number;
    logo: string | null;
    folderPath: string | "";
    fileName: string | "";
    name: string;
    phone: string | null;
    postalCode: string;
    state: string;
    stateId: number;
    limsClientApiID: string | "";
    limsClientApiKey: string | "";
    licenseVms: IClientStateLicense[];
}

export interface IApiKeyResponse {
    apiId: string;
    apiKey: string;
}

export interface ICcClientResponse {
    email: string;
    id: number;
    last_modified: string;
    licenses: ICcLicense[];
    name: string;
    phone: string;
    primary_address: ICcAddress;
    training: boolean;
    url: string;
}

export interface ICcLicense {
    id: number;
    license_code: string;
    license_designation_name: string;
    license_number: string;
    license_type_name: string;
    nickname: string;
}

export interface ICcAddress {
    address_line_1: string;
    address_line_2: string;
    city: string;
    id: number;
    state_abbreviation: string;
    zipcode: string;
}

export interface IAddEditClientResponse {
    isSuccess: boolean;
    error: object;
    client: IClient;
}

export interface IFetchClientLicenceAndCategoriesResponse {
    clientLicenseTypes: IClientLicenseType[];
    clientLicenseCategories: IClientLicenseCategory[]
}

export interface IClientLicenseType {
    id: number;
    name: string;
}

export interface IClientLicenseCategory {
    id: number;
    name: string;
}