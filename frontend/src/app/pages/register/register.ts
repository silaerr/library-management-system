import { Component } from '@angular/core';
import { RouterLink, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-register',
  imports: [RouterLink, FormsModule],
  templateUrl: './register.html',
  styleUrl: './register.css',
})
export class Register {
  fullName = '';
  email = '';
  password = '';

  constructor(private http: HttpClient, private router: Router) {}

  register() {
    this.http.post(
  'https://localhost:7044/api/Auth/register',
  {
    email: this.email,
    password: this.password
  },
  { responseType: 'text' }
).subscribe({
  next: () => {
    alert('Kayıt başarılı');
    this.router.navigate(['/login']);
  },
  error: (err) => {
    console.log(err);
    alert('Kayıt başarısız');
  }
});
  }
}