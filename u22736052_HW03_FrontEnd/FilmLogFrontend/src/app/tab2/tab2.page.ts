import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { WatchlistService } from '../services/watchlist.service';
import { WatchedService } from '../services/watched.service';
@Component({
  selector: 'app-tab2',
  templateUrl: './tab2.page.html',
  styleUrls: ['./tab2.page.scss'],
  standalone: false
})
export class Tab2Page implements OnInit {
  watchlist: any[] = [];
  loading: boolean = true;

  constructor(
    private watchlistService: WatchlistService,
    private watchedService: WatchedService,
    private router: Router
  ) {}

  async ngOnInit() {
    await this.loadWatchlist();
  }

  async ionViewWillEnter() {
    await this.loadWatchlist();
  }

  //Get all movies from user's watchlist
  async loadWatchlist() {
    this.loading = true;
    this.watchlist = await this.watchlistService.getWatchlist();
    this.loading = false;
  }

  //Update by moving movie from watchlist to watched
  async markAsWatched(movie: any) {
    const success = await this.watchedService.markAsWatched(movie);
    if (success) {
      await this.loadWatchlist();
      alert('Movie marked as watched!');
    } else {
      alert('Failed to mark as watched');
    }
  }

  //Remove movie from watchlist
  async removeFromWatchlist(imdbId: string) {
    const success = await this.watchlistService.removeFromWatchlist(imdbId);
    if (success) {
      await this.loadWatchlist();
      alert('Removed from watchlist');
    } else {
      alert('Failed to remove');
    }
  }

  //Displays placeholder if poster cannot display
  handleImageError(event: any) {
    event.target.src = 'https://placehold.co/300x450/2c3e50/white?text=No+Poster';
  }
}