import { createContext, useCallback, useContext, useEffect, useMemo, useState, type ReactNode } from "react";
import { useMutation } from "@tanstack/react-query";
import { authApi } from "@/features/auth/authApi";
import { authStorage } from "@/features/auth/authStorage";
import type { AuthResponseDto, LoginRequestDto, RegisterRequestDto, Role } from "@/types/api";

type AuthContextValue = {
  session: AuthResponseDto | null;
  role?: Role;
  isAuthenticated: boolean;
  login: (body: LoginRequestDto) => Promise<void>;
  register: (body: RegisterRequestDto) => Promise<void>;
  logout: () => Promise<void>;
};

const AuthContext = createContext<AuthContextValue | null>(null);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<AuthResponseDto | null>(() => authStorage.get());

  useEffect(() => {
    const sync = () => setSession(authStorage.get());
    window.addEventListener("auth:changed", sync);
    return () => window.removeEventListener("auth:changed", sync);
  }, []);

  const loginMutation = useMutation({ mutationFn: authApi.login });
  const registerMutation = useMutation({ mutationFn: authApi.register });

  const applySession = useCallback((next: AuthResponseDto) => {
    authStorage.set(next);
    setSession(next);
  }, []);

  const logout = useCallback(async () => {
    try {
      if (authStorage.get()) await authApi.logout();
    } finally {
      authStorage.clear();
      setSession(null);
    }
  }, []);

  const value = useMemo<AuthContextValue>(() => ({
    session,
    role: session?.role,
    isAuthenticated: Boolean(session?.accessToken),
    login: async (body) => applySession(await loginMutation.mutateAsync(body)),
    register: async (body) => applySession(await registerMutation.mutateAsync(body)),
    logout,
  }), [applySession, loginMutation, logout, registerMutation, session]);

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const value = useContext(AuthContext);
  if (!value) throw new Error("useAuth must be used inside AuthProvider");
  return value;
}

export function hasRole(role: Role | undefined, allowed?: Role[]) {
  return !allowed?.length || Boolean(role && allowed.includes(role));
}
