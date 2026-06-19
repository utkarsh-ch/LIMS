export interface IUsersStats {
    totalRecords: number;
    activeRecords: number;
    inactiveRecords: number;
}
export interface IUsersPaginatedResponse {
    totalRecords: number;
    users: IUser[]
}
export interface IUser {
    id: number;
    email: string;
    firstName: string;
    lastName: string;
    active: boolean;
    userName: string;
    initials: string;
    metrcUserKey: string;
}
export interface IRole {
    id: number;
    name: string;
}

export interface IUserInfoUpdate {
    updatedRoles: IRole[];
    metrcKey: string;
}
export interface IUserUpdateResponse {
    isSuccess: boolean;
    userErrors: string[],
    exception: object
}
export interface IUpdatedPasswordFormData {
    newPassword: string;
    confirmPassword: string;
}
export interface IUpdateUserRequest {
    active: boolean;
    email: string;
    firstName: string;
    id: number;
    initials: string;
    labId: number;
    lastName: string;
    metrcUserKey: string;
    roleName: string;
    userName: string;
}

export interface ICreateUserRequest {
    firstName: string;
    lastName: string;
    email: string;
    initials: string;
    userName: string;
    roles: string[];
    metrcUserKey: string;
}