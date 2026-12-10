export interface ApiError {
  status: number;
  title: string;
  message: string;
  code?: string;
  fieldErrors: Record<string, string[]>;
}

export function isApiError(value: unknown): value is ApiError {
  return typeof value === 'object' && value !== null && 'status' in value && 'message' in value && 'fieldErrors' in value;
}
