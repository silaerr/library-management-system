import { Component } from '@angular/core';
import { RouterLink, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-login',
  imports: [RouterLink, FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {
  email = '';
  password = '';

  constructor(private http: HttpClient, private router: Router) {}

  login() {
    this.http.post<any>('https://localhost:7044/api/Auth/login', {
      email: this.email,
      password: this.password
    }).subscribe({
     next: (response) => {
  console.log(response);
  localStorage.setItem('token', response.token);
  alert('Giriş başarılı');
},

error: (err) => {
  console.log(err);
  alert('Giriş başarısız');
}
    });
  }
}