import { prisma } from '../index';

export interface CreateQueryRequest {
  subject: string;
  description: string;
  category: string;
  priority?: string;
}

export interface CreateComplaintRequest {
  subject: string;
  description: string;
  category: string;
  priority?: string;
}

export interface QueryResponse {
  success: boolean;
  message: string;
  data?: any;
}

export class QueryService {
  /**
   * Create a new query
   */
  static async createQuery(userId: string, data: CreateQueryRequest): Promise<QueryResponse> {
    try {
      const query = await prisma.query.create({
        data: {
          userId,
          subject: data.subject,
          description: data.description,
          category: data.category,
          priority: data.priority || 'medium'
        },
        include: {
          user: {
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
        message: 'Query submitted successfully',
        data: query
      };
    } catch (error) {
      console.error('Create query error:', error);
      return {
        success: false,
        message: 'Failed to submit query'
      };
    }
  }

  /**
   * Create a new complaint
   */
  static async createComplaint(userId: string, data: CreateComplaintRequest): Promise<QueryResponse> {
    try {
      const complaint = await prisma.complaint.create({
        data: {
          userId,
          subject: data.subject,
          description: data.description,
          category: data.category,
          priority: data.priority || 'medium'
        },
        include: {
          user: {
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
        message: 'Complaint submitted successfully',
        data: complaint
      };
    } catch (error) {
      console.error('Create complaint error:', error);
      return {
        success: false,
        message: 'Failed to submit complaint'
      };
    }
  }

  /**
   * Get user's queries
   */
  static async getUserQueries(userId: string): Promise<QueryResponse> {
    try {
      const queries = await prisma.query.findMany({
        where: { userId },
        orderBy: { createdAt: 'desc' }
      });

      return {
        success: true,
        data: queries
      };
    } catch (error) {
      console.error('Get user queries error:', error);
      return {
        success: false,
        message: 'Failed to retrieve queries'
      };
    }
  }

  /**
   * Get user's complaints
   */
  static async getUserComplaints(userId: string): Promise<QueryResponse> {
    try {
      const complaints = await prisma.complaint.findMany({
        where: { userId },
        orderBy: { createdAt: 'desc' }
      });

      return {
        success: true,
        data: complaints
      };
    } catch (error) {
      console.error('Get user complaints error:', error);
      return {
        success: false,
        message: 'Failed to retrieve complaints'
      };
    }
  }

  /**
   * Get query by ID
   */
  static async getQueryById(queryId: string, userId: string): Promise<QueryResponse> {
    try {
      const query = await prisma.query.findFirst({
        where: {
          id: queryId,
          userId
        }
      });

      if (!query) {
        return {
          success: false,
          message: 'Query not found'
        };
      }

      return {
        success: true,
        data: query
      };
    } catch (error) {
      console.error('Get query by ID error:', error);
      return {
        success: false,
        message: 'Failed to retrieve query'
      };
    }
  }

  /**
   * Get complaint by ID
   */
  static async getComplaintById(complaintId: string, userId: string): Promise<QueryResponse> {
    try {
      const complaint = await prisma.complaint.findFirst({
        where: {
          id: complaintId,
          userId
        }
      });

      if (!complaint) {
        return {
          success: false,
          message: 'Complaint not found'
        };
      }

      return {
        success: true,
        data: complaint
      };
    } catch (error) {
      console.error('Get complaint by ID error:', error);
      return {
        success: false,
        message: 'Failed to retrieve complaint'
      };
    }
  }

  /**
   * Get all queries (admin/municipal admin only)
   */
  static async getAllQueries(): Promise<QueryResponse> {
    try {
      const queries = await prisma.query.findMany({
        include: {
          user: {
            select: {
              id: true,
              firstName: true,
              lastName: true,
              email: true,
              municipalityName: true
            }
          }
        },
        orderBy: { createdAt: 'desc' }
      });

      return {
        success: true,
        data: queries
      };
    } catch (error) {
      console.error('Get all queries error:', error);
      return {
        success: false,
        message: 'Failed to retrieve queries'
      };
    }
  }

  /**
   * Get all complaints (admin/municipal admin only)
   */
  static async getAllComplaints(): Promise<QueryResponse> {
    try {
      const complaints = await prisma.complaint.findMany({
        include: {
          user: {
            select: {
              id: true,
              firstName: true,
              lastName: true,
              email: true,
              municipalityName: true
            }
          }
        },
        orderBy: { createdAt: 'desc' }
      });

      return {
        success: true,
        data: complaints
      };
    } catch (error) {
      console.error('Get all complaints error:', error);
      return {
        success: false,
        message: 'Failed to retrieve complaints'
      };
    }
  }

  /**
   * Update query status (admin/municipal admin only)
   */
  static async updateQueryStatus(
    queryId: string,
    status: string,
    response?: string,
    assignedTo?: string
  ): Promise<QueryResponse> {
    try {
      const query = await prisma.query.update({
        where: { id: queryId },
        data: {
          status,
          response,
          assignedTo
        },
        include: {
          user: {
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
        message: 'Query status updated successfully',
        data: query
      };
    } catch (error) {
      console.error('Update query status error:', error);
      return {
        success: false,
        message: 'Failed to update query status'
      };
    }
  }

  /**
   * Update complaint status (admin/municipal admin only)
   */
  static async updateComplaintStatus(
    complaintId: string,
    status: string,
    response?: string,
    assignedTo?: string
  ): Promise<QueryResponse> {
    try {
      const complaint = await prisma.complaint.update({
        where: { id: complaintId },
        data: {
          status,
          response,
          assignedTo
        },
        include: {
          user: {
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
        message: 'Complaint status updated successfully',
        data: complaint
      };
    } catch (error) {
      console.error('Update complaint status error:', error);
      return {
        success: false,
        message: 'Failed to update complaint status'
      };
    }
  }

  /**
   * Get query/complaint statistics for dashboard
   */
  static async getQueryStatistics(): Promise<QueryResponse> {
    try {
      const [totalQueries, openQueries, totalComplaints, openComplaints] = await Promise.all([
        prisma.query.count(),
        prisma.query.count({ where: { status: 'open' } }),
        prisma.complaint.count(),
        prisma.complaint.count({ where: { status: 'open' } })
      ]);

      const queryStats = await prisma.query.groupBy({
        by: ['status'],
        _count: { status: true }
      });

      const complaintStats = await prisma.complaint.groupBy({
        by: ['status'],
        _count: { status: true }
      });

      return {
        success: true,
        data: {
          queries: {
            total: totalQueries,
            open: openQueries,
            byStatus: queryStats
          },
          complaints: {
            total: totalComplaints,
            open: openComplaints,
            byStatus: complaintStats
          }
        }
      };
    } catch (error) {
      console.error('Get query statistics error:', error);
      return {
        success: false,
        message: 'Failed to retrieve statistics'
      };
    }
  }
}

