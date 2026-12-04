import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
@Component({
  selector: 'app-login',
  imports: [RouterLink, FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {

  email: string = '';
  password: string = '';

  login() {
  this.http.post<any>(
    'https://localhost:7289/api/Auth/login', // kendi portunu kontrol et
    {
      email: this.email,
      password: this.password
    }
  ).subscribe({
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
  constructor(private http: HttpClient) {}
}