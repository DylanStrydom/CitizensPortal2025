import { prisma } from '../index';

export interface CreateAccountRequest {
  accountNumber: string;
  accountType: string;
  accountHolderId: string;
}

export interface AccountResponse {
  success: boolean;
  message: string;
  data?: any;
}

export class AccountService {
  /**
   * Get all accounts for a user
   */
  static async getUserAccounts(userId: string): Promise<AccountResponse> {
    try {
      const accounts = await prisma.account.findMany({
        where: { accountHolderId: userId },
        include: {
          statements: {
            orderBy: { statementDate: 'desc' },
            take: 5
          },
          meterReadings: {
            orderBy: { readingDate: 'desc' },
            take: 10
          }
        },
        orderBy: { createdAt: 'desc' }
      });

      return {
        success: true,
        data: accounts
      };
    } catch (error) {
      console.error('Get user accounts error:', error);
      return {
        success: false,
        message: 'Failed to retrieve accounts'
      };
    }
  }

  /**
   * Get account by ID
   */
  static async getAccountById(accountId: string, userId: string): Promise<AccountResponse> {
    try {
      const account = await prisma.account.findFirst({
        where: {
          id: accountId,
          accountHolderId: userId
        },
        include: {
          statements: {
            orderBy: { statementDate: 'desc' }
          },
          meterReadings: {
            orderBy: { readingDate: 'desc' }
          }
        }
      });

      if (!account) {
        return {
          success: false,
          message: 'Account not found'
        };
      }

      return {
        success: true,
        data: account
      };
    } catch (error) {
      console.error('Get account by ID error:', error);
      return {
        success: false,
        message: 'Failed to retrieve account'
      };
    }
  }

  /**
   * Create new account
   */
  static async createAccount(data: CreateAccountRequest): Promise<AccountResponse> {
    try {
      // Check if account number already exists
      const existingAccount = await prisma.account.findUnique({
        where: { accountNumber: data.accountNumber }
      });

      if (existingAccount) {
        return {
          success: false,
          message: 'Account number already exists'
        };
      }

      // Verify user exists
      const user = await prisma.user.findUnique({
        where: { id: data.accountHolderId }
      });

      if (!user) {
        return {
          success: false,
          message: 'User not found'
        };
      }

      const account = await prisma.account.create({
        data: {
          accountNumber: data.accountNumber,
          accountType: data.accountType,
          accountHolderId: data.accountHolderId
        },
        include: {
          accountHolder: {
            select: {
              id: true,
              firstName: true,
              lastName: true,
              email: true
            }
          }
        }
      });

      return {
        success: true,
        message: 'Account created successfully',
        data: account
      };
    } catch (error) {
      console.error('Create account error:', error);
      return {
        success: false,
        message: 'Failed to create account'
      };
    }
  }

  /**
   * Get account statements
   */
  static async getAccountStatements(accountId: string, userId: string): Promise<AccountResponse> {
    try {
      // Verify account belongs to user
      const account = await prisma.account.findFirst({
        where: {
          id: accountId,
          accountHolderId: userId
        }
      });

      if (!account) {
        return {
          success: false,
          message: 'Account not found'
        };
      }

      const statements = await prisma.statement.findMany({
        where: { accountId },
        orderBy: { statementDate: 'desc' }
      });

      return {
        success: true,
        data: statements
      };
    } catch (error) {
      console.error('Get account statements error:', error);
      return {
        success: false,
        message: 'Failed to retrieve statements'
      };
    }
  }

  /**
   * Get account meter readings
   */
  static async getAccountMeterReadings(accountId: string, userId: string): Promise<AccountResponse> {
    try {
      // Verify account belongs to user
      const account = await prisma.account.findFirst({
        where: {
          id: accountId,
          accountHolderId: userId
        }
      });

      if (!account) {
        return {
          success: false,
          message: 'Account not found'
        };
      }

      const meterReadings = await prisma.meterReading.findMany({
        where: { accountId },
        orderBy: { readingDate: 'desc' }
      });

      return {
        success: true,
        data: meterReadings
      };
    } catch (error) {
      console.error('Get account meter readings error:', error);
      return {
        success: false,
        message: 'Failed to retrieve meter readings'
      };
    }
  }

  /**
   * Submit meter reading
   */
  static async submitMeterReading(
    accountId: string,
    userId: string,
    readingData: {
      readingValue: number;
      readingType: string;
      readingDate: Date;
    }
  ): Promise<AccountResponse> {
    try {
      // Verify account belongs to user
      const account = await prisma.account.findFirst({
        where: {
          id: accountId,
          accountHolderId: userId
        }
      });

      if (!account) {
        return {
          success: false,
          message: 'Account not found'
        };
      }

      const meterReading = await prisma.meterReading.create({
        data: {
          accountId,
          readingDate: readingData.readingDate,
          readingValue: readingData.readingValue,
          readingType: readingData.readingType
        }
      });

      return {
        success: true,
        message: 'Meter reading submitted successfully',
        data: meterReading
      };
    } catch (error) {
      console.error('Submit meter reading error:', error);
      return {
        success: false,
        message: 'Failed to submit meter reading'
      };
    }
  }

  /**
   * Get dashboard data for user
   */
  static async getDashboardData(userId: string): Promise<AccountResponse> {
    try {
      const [accounts, recentStatements, recentMeterReadings] = await Promise.all([
        prisma.account.findMany({
          where: { accountHolderId: userId },
          select: {
            id: true,
            accountNumber: true,
            accountType: true,
            balance: true,
            status: true
          }
        }),
        prisma.statement.findMany({
          where: {
            account: {
              accountHolderId: userId
            }
          },
          orderBy: { statementDate: 'desc' },
          take: 5,
          include: {
            account: {
              select: {
                accountNumber: true,
                accountType: true
              }
            }
          }
        }),
        prisma.meterReading.findMany({
          where: {
            account: {
              accountHolderId: userId
            }
          },
          orderBy: { readingDate: 'desc' },
          take: 10,
          include: {
            account: {
              select: {
                accountNumber: true,
                accountType: true
              }
            }
          }
        })
      ]);

      const totalBalance = accounts.reduce((sum, account) => sum + Number(account.balance), 0);
      const activeAccounts = accounts.filter(account => account.status === 'active').length;

      return {
        success: true,
        data: {
          accounts,
          recentStatements,
          recentMeterReadings,
          summary: {
            totalAccounts: accounts.length,
            activeAccounts,
            totalBalance
          }
        }
      };
    } catch (error) {
      console.error('Get dashboard data error:', error);
      return {
        success: false,
        message: 'Failed to retrieve dashboard data'
      };
    }
  }
}

