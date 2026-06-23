import type { AuthResponseDto } from "@/types/api";

const key = "elrehab.session";

export const authStorage = {
  get(): AuthResponseDto | null {
    const raw = localStorage.getItem(key);
    if (!raw) return null;
    try {
      return JSON.parse(raw) as AuthResponseDto;
    } catch {
      localStorage.removeItem(key);
      return null;
    }
  },
  set(session: AuthResponseDto) {
    localStorage.setItem(key, JSON.stringify(session));
  },
  clear() {
    localStorage.removeItem(key);
  },
};
