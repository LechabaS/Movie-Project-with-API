import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { MovieService } from '../../services/movie.service';
import { WatchlistService } from '../../services/watchlist.service';

@Component({
  selector: 'app-movie-details',
  templateUrl: './movie-details.page.html',
  styleUrls: ['./movie-details.page.scss'],
  standalone: false
})
export class MovieDetailsPage implements OnInit {
  movie: any = null;
  imdbId: string = '';

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private movieService: MovieService,
    private watchlistService: WatchlistService
  ) {}

  //Retrieve IMDB ID and load movie details
  ngOnInit() {
    this.route.queryParams.subscribe(params => {
      if (params['imdbId']) {
        this.imdbId = params['imdbId'];
        this.loadMovieDetails();
      }
    });
  }

  //retrieve details from backend
  async loadMovieDetails() {
    try {
      const data: any = await this.movieService.getMovieDetails(this.imdbId);
      this.movie = data;
    } catch (err: any) {
      console.error('Error loading movie details', err);
      alert('Failed to load movie details');
    }
  }

  //Add current movie to watchlist
  async addToWatchlist() {
    try {
      const result = await this.watchlistService.addToWatchlist(this.movie);
      if (result) {
        alert('Added to watchlist!');
      } else {
        alert('Movie already in watchlist');
      }
    } catch (err: any) {
      console.error('Error adding to watchlist', err);
      alert('Failed to add to watchlist');
    }
  }

  //Displays placeholder if poster cannot display
  handleMissingImage(event: any) {
    const target = event.target;
    if (target.src.includes('placeholder')) {
      return;
    }
    target.src = 'https://placehold.co/300x450/2c3e50/white?text=No+Poster';
  }
}