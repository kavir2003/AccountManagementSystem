import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AccountService {

  private apiUrl = 'https://localhost:7097/api/accounts';

  constructor(private http: HttpClient) { }

  getAccount(id: number): Observable<any> {
    return this.http.get(`${this.apiUrl}/${id}`);
  }

  createAccount(account: any): Observable<any> {
    return this.http.post(this.apiUrl, account);
  }

  updateAccount(id: number, account: any): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, account);
  }

  changeStatus(id: number, statusId: number): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}/status/${statusId}`, {});
  }
}
