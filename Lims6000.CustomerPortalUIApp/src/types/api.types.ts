// Generic Service Response wrapper used by all API endpoints
export interface ServiceResponse<T> {
  success: boolean;
  message: string;
  data: T;
  validationErrors?: any[];
}

// Pagination response structure
export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

// Generic paginated service response
export type PaginatedServiceResponse<T> = ServiceResponse<PagedResult<T>>;