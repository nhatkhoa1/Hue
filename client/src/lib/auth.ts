import type { AdminLoginResponse } from "./types";

const STORAGE_KEY = "hue-resolve-admin";

export interface AuthState {
  accessToken: string;
  expiresAtUtc: string;
  user: AdminLoginResponse["user"];
}

export function getStoredAuth(): AuthState | null {
  const raw = localStorage.getItem(STORAGE_KEY);
  if (!raw) {
    return null;
  }

  try {
    const parsed = JSON.parse(raw) as AuthState;
    if (new Date(parsed.expiresAtUtc).getTime() <= Date.now()) {
      localStorage.removeItem(STORAGE_KEY);
      return null;
    }

    return parsed;
  } catch {
    localStorage.removeItem(STORAGE_KEY);
    return null;
  }
}

export function setStoredAuth(value: AuthState) {
  localStorage.setItem(STORAGE_KEY, JSON.stringify(value));
}

export function clearStoredAuth() {
  localStorage.removeItem(STORAGE_KEY);
}
