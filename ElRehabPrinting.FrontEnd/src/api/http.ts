import axios, { AxiosError, type AxiosRequestConfig } from "axios";
import type { ApiResponse, AuthResponseDto, ProblemDetails } from "@/types/api";
import { authStorage } from "@/features/auth/authStorage";

export class ApiError extends Error {
  status: number;
  type: string;
  traceId?: string;

  constructor(message: string, status = 0, type = "CLIENT_ERROR", traceId?: string) {
    super(message);
    this.name = "ApiError";
    this.status = status;
    this.type = type;
    this.traceId = traceId;
  }
}

export const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? "https://localhost:44327";

export const http = axios.create({ baseURL: API_BASE_URL, headers: { Accept: "application/json" } });

http.interceptors.request.use((config) => {
  const token = authStorage.get()?.accessToken;
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});

let refreshPromise: Promise<AuthResponseDto> | null = null;

http.interceptors.response.use(
  (response) => response,
  async (error: AxiosError) => {
    const original = error.config as (AxiosRequestConfig & { _retry?: boolean }) | undefined;
    if (error.response?.status === 401 && original && !original._retry) {
      const session = authStorage.get();
      if (session?.refreshToken) {
        original._retry = true;
        refreshPromise ??= axios
          .post<ApiResponse<AuthResponseDto>>(`${API_BASE_URL}/api/v1/auth/refresh`, { refreshToken: session.refreshToken })
          .then((res) => {
            if (!res.data.data) throw new ApiError("Refresh failed", 401, "AUTH_REFRESH_FAILED");
            authStorage.set(res.data.data);
            window.dispatchEvent(new Event("auth:changed"));
            return res.data.data;
          })
          .finally(() => {
            refreshPromise = null;
          });
        const refreshed = await refreshPromise;
        original.headers = { ...original.headers, Authorization: `Bearer ${refreshed.accessToken}` };
        return http(original);
      }
    }
    throw toApiError(error);
  },
);

function toApiError(error: AxiosError): ApiError {
  const data = error.response?.data as Partial<ProblemDetails> | Partial<ApiResponse<unknown>> | undefined;
  if (data && "title" in data) return new ApiError(data.title ?? "Request failed", data.status ?? error.response?.status ?? 0, data.type ?? "API_ERROR", data.traceId);
  if (data && "message" in data) return new ApiError(data.message ?? "Request failed", error.response?.status ?? 0);
  return new ApiError(error.message || "Network error", error.response?.status ?? 0);
}

export async function apiGet<T>(url: string, config?: AxiosRequestConfig): Promise<T> {
  const res = await http.get<ApiResponse<T>>(url, config);
  return unwrap(res.data);
}

export async function apiPost<T, B = unknown>(url: string, body?: B, config?: AxiosRequestConfig): Promise<T> {
  const res = await http.post<ApiResponse<T>>(url, body, config);
  return unwrap(res.data);
}

export async function apiPut<T, B = unknown>(url: string, body?: B, config?: AxiosRequestConfig): Promise<T> {
  const res = await http.put<ApiResponse<T>>(url, body, config);
  if (res.status === 204 || !res.data) return undefined as T;
  return unwrap(res.data);
}

export async function apiPatch<B = unknown>(url: string, body?: B): Promise<void> {
  await http.patch(url, body);
}

export async function apiDelete(url: string): Promise<void> {
  await http.delete(url);
}

export function unwrap<T>(response: ApiResponse<T>): T {
  if (!response.succeeded) throw new ApiError(response.message || "Request failed");
  return response.data as T;
}
