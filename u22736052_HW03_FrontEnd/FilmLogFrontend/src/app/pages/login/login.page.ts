import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  templateUrl: './login.page.html',
  styleUrls: ['./login.page.scss'],
  standalone: false
})
export class LoginPage {
  email: string = '';
  password: string = '';

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  //Register new user
  async signUp() {
    if (!this.email || !this.password) {
      alert('Please enter email and password');
      return;
    }

    if (this.password.length < 6) {
      alert('Password must be at least 6 characters');
      return;
    }

    // Call backend to create account
    const success = await this.authService.register(this.email, this.password);
    if (success) {
      alert('Account created! Please login.');
      this.email = '';
      this.password = '';
    } else {
      alert('Email already exists. Please login.');
    }
  }

  // Reads user info and allows user to login
  async login() {
    if (!this.email || !this.password) {
      alert('Please enter email and password');
      return;
    }

    // Call backend to verify credentials and get token
    const success = await this.authService.login(this.email, this.password);
    if (success) {
      this.router.navigate(['/tabs']);
    } else {
      alert('Invalid credentials. Please try again or create an account.');
    }
  }
}