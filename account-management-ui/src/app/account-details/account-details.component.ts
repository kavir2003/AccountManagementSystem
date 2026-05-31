import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { AccountService } from '../services/account.service';
import { TransactionService } from '../services/transaction.service';

@Component({
  selector: 'app-account-details',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './account-details.component.html',
  styleUrl: './account-details.component.css'
})
export class AccountDetailsComponent implements OnInit {

  accountId = 0;
  account: any;
  errorMessage = '';
  successMessage = '';

  newTransaction = {
    transactionDate: '',
    transactionType: 'Debit',
    amount: 0,
    description: '',
    accountId: 0
  };

  constructor(
    private route: ActivatedRoute,
    private accountService: AccountService,
    private transactionService: TransactionService
  ) { }

  ngOnInit(): void {
    this.accountId = Number(this.route.snapshot.paramMap.get('id'));
    this.newTransaction.accountId = this.accountId;
    this.loadAccount();
  }

  loadAccount(): void {
    this.accountService.getAccount(this.accountId).subscribe({
      next: (data) => {
        this.account = data;
      },
      error: () => {
        this.errorMessage = 'Could not load account.';
      }
    });
  }

  saveAccount(): void {
    this.errorMessage = '';
    this.successMessage = '';

    this.accountService.updateAccount(this.accountId, this.account).subscribe({
      next: () => {
        this.successMessage = 'Account saved successfully.';
        this.loadAccount();
      },
      error: (err) => {
        this.errorMessage = err.error;
      }
    });
  }

  closeAccount(): void {
    this.changeStatus(2);
  }

  openAccount(): void {
    this.changeStatus(1);
  }

  changeStatus(statusId: number): void {
    this.errorMessage = '';
    this.successMessage = '';

    this.accountService.changeStatus(this.accountId, statusId).subscribe({
      next: () => {
        this.successMessage = 'Account status updated.';
        this.loadAccount();
      },
      error: (err) => {
        this.errorMessage = err.error;
      }
    });
  }

  addTransaction(): void {
    this.errorMessage = '';
    this.successMessage = '';

    this.transactionService.createTransaction(this.newTransaction).subscribe({
      next: () => {
        this.successMessage = 'Transaction added successfully.';
        this.newTransaction = {
          transactionDate: '',
          transactionType: 'Debit',
          amount: 0,
          description: '',
          accountId: this.accountId
        };
        this.loadAccount();
      },
      error: (err) => {
        this.errorMessage = err.error;
      }
    });
  }
}
