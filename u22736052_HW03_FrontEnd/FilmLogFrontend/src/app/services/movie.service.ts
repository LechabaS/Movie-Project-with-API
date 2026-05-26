import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { AuthService } from './auth.service';

@Injectable({
  providedIn: 'root'
})
export class MovieService {
private apiUrl = 'http://localhost:5224/api/Movies';
  constructor(
    private http: HttpClient,
    private authService: AuthService
  ) {}

  async searchMovies(title: string): Promise<any> {
    try {
      const token = await this.authService.getToken();
      const headers = new HttpHeaders({
        'Authorization': `Bearer ${token}`
      });
      const response: any = await this.http.get(`${this.apiUrl}/search?title=${encodeURIComponent(title)}`, { headers }).toPromise();
      return response || [];
    } catch (error: any) {
      if (error.status === 404) {
        return [];
      }
      throw error;
    }
  }

  async getMovieDetails(imdbId: string): Promise<any> {
    const token = await this.authService.getToken();
    const headers = new HttpHeaders({
      'Authorization': `Bearer ${token}`
    });
    return this.http.get(`${this.apiUrl}/${imdbId}`, { headers }).toPromise();
  }
}