import {
  createContext,
  useEffect,
  useMemo,
  useState,
  type PropsWithChildren,
} from "react";
import { clearStoredAuth, getStoredAuth, setStoredAuth, type AuthState } from "../lib/auth";
import type { AdminLoginResponse } from "../lib/types";

interface AuthContextValue {
  auth: AuthState | null;
  login: (value: AdminLoginResponse) => void;
  logout: () => void;
}

export const AuthContext = createContext<AuthContextValue | null>(null);

export function AuthProvider({ children }: PropsWithChildren) {
  const [auth, setAuth] = useState<AuthState | null>(() => getStoredAuth());

  useEffect(() => {
    const existing = getStoredAuth();
    if (existing) {
      setAuth(existing);
    }
  }, []);

  const value = useMemo<AuthContextValue>(
    () => ({
      auth,
      login: (response) => {
        const nextValue = {
          accessToken: response.accessToken,
          expiresAtUtc: response.expiresAtUtc,
          user: response.user,
        };

        setStoredAuth(nextValue);
        setAuth(nextValue);
      },
      logout: () => {
        clearStoredAuth();
        setAuth(null);
      },
    }),
    [auth],
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}
