import axios from "axios";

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
