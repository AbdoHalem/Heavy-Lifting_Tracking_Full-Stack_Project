// ===== Authentication DTOs =====
// These interfaces mirror the C# backend DTOs for type-safe API communication.

/**
 * DTO for user login requests.
 * Maps to the backend's LoginDto.
 */
export interface LoginDto {
  email: string;
  password: string;
}

/**
 * DTO for user registration requests.
 * Maps to the backend's RegisterDto.
 */
export interface RegisterDto {
  fullName: string;
  email: string;
  password: string;
  bodyWeight: number;
  isMale: boolean;
  subscriptionPlan: number;
}

/**
 * DTO returned from the backend after successful authentication.
 * Contains the JWT token, its expiration, and basic user details.
 */
export interface AuthResponseDto {
  token: string;
  expiration: string;
  userId: string;
  fullName: string;
  email: string;
  roles: string[];
}

/**
 * Decoded JWT token payload structure.
 * Used for extracting claims from the token client-side.
 */
export interface TokenPayload {
  sub: string;
  email: string;
  fullName: string;
  roles: string[];
  exp: number;
  iat: number;
}
