import axios from "axios";

/*const baseUrl = ""*/
const API_ID = "ascavone@nctl.com";
const API_KEY = "fYj0KN18PVA$G!4N";

export const getAuthToken = () => {
    return btoa(`${API_ID}:${API_KEY}`);
};

const getJwtToken = () => {
    return localStorage.getItem('client_auth_token');
};

const getClientUser = () => {
    const userJson = localStorage.getItem('client_user');
    return userJson ? JSON.parse(userJson) : null;
};

export const getAuthHeaders = (url?: string) => {
    // Use JWT for client-portal endpoints
    if (url && url.includes('/client-portal/')) {
        const jwtToken = getJwtToken();
        const user = getClientUser();
        if (jwtToken) {
            return {
                Authorization: `Bearer ${jwtToken}`,
                "Content-Type": "application/json",
                Accept: "application/json",
                // Add ClientId header if available
                ...(user?.clientId && { 'X-Client-Id': user.clientId.toString() })
            };
        }
    }
    
    // Default to Basic auth for other endpoints
    return {
        Authorization: `Basic ${getAuthToken()}`,
        "Content-Type": "application/json",
        Accept: "application/json",
    };
};

const agent = {
    get: async <T>(url: string, params?: object): Promise<T> => {
        const response = await axios.get<T>(url, {
            headers: getAuthHeaders(url),
            params
        });
        return response.data;
    },
    post: async <T>(url: string, payLoad?: object): Promise<T> => {
        const response = await axios.post<T>(url, payLoad, {
            headers: getAuthHeaders(url)
        });
        return response.data;
    }
}
export default agent;