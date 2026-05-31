import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Person {
  id: number;
  idNumber: string;
  firstName: string;
  surname: string;
  email: string;
  phoneNumber: string;
  accounts?: any[];
}

@Injectable({
  providedIn: 'root'
})
export class PersonService {

  private apiUrl = 'https://localhost:7097/api/persons';

  constructor(private http: HttpClient) { }

  getPersons(search: string = '', page: number = 1): Observable<any> {
    return this.http.get(`${this.apiUrl}?search=${search}&page=${page}`);
  }

  getPerson(id: number): Observable<Person> {
    return this.http.get<Person>(`${this.apiUrl}/${id}`);
  }

  createPerson(person: Person): Observable<Person> {
    return this.http.post<Person>(this.apiUrl, person);
  }

  updatePerson(id: number, person: Person): Observable<Person> {
    return this.http.put<Person>(`${this.apiUrl}/${id}`, person);
  }

  deletePerson(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
