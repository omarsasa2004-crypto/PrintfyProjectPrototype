import { apiPost, apiPut, http } from "@/api/http";
import type { AuthResponseDto, ChangePasswordDto, LoginRequestDto, RegisterRequestDto } from "@/types/api";

export const authApi = {
  login: (body: LoginRequestDto) => apiPost<AuthResponseDto, LoginRequestDto>("/api/v1/auth/login", body),
  register: (body: RegisterRequestDto) => apiPost<AuthResponseDto, RegisterRequestDto>("/api/v1/auth/register", body),
  logout: async () => { await http.post("/api/v1/auth/logout"); },
  changePassword: async (body: ChangePasswordDto) => { await apiPut<void, ChangePasswordDto>("/api/v1/auth/change-password", body); },
};
