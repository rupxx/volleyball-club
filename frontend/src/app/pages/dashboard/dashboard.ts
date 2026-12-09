import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { MatTableModule } from '@angular/material/table';
import { NgClass, CommonModule } from '@angular/common';
import { AuthService } from '../../core/services/auth.service';
import { HttpClient } from '@angular/common/http';
import { forkJoin, of } from 'rxjs';
import { catchError } from 'rxjs/operators';

@Component({
  selector: 'app-dashboard',
  imports: [MatTableModule, NgClass, CommonModule],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css',
})
export class DashboardComponent implements OnInit {
  private auth = inject(AuthService);
  private http = inject(HttpClient);
  private cdr  = inject(ChangeDetectorRef);
  private API  = 'http://localhost:5098';

  username = this.auth.currentUser()?.username ?? '';
  upcomingTrainings = 0;
  bookedLessons = 0;
  openOrders = 0;

  nextEvents: any[] = [];

  private readonly dayNames = ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday'];

  private dayName(dateStr: string): string {
    const d = new Date(dateStr);
    return this.dayNames[(d.getDay() + 6) % 7];
  }

  ngOnInit() {
    forkJoin({
      trainings: this.http.get<any[]>(`${this.API}/trainings`).pipe(catchError(() => of([]))),
      lessons:   this.http.get<any[]>(`${this.API}/lessons`).pipe(catchError(() => of([]))),
      orders:    this.http.get<any[]>(`${this.API}/orders`).pipe(catchError(() => of([]))),
      matches:   this.http.get<any[]>(`${this.API}/matches`).pipe(catchError(() => of([]))),
    }).subscribe(({ trainings, lessons, orders, matches }) => {
      this.upcomingTrainings = trainings.length;
      this.bookedLessons     = lessons.length;
      this.openOrders        = orders.length;

      const trainingEvents = trainings.map(t => ({
        day:      this.dayName(t.date),
        type:     'Training',
        details:  `Training · ${t.location}`,
        location: t.location,
      }));

      const lessonEvents = lessons.map(l => ({
        day:      this.dayName(l.date),
        type:     'Lesson',
        details:  `Lesson with ${l.trainerName}`,
        location: '—',
      }));

      const matchEvents = matches.map(m => ({
        day:      this.dayName(m.date),
        type:     'Match',
        details:  `vs ${m.opponent}`,
        location: m.location,
      }));

      // Combine and sort Mon → Sun
      this.nextEvents = [...trainingEvents, ...lessonEvents, ...matchEvents].sort((a, b) =>
        this.dayNames.indexOf(a.day) - this.dayNames.indexOf(b.day)
      );
      this.cdr.markForCheck();
    });
  }
}
