import { ChangeDetectorRef, Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatTableModule } from '@angular/material/table';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { FormsModule } from '@angular/forms';
import { NgClass, CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Router, NavigationEnd } from '@angular/router';
import { filter } from 'rxjs/operators';
import { catchError } from 'rxjs/operators';
import { of } from 'rxjs';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-lessons',
  imports: [MatTableModule, MatFormFieldModule, MatInputModule, MatSelectModule,
    MatButtonModule, FormsModule, NgClass, CommonModule],
  templateUrl: './lessons.html',
  styleUrl: './lessons.css',
})
export class LessonsComponent implements OnInit {
  private http   = inject(HttpClient);
  private auth   = inject(AuthService);
  private router = inject(Router);
  private cdr    = inject(ChangeDetectorRef);
  private destroyRef = inject(DestroyRef);
  private API    = 'http://localhost:5098';

  trainers:  any[]        = [];
  lessons:   any[]        = [];
  trainerId: number | null = null;
  selectedDay = '';
  hint       = '';

  readonly days = ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday'];

  get isAdmin(): boolean { return this.auth.currentUser()?.role === 'Admin'; }

  ngOnInit() {
    this.http.get<any[]>(`${this.API}/trainers`).pipe(catchError(() => of([])))
      .subscribe(t => { this.trainers = t; this.cdr.markForCheck(); });
    this.loadLessons();
    this.router.events.pipe(
      filter(e => e instanceof NavigationEnd),
      takeUntilDestroyed(this.destroyRef)
    ).subscribe(() => this.loadLessons());
  }

  loadLessons() {
    this.http.get<any[]>(`${this.API}/lessons`).pipe(catchError(() => of([])))
      .subscribe(l => { this.lessons = l; this.cdr.markForCheck(); });
  }

  /** Returns the date string for the next upcoming occurrence of a given weekday name */
  private nextDateForDay(dayName: string): string {
    const dayIndex = this.days.indexOf(dayName); // 0=Mon … 6=Sun
    const today = new Date();
    // getDay(): 0=Sun,1=Mon…6=Sat → convert to Mon=0…Sun=6
    const todayIdx = (today.getDay() + 6) % 7;
    const diff = (dayIndex - todayIdx + 7) % 7 || 7; // always pick upcoming (min 1 day ahead if same day)
    const target = new Date(today);
    target.setDate(today.getDate() + diff);
    // Format as YYYY-MM-DD for the API
    return target.toISOString().split('T')[0];
  }

  book() {
    if (!this.trainerId || !this.selectedDay) { this.hint = 'Please select a trainer and day.'; return; }
    const date = this.nextDateForDay(this.selectedDay);
    this.http.post(`${this.API}/lessons`, { trainerId: this.trainerId, date }).subscribe({
      next: () => { this.hint = '✓ Lesson booked!'; this.trainerId = null; this.selectedDay = ''; this.loadLessons(); this.cdr.markForCheck(); },
      error: () => { this.hint = 'Booking failed.'; this.cdr.markForCheck(); }
    });
  }

  cancel(id: number) {
    this.http.delete(`${this.API}/lessons/${id}`).subscribe(() => this.loadLessons());
  }

  /** Display the day of week for a lesson date */
  dayOfWeek(dateStr: string): string {
    const d = new Date(dateStr);
    return this.days[(d.getDay() + 6) % 7];
  }
}
