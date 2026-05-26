import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { WatchedService } from '../services/watched.service';
@Component({
  selector: 'app-tab3',
  templateUrl: './tab3.page.html',
  styleUrls: ['./tab3.page.scss'],
  standalone: false
})
export class Tab3Page implements OnInit {
  watchedList: any[] = [];
  loading: boolean = true;

  constructor(
    private watchedService: WatchedService,
    private router: Router
  ) {}

  async ngOnInit() {
    await this.loadWatchedList();
  }

  async ionViewWillEnter() {
    await this.loadWatchedList();
  }

  // Get all watched movies with times watched counter
  async loadWatchedList() {
    this.loading = true;
    this.watchedList = await this.watchedService.getWatchedList();
    this.loading = false;
  }

  //Remove movie from watched list
  async removeFromWatched(imdbId: string) {
    const success = await this.watchedService.removeFromWatched(imdbId);
    if (success) {
      await this.loadWatchedList();  // Refresh list
      alert('Removed from watched list');
    } else {
      alert('Failed to remove');
    }
  }

  //Displays placeholder if poster cannot display
  handleImageError(event: any) {
    event.target.src = 'https://placehold.co/300x450/2c3e50/white?text=No+Poster';
  }
}