import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { AuthService } from './auth.service';

@Injectable({
  providedIn: 'root'
})
export class WatchlistService {
private apiUrl = 'http://localhost:5224/api/Watchlist';

  constructor(
    private http: HttpClient,
    private authService: AuthService
  ) {}

  async getWatchlist(): Promise<any[]> {
    try {
      const token = await this.authService.getToken();
      const response: any = await this.http.get(this.apiUrl, {
        headers: { Authorization: `Bearer ${token}` }
      }).toPromise();
      return response || [];
    } catch (error) {
      return [];
    }
  }

  async addToWatchlist(movie: any): Promise<boolean> {
    try {
      const token = await this.authService.getToken();
      const payload = {
        ImdbId: movie.imdbID || movie.imdbId || movie.ImdbId,
        Title: movie.title || movie.Title,
        Year: movie.year || movie.Year,
        Poster: movie.poster || movie.Poster,
        Actors: movie.actors || movie.Actors,
        Genre: movie.genre || movie.Genre,
        Plot: movie.plot || movie.Plot,
        Director: movie.director || movie.Director,
        Runtime: movie.runtime || movie.Runtime,
        Rated: movie.rated || movie.Rated
      };
      await this.http.post(this.apiUrl, payload, {
        headers: { Authorization: `Bearer ${token}` }
      }).toPromise();
      return true;
    } catch (error) {
      console.error('Add to watchlist error:', error);
      return false;
    }
  }

  async removeFromWatchlist(imdbId: string): Promise<boolean> {
    try {
      const token = await this.authService.getToken();
      await this.http.delete(`${this.apiUrl}/${imdbId}`, {
        headers: { Authorization: `Bearer ${token}` }
      }).toPromise();
      return true;
    } catch (error) {
      return false;
    }
  }
}