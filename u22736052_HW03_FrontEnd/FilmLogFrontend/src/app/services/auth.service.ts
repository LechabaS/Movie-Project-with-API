import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Storage } from '@ionic/storage-angular';
import { Router } from '@angular/router';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
private apiUrl = 'http://localhost:5224/api/Auth';
  private tokenKey = 'filmlog_token';

  constructor(
    private http: HttpClient,
    private storage: Storage,
    private router: Router
  ) {
    this.init();
  }

  async init() {
    await this.storage.create();
  }

  async register(email: string, password: string): Promise<boolean> {
    try {
      await this.http.post(`${this.apiUrl}/register`, { email, password }).toPromise();
      return true;
    } catch (error) {
      return false;
    }
  }

  async login(email: string, password: string): Promise<boolean> {
    try {
      const response: any = await this.http.post(`${this.apiUrl}/login`, { email, password }).toPromise();
      if (response && response.token) {
        await this.storage.set(this.tokenKey, response.token);
        return true;
      }
      return false;
    } catch (error) {
      return false;
    }
  }

  async logout(): Promise<void> {
    await this.storage.remove(this.tokenKey);
    this.router.navigate(['/login']);
  }

  async getToken(): Promise<string | null> {
    return await this.storage.get(this.tokenKey);
  }
}