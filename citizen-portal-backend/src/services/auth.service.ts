import bcrypt from 'bcryptjs';
import jwt from 'jsonwebtoken';
import { prisma } from '../index';
import { 
  LoginRequest, 
  RegisterRequest, 
  AuthResponse, 
  JwtPayload,
  PasswordResetRequest,
  PasswordResetConfirmRequest 
} from '../types/auth';

export class AuthService {
  private static readonly SALT_ROUNDS = 12;
  private static readonly JWT_SECRET = process.env.JWT_SECRET;
  private static readonly JWT_EXPIRES_IN = process.env.JWT_EXPIRES_IN || '7d';

  /**
   * Register a new user
   */
  static async register(data: RegisterRequest): Promise<AuthResponse> {
    try {
      // Check if user already exists
      const existingUser = await prisma.user.findFirst({
        where: {
          OR: [
            { email: data.email },
            { username: data.username }
          ]
        }
      });

      if (existingUser) {
        return {
          success: false,
          message: existingUser.email === data.email 
            ? 'Email already registered' 
            : 'Username already taken'
        };
      }

      // Hash password
      const hashedPassword = await bcrypt.hash(data.password, this.SALT_ROUNDS);

      // Create user
      const user = await prisma.user.create({
        data: {
          email: data.email,
          username: data.username,
          password: hashedPassword,
          firstName: data.firstName,
          lastName: data.lastName,
          title: data.title,
          initials: data.initials,
          phoneNumber: data.phoneNumber,
          mobileNumber: data.mobileNumber,
          identificationType: data.identificationType,
          idPassportNumber: data.idPassportNumber,
          municipalityName: data.municipalityName,
          roles: {
            create: {
              role: {
                connect: { name: 'User' } // Default role
              }
            }
          }
        },
        include: {
          roles: {
            include: {
              role: true
            }
          }
        }
      });

      // Generate JWT token
      const token = this.generateToken({
        userId: user.id,
        email: user.email,
        username: user.username,
        roles: user.roles.map(ur => ur.role.name)
      });

      return {
        success: true,
        message: 'User registered successfully',
        data: {
          user: {
            id: user.id,
            email: user.email,
            username: user.username,
            firstName: user.firstName,
            lastName: user.lastName,
            roles: user.roles.map(ur => ur.role.name)
          },
          token,
          expiresIn: this.JWT_EXPIRES_IN
        }
      };
    } catch (error) {
      console.error('Registration error:', error);
      return {
        success: false,
        message: 'Registration failed'
      };
    }
  }

  /**
   * Login user
   */
  static async login(data: LoginRequest): Promise<AuthResponse> {
    try {
      // Find user by email
      const user = await prisma.user.findUnique({
        where: { email: data.email },
        include: {
          roles: {
            include: {
              role: true
            }
          }
        }
      });

      if (!user) {
        return {
          success: false,
          message: 'Invalid credentials'
        };
      }

      // Check if user is active
      if (!user.isActive) {
        return {
          success: false,
          message: 'Account is deactivated'
        };
      }

      // Verify password
      const isPasswordValid = await bcrypt.compare(data.password, user.password);
      if (!isPasswordValid) {
        return {
          success: false,
          message: 'Invalid credentials'
        };
      }

      // Generate JWT token
      const token = this.generateToken({
        userId: user.id,
        email: user.email,
        username: user.username,
        roles: user.roles.map(ur => ur.role.name)
      });

      return {
        success: true,
        message: 'Login successful',
        data: {
          user: {
            id: user.id,
            email: user.email,
            username: user.username,
            firstName: user.firstName,
            lastName: user.lastName,
            roles: user.roles.map(ur => ur.role.name)
          },
          token,
          expiresIn: this.JWT_EXPIRES_IN
        }
      };
    } catch (error) {
      console.error('Login error:', error);
      return {
        success: false,
        message: 'Login failed'
      };
    }
  }

  /**
   * Generate JWT token
   */
  private static generateToken(payload: Omit<JwtPayload, 'iat' | 'exp'>): string {
    if (!this.JWT_SECRET) {
      throw new Error('JWT_SECRET not configured');
    }

    return jwt.sign(payload, this.JWT_SECRET, {
      expiresIn: this.JWT_EXPIRES_IN
    });
  }

  /**
   * Verify JWT token
   */
  static verifyToken(token: string): JwtPayload | null {
    try {
      if (!this.JWT_SECRET) {
        throw new Error('JWT_SECRET not configured');
      }

      return jwt.verify(token, this.JWT_SECRET) as JwtPayload;
    } catch (error) {
      return null;
    }
  }

  /**
   * Change user password
   */
  static async changePassword(
    userId: string, 
    currentPassword: string, 
    newPassword: string
  ): Promise<{ success: boolean; message: string }> {
    try {
      const user = await prisma.user.findUnique({
        where: { id: userId }
      });

      if (!user) {
        return {
          success: false,
          message: 'User not found'
        };
      }

      // Verify current password
      const isCurrentPasswordValid = await bcrypt.compare(currentPassword, user.password);
      if (!isCurrentPasswordValid) {
        return {
          success: false,
          message: 'Current password is incorrect'
        };
      }

      // Hash new password
      const hashedNewPassword = await bcrypt.hash(newPassword, this.SALT_ROUNDS);

      // Update password
      await prisma.user.update({
        where: { id: userId },
        data: { password: hashedNewPassword }
      });

      return {
        success: true,
        message: 'Password changed successfully'
      };
    } catch (error) {
      console.error('Change password error:', error);
      return {
        success: false,
        message: 'Password change failed'
      };
    }
  }

  /**
   * Get user profile
   */
  static async getUserProfile(userId: string) {
    try {
      const user = await prisma.user.findUnique({
        where: { id: userId },
        include: {
          roles: {
            include: {
              role: true
            }
          }
        },
        select: {
          id: true,
          email: true,
          username: true,
          firstName: true,
          lastName: true,
          title: true,
          initials: true,
          phoneNumber: true,
          mobileNumber: true,
          workNumber: true,
          addressLine1: true,
          addressLine2: true,
          addressLine3: true,
          deliverySuburb: true,
          deliveryTown: true,
          deliveryPostalCode: true,
          poAddressLine1: true,
          poAddressLine2: true,
          poAddressLine3: true,
          poDeliverySuburb: true,
          poDeliveryTown: true,
          poDeliveryPostalCode: true,
          identificationType: true,
          idPassportNumber: true,
          municipalityName: true,
          emailConfirmed: true,
          phoneConfirmed: true,
          createdAt: true,
          updatedAt: true,
          roles: {
            include: {
              role: true
            }
          }
        }
      });

      if (!user) {
        return {
          success: false,
          message: 'User not found'
        };
      }

      return {
        success: true,
        data: {
          ...user,
          roles: user.roles.map(ur => ur.role.name)
        }
      };
    } catch (error) {
      console.error('Get user profile error:', error);
      return {
        success: false,
        message: 'Failed to get user profile'
      };
    }
  }
}

