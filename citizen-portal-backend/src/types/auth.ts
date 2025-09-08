import { Request } from 'express';

export interface JwtPayload {
  userId: string;
  email: string;
  username: string;
  roles: string[];
  iat?: number;
  exp?: number;
}

export interface AuthenticatedRequest extends Request {
  user?: JwtPayload;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  email: string;
  username: string;
  password: string;
  firstName: string;
  lastName: string;
  title?: string;
  initials?: string;
  phoneNumber?: string;
  mobileNumber?: string;
  identificationType?: string;
  idPassportNumber?: string;
  municipalityName?: string;
}

export interface AuthResponse {
  success: boolean;
  message: string;
  data?: {
    user: {
      id: string;
      email: string;
      username: string;
      firstName: string;
      lastName: string;
      roles: string[];
    };
    token: string;
    expiresIn: string;
  };
}

export interface PasswordResetRequest {
  email: string;
}

export interface PasswordResetConfirmRequest {
  token: string;
  newPassword: string;
}

