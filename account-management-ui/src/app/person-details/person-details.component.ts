import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Person, PersonService } from '../services/person.service';
import { AccountService } from '../services/account.service';

@Component({
  selector: 'app-person-details',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './person-details.component.html',
  styleUrl: './person-details.component.css'
})
export class PersonDetailsComponent implements OnInit {

  personId = 0;
  person!: Person;
  errorMessage = '';
  successMessage = '';

  newAccount = {
    accountNumber: '',
    personId: 0
  };

  constructor(
    private route: ActivatedRoute,
    private personService: PersonService,
    private accountService: AccountService
  ) { }

  ngOnInit(): void {
    this.personId = Number(this.route.snapshot.paramMap.get('id'));
    this.newAccount.personId = this.personId;
    this.loadPerson();
  }

  loadPerson(): void {
    this.personService.getPerson(this.personId).subscribe({
      next: (data) => {
        this.person = data;
      },
      error: () => {
        this.errorMessage = 'Could not load person details.';
      }
    });
  }

  savePerson(): void {
    this.errorMessage = '';
    this.successMessage = '';

    this.personService.updatePerson(this.personId, this.person).subscribe({
      next: () => {
        this.successMessage = 'Person saved successfully.';
        this.loadPerson();
      },
      error: (err) => {
        this.errorMessage = err.error;
      }
    });
  }

  addAccount(): void {
    this.errorMessage = '';
    this.successMessage = '';

    if (!this.newAccount.accountNumber) {
      this.errorMessage = 'Please enter an account number.';
      return;
    }

    this.accountService.createAccount(this.newAccount).subscribe({
      next: () => {
        this.successMessage = 'Account added successfully.';
        this.newAccount.accountNumber = '';
        this.loadPerson();
      },
      error: (err) => {
        console.log('Account creation error:', err);

        if (err.status === 400) {
          this.errorMessage = 'This account number already exists. Please use a different account number.';
        } else {
          this.errorMessage = 'Could not create account. Please try again.';
        }
      }
    });
  }
}
