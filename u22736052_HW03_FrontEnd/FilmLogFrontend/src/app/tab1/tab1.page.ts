import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { MovieService } from '../services/movie.service';

@Component({
  selector: 'app-tab1',
  templateUrl: './tab1.page.html',
  styleUrls: ['./tab1.page.scss'],
  standalone: false
})
export class Tab1Page {
  searchTerm: string = '';
  movies: any[] = [];
  loading: boolean = false;

  private defaultSearches = [
    'Inception', 'Matrix', 'Avatar', 'Titanic', 'Gladiator',
    'Interstellar', 'Dark Knight', 'Pulp Fiction', 'Forrest Gump',
    'Fight Club', 'Goodfellas', 'Casablanca', 'Jaws', 'Rocky'
  ];

  constructor(
    private movieService: MovieService,
    private router: Router
  ) {}

  ionViewWillEnter() {
    this.loadDefaultMovies();
  }

  //When searchbar is clicked, it triggers search
  onSearchChange() {
    if (this.searchTerm.trim().length > 2) {
      this.searchMovies();
    } else if (this.searchTerm.length === 0) {
      this.loadDefaultMovies();
    }
  }

  //Load default movies on page load
  async loadDefaultMovies() {
    this.loading = true;
    this.movies = [];
    
    // Search each popular movie title
    try {
      for (let search of this.defaultSearches) {
        if (this.movies.length >= 24) break;
        
        const data: any = await this.movieService.searchMovies(search);
        if (data && data.length > 0) {
          for (let movie of data) {
            const exists = this.movies.some(m => m.imdbID === movie.imdbID);
            if (!exists) {
              this.movies.push(movie);
            }
            if (this.movies.length >= 24) break;
          }
        }
      }
      
      console.log('Movies loaded:', this.movies.length);
    } catch (err: any) {
      console.error('Error loading movies:', err);
      this.movies = [];
    } finally {
      this.loading = false;
    }
  }

  //Search movie by title
  async searchMovies() {
    if (!this.searchTerm.trim()) return;

    this.loading = true;

    try {
      const data: any = await this.movieService.searchMovies(this.searchTerm);
      if (data && data.length > 0) {
        this.movies = data;
      } else {
        this.movies = [];
      }
    } catch (err: any) {
      console.error('Search error:', err);
      this.movies = [];
    } finally {
      this.loading = false;
    }
  }

  //Navigate to movie details page
  viewDetails(movie: any) {
    this.router.navigate(['/pages/movie-details'], {
      queryParams: { imdbId: movie.imdbID }
    });
  }

  //Displays placeholder if poster cannot display
  handleImageError(event: any) {
    event.target.src = 'https://placehold.co/300x450/2c3e50/white?text=No+Poster';
  }
}