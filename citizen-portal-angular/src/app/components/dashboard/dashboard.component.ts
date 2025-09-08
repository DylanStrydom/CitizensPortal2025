import { Component, OnInit } from '@angular/core';
import { AuthService, User } from '../../services/auth.service';
import { MatSnackBar } from '@angular/material/snack-bar';

export interface DashboardStats {
  totalAccounts: number;
  activeAccounts: number;
  totalBalance: number;
  recentStatements: any[];
  recentMeterReadings: any[];
}

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss']
})
export class DashboardComponent implements OnInit {
  currentUser: User | null = null;
  dashboardStats: DashboardStats | null = null;
  isLoading = true;

  constructor(
    private authService: AuthService,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.loadUserData();
    this.loadDashboardData();
  }

  private loadUserData(): void {
    this.currentUser = this.authService.getCurrentUser();
  }

  private loadDashboardData(): void {
    // TODO: Implement dashboard data loading from API
    // For now, we'll use mock data
    setTimeout(() => {
      this.dashboardStats = {
        totalAccounts: 3,
        activeAccounts: 3,
        totalBalance: 1250.75,
        recentStatements: [
          {
            id: '1',
            accountNumber: 'ACC001',
            statementDate: new Date('2024-01-15'),
            amount: 250.50,
            status: 'paid'
          },
          {
            id: '2',
            accountNumber: 'ACC002',
            statementDate: new Date('2024-01-10'),
            amount: 180.25,
            status: 'pending'
          }
        ],
        recentMeterReadings: [
          {
            id: '1',
            accountNumber: 'ACC001',
            readingDate: new Date('2024-01-20'),
            readingValue: 1250,
            readingType: 'electricity'
          },
          {
            id: '2',
            accountNumber: 'ACC002',
            readingDate: new Date('2024-01-18'),
            readingValue: 850,
            readingType: 'water'
          }
        ]
      };
      this.isLoading = false;
    }, 1000);
  }

  getWelcomeMessage(): string {
    if (this.currentUser) {
      const hour = new Date().getHours();
      if (hour < 12) {
        return `Good morning, ${this.currentUser.firstName}!`;
      } else if (hour < 18) {
        return `Good afternoon, ${this.currentUser.firstName}!`;
      } else {
        return `Good evening, ${this.currentUser.firstName}!`;
      }
    }
    return 'Welcome to your dashboard!';
  }

  formatCurrency(amount: number): string {
    return new Intl.NumberFormat('en-ZA', {
      style: 'currency',
      currency: 'ZAR'
    }).format(amount);
  }

  formatDate(date: Date): string {
    return new Intl.DateTimeFormat('en-ZA', {
      year: 'numeric',
      month: 'short',
      day: 'numeric'
    }).format(new Date(date));
  }

  onQuickAction(action: string): void {
    switch (action) {
      case 'view-statements':
        // TODO: Navigate to statements page
        this.snackBar.open('Navigating to statements...', 'Close', { duration: 2000 });
        break;
      case 'submit-meter-reading':
        // TODO: Navigate to meter reading page
        this.snackBar.open('Navigating to meter readings...', 'Close', { duration: 2000 });
        break;
      case 'submit-query':
        // TODO: Navigate to query submission page
        this.snackBar.open('Navigating to query submission...', 'Close', { duration: 2000 });
        break;
      case 'view-profile':
        // TODO: Navigate to profile page
        this.snackBar.open('Navigating to profile...', 'Close', { duration: 2000 });
        break;
      default:
        this.snackBar.open('Action not implemented yet', 'Close', { duration: 2000 });
    }
  }
}