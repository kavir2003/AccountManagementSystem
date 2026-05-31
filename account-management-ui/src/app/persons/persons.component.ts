import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Person, PersonService } from '../services/person.service';

@Component({
  selector: 'app-persons',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './persons.component.html',
  styleUrl: './persons.component.css'
})
export class PersonsComponent implements OnInit {

  persons: Person[] = [];
  search = '';
  page = 1;
  totalRecords = 0;
  pageSize = 10;
  errorMessage = '';

  newPerson: Person = {
    id: 0,
    idNumber: '',
    firstName: '',
    surname: '',
    email: '',
    phoneNumber: ''
  };

  constructor(
    private personService: PersonService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.loadPersons();
  }

  loadPersons(): void {
    this.personService.getPersons(this.search, this.page).subscribe({
      next: (result) => {
        this.persons = result.data;
        this.totalRecords = result.totalRecords;
      },
      error: () => {
        this.errorMessage = 'Could not load persons.';
      }
    });
  }

  createPerson(): void {
    this.errorMessage = '';

    if (!this.newPerson.idNumber || !this.newPerson.firstName || !this.newPerson.surname) {
      this.errorMessage = 'ID Number, First Name and Surname are required.';
      return;
    }

    this.personService.createPerson(this.newPerson).subscribe({
      next: (person) => {
        this.errorMessage = '';
        this.router.navigate(['/persons', person.id]);
      },
      error: (err) => {
        console.log('Create person error:', err);

        if (err.status === 400) {
          this.errorMessage = 'A person with this ID Number already exists. Please use a different ID Number.';
          alert(this.errorMessage);
        } else if (typeof err.error === 'string') {
          this.errorMessage = err.error;
          alert(this.errorMessage);
        } else {
          this.errorMessage = 'Could not create person. Please check the details and try again.';
          alert(this.errorMessage);
        }
      }
    });
  }

  deletePerson(id: number): void {
    this.errorMessage = '';

    if (!confirm('Are you sure you want to delete this person?')) {
      return;
    }

    this.personService.deletePerson(id).subscribe({
      next: () => {
        this.loadPersons();
        alert('Person deleted successfully.');
      },
      error: (err) => {
        console.log('Delete error:', err);

        if (typeof err.error === 'string') {
          this.errorMessage = err.error;
          alert(err.error);
        } else {
          this.errorMessage = 'This person cannot be deleted because they may have active/open accounts.';
          alert(this.errorMessage);
        }
      }
    });
  }

  nextPage(): void {
    if (this.page * this.pageSize < this.totalRecords) {
      this.page++;
      this.loadPersons();
    }
  }

  previousPage(): void {
    if (this.page > 1) {
      this.page--;
      this.loadPersons();
    }
  }
}
