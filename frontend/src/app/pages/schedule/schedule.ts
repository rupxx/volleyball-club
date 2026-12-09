import { ChangeDetectorRef, Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NgClass, CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Router, NavigationEnd } from '@angular/router';
import { filter } from 'rxjs/operators';

@Component({
  selector: 'app-schedule',
  imports: [NgClass, CommonModule],
  templateUrl: './schedule.html',
  styleUrl: './schedule.css',
})
export class ScheduleComponent implements OnInit {
  private http = inject(HttpClient);
  private router = inject(Router);
  private cdr = inject(ChangeDetectorRef);
  private destroyRef = inject(DestroyRef);
  private API = 'http://localhost:5098';

  week: { name: string; events: { title: string; date: string; type: string }[] }[] = [
    { name: 'Mon', events: [] },
    { name: 'Tue', events: [] },
    { name: 'Wed', events: [] },
    { name: 'Thu', events: [] },
    { name: 'Fri', events: [] },
    { name: 'Sat', events: [] },
    { name: 'Sun', events: [] },
  ];

  ngOnInit() {
    this.loadAll();
    // FIX: reload when navigating back to this page
    this.router.events.pipe(
      filter(e => e instanceof NavigationEnd),
      takeUntilDestroyed(this.destroyRef)
    ).subscribe(() => {
      this.clearWeek();
      this.loadAll();
    });
  }

  clearWeek() {
    this.week.forEach(d => d.events = []);
  }

  loadAll() {
    this.http.get<any[]>(`${this.API}/trainings`).subscribe(list => {
      list.forEach(t => {
        const d = new Date(t.date);
        const idx = (d.getDay() + 6) % 7; // Mon=0 … Sun=6
        this.week[idx].events.push({
          title: `Training · ${t.location}`,
          date: '',
          type: 'training'
        });
      });
      this.cdr.markForCheck();
    });

    this.http.get<any[]>(`${this.API}/matches`).subscribe(list => {
      list.forEach(m => {
        const d = new Date(m.date);
        const idx = (d.getDay() + 6) % 7;
        this.week[idx].events.push({
          title: `vs ${m.opponent}`,
          date: m.location,
          type: 'match'
        });
      });
      this.cdr.markForCheck();
    });

    this.http.get<any[]>(`${this.API}/lessons`).subscribe(list => {
      list.forEach(l => {
        const d = new Date(l.date);
        const idx = (d.getDay() + 6) % 7;
        this.week[idx].events.push({
          title: `Lesson with ${l.trainerName}`,
          date: '',
          type: 'lesson'
        });
      });
      this.cdr.markForCheck();
    });
  }
}
