import { Routes } from '@angular/router';
import { Login } from './pages/login/login';
import { Register } from './pages/register/register';
import { Books } from './pages/books/books';
import { MyBooks } from './pages/my-books/my-books';
import { Admin } from './pages/admin/admin';


export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'login', component: Login },
  { path: 'register', component: Register },
  { path: 'books', component: Books },
  { path: 'my-books', component: MyBooks },
  { path: 'admin', component: Admin }

];