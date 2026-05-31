import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { TransactionService } from '../services/transaction.service';

@Component({
  selector: 'app-transaction-details',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './transaction-details.component.html',
  styleUrl: './transaction-details.component.css'
})
export class TransactionDetailsComponent implements OnInit {

  transactionId = 0;
  transaction: any;
  errorMessage = '';
  successMessage = '';

  constructor(
    private route: ActivatedRoute,
    private transactionService: TransactionService
  ) { }

  ngOnInit(): void {
    this.transactionId = Number(this.route.snapshot.paramMap.get('id'));
    this.loadTransaction();
  }

  loadTransaction(): void {
    this.transactionService.getTransaction(this.transactionId).subscribe({
      next: (data) => {
        this.transaction = data;
        this.transaction.transactionDate = this.transaction.transactionDate.substring(0, 10);
      },
      error: () => {
        this.errorMessage = 'Could not load transaction.';
      }
    });
  }

  saveTransaction(): void {
    this.errorMessage = '';
    this.successMessage = '';

    this.transactionService.updateTransaction(this.transactionId, this.transaction).subscribe({
      next: () => {
        this.successMessage = 'Transaction saved successfully.';
        this.loadTransaction();
      },
      error: (err) => {
        this.errorMessage = err.error;
      }
    });
  }
}
