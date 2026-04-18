import axios from "axios";

interface ApiErrorResponse {
  message?: string;
  errors?: Record<string, string[]>;
}

export const toApiError = (error: unknown) => {
  if (axios.isAxiosError(error)) {
    const data = error.response?.data as ApiErrorResponse | undefined;
    const fieldMessages = data?.errors
      ? Object.values(data.errors)
          .flat()
          .filter(Boolean)
      : [];

    const message = fieldMessages[0] ?? data?.message ?? error.message ?? "Request failed.";
    return new Error(message);
  }

  if (error instanceof Error) {
    return error;
  }

  return new Error("Request failed.");
};

export const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL ?? "http://localhost:5001/api",
  headers: {
    "Content-Type": "application/json",
  },
});

export const USER_ID_HEADER = "X-User-Id";
export const DEFAULT_USER_ID = "00000000-0000-0000-0000-000000000001";

api.interceptors.request.use((config) => {
  if (config.headers) {
    config.headers[USER_ID_HEADER] = DEFAULT_USER_ID;
  }
  return config;
});

api.interceptors.response.use(
  (response) => response,
  (error) => Promise.reject(toApiError(error))
);
