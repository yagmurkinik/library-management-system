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
  fullName: string = '';
  email: string = '';
  password: string = '';

  constructor(private http: HttpClient, private router: Router) {}

 register() {
  this.http.post(
    'https://localhost:7289/api/Auth/register',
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
      console.log(err.error);
      alert(JSON.stringify(err.error));
    }
  });
}}