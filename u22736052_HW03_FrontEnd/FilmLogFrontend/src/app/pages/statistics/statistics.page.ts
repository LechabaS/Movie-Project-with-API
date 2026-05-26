import { Component, OnInit } from '@angular/core';
import Chart from 'Chart.js/auto';
import { WatchedService } from '../../services/watched.service';
import { WatchlistService } from '../../services/watchlist.service';

@Component({
  selector: 'app-statistics',
  templateUrl: './statistics.page.html',
  styleUrls: ['./statistics.page.scss'],
  standalone: false
})
export class StatisticsPage implements OnInit {
  loading: boolean = true;
  totalWatched: number = 0;
  totalWatchlist: number = 0;
  recentMovies: any[] = [];

  constructor(
    private watchedService: WatchedService,
    private watchlistService: WatchlistService
  ) {}

  async ngOnInit() {
    await this.loadData();
  }

  async loadData() {
    this.loading = true;
    
    //Get watched and watchlist data from backend
    const watchedList = await this.watchedService.getWatchedList();
    const watchlist = await this.watchlistService.getWatchlist();
    
    console.log('Watched List Data:', watchedList);
    
    this.totalWatched = watchedList.length;
    this.totalWatchlist = watchlist.length;
    this.recentMovies = watchedList.slice(-5).reverse();

    this.loading = false;

    setTimeout(() => {
      if (watchedList.length > 0) {
        this.createGenreChart(watchedList);
        this.createYearChart(watchedList);
      }
    }, 300);
  }

  //Pie Chart to display top 6 movies from watched
  createGenreChart(watchedList: any[]) {
    const canvas = document.getElementById('genreChart') as HTMLCanvasElement;
    if (!canvas) {
      console.error('genreChart canvas not found');
      return;
    }

    //Count how many times each genre appears
    const genreCount: {[key: string]: number} = {};
    
    for (let movie of watchedList) {
      let genreField = movie.genre || movie.Genre;
      if (genreField) {
        let genres = genreField.split(',');
        for (let genre of genres) {
          let cleanGenre = genre.trim();
          if (cleanGenre) {
            let times = movie.timesWatched || movie.TimesWatched || 1;
            if (genreCount[cleanGenre]) {
              genreCount[cleanGenre] += times;
            } else {
              genreCount[cleanGenre] = times;
            }
          }
        }
      }
    }

    //Get top 6 genres
    let sortedGenres = Object.entries(genreCount)
      .sort((a, b) => b[1] - a[1])
      .slice(0, 6);

    //Create pie chart
    new Chart(canvas, {
      type: 'pie',
      data: {
        labels: sortedGenres.map(g => g[0]),
        datasets: [{
          data: sortedGenres.map(g => g[1]),
          backgroundColor: ['#3498db', '#e74c3c', '#2ecc71', '#f39c12', '#9b59b6', '#1abc9c']
        }]
      }
    });
  }

  //Create bar charts to display number of movies watched per year
  createYearChart(watchedList: any[]) {
    const canvas = document.getElementById('yearChart') as HTMLCanvasElement;
    if (!canvas) {
      console.error('yearChart canvas not found');
      return;
    }

    const yearCount: {[key: string]: number} = {};
    
    for (let movie of watchedList) {
      let year = movie.year || movie.Year;
      if (year) {
        if (year.toString().includes('-')) {
          year = year.toString().split('-')[0];
        }
        year = year.toString();
        if (yearCount[year]) {
          yearCount[year]++;
        } else {
          yearCount[year] = 1;
        }
      }
    }

    let sortedYears = Object.entries(yearCount).sort((a, b) => a[0].localeCompare(b[0]));

    // Create bar chart
    new Chart(canvas, {
      type: 'bar',
      data: {
        labels: sortedYears.map(y => y[0]),
        datasets: [{
          label: 'Movies Watched',
          data: sortedYears.map(y => y[1]),
          backgroundColor: '#3498db'
        }]
      }
    });
  }
}