import { Routes } from '@angular/router';

import { HomeComponent } from './home/home.component';
import { AboutComponent } from './about/about.component';
import { ContactComponent } from './contact/contact.component';
import { LoginComponent } from './login/login.component';
import { PersonsComponent } from './persons/persons.component';
import { PersonDetailsComponent } from './person-details/person-details.component';
import { AccountDetailsComponent } from './account-details/account-details.component';
import { TransactionDetailsComponent } from './transaction-details/transaction-details.component';

import { authGuard } from './guards/auth.guard';

export const routes: Routes = [
  { path: '', component: HomeComponent },
  { path: 'home', component: HomeComponent },
  { path: 'about', component: AboutComponent },
  { path: 'contact', component: ContactComponent },
  { path: 'login', component: LoginComponent },

  { path: 'persons', component: PersonsComponent, canActivate: [authGuard] },
  { path: 'persons/:id', component: PersonDetailsComponent, canActivate: [authGuard] },
  { path: 'accounts/:id', component: AccountDetailsComponent, canActivate: [authGuard] },
  { path: 'transactions/:id', component: TransactionDetailsComponent, canActivate: [authGuard] }
];
