import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { MatTableModule } from '@angular/material/table';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-admin',
  imports: [MatTableModule, MatFormFieldModule, MatInputModule, MatSelectModule, MatButtonModule, FormsModule],
  templateUrl: './admin.html',
  styleUrl: './admin.css',
})
export class AdminComponent implements OnInit {
  private http = inject(HttpClient);
  private cdr = inject(ChangeDetectorRef);
  private API = 'http://localhost:5098';

  users:       any[] = [];
  trainings:   any[] = [];
  matches:     any[] = [];
  trainerList: any[] = [];

  showAddTraining = false;
  showAddMatch    = false;

  readonly days = ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday'];

  newTraining = { day: '', location: '', trainerId: null as number | null };
  newMatch    = { day: '', opponent: '', location: '' };

  ngOnInit() {
    this.load();
    this.http.get<any[]>(`${this.API}/trainers`).subscribe(t => { this.trainerList = t; this.cdr.markForCheck(); });
  }

  load() {
    this.http.get<any[]>(`${this.API}/players`).subscribe(u => { this.users = u; this.cdr.markForCheck(); });
    this.http.get<any[]>(`${this.API}/trainings`).subscribe(t => { this.trainings = t; this.cdr.markForCheck(); });
    this.http.get<any[]>(`${this.API}/matches`).subscribe(m => { this.matches = m; this.cdr.markForCheck(); });
  }

  /** Returns the date string (YYYY-MM-DD) for the next upcoming occurrence of a weekday name */
  private nextDateForDay(dayName: string): string {
    const dayIndex = this.days.indexOf(dayName);
    const today = new Date();
    const todayIdx = (today.getDay() + 6) % 7;
    const diff = (dayIndex - todayIdx + 7) % 7 || 7;
    const target = new Date(today);
    target.setDate(today.getDate() + diff);
    return target.toISOString().split('T')[0];
  }

  /** Returns the day-of-week name for a date string from the API */
  dayOfWeek(dateStr: string): string {
    const d = new Date(dateStr);
    return this.days[(d.getDay() + 6) % 7];
  }

  addTraining() {
    if (!this.newTraining.day || !this.newTraining.location || !this.newTraining.trainerId) return;
    const payload = {
      date: this.nextDateForDay(this.newTraining.day) + 'T09:00:00',
      location: this.newTraining.location,
      trainerId: this.newTraining.trainerId,
    };
    this.http.post(`${this.API}/trainings`, payload).subscribe(() => {
      this.showAddTraining = false;
      this.newTraining = { day: '', location: '', trainerId: null };
      this.load();
      this.cdr.markForCheck();
    });
  }

  deleteTraining(id: number) {
    this.http.delete(`${this.API}/trainings/${id}`).subscribe(() => this.load());
  }

  addMatch() {
    if (!this.newMatch.day || !this.newMatch.opponent || !this.newMatch.location) return;
    const payload = {
      date: this.nextDateForDay(this.newMatch.day) + 'T09:00:00',
      opponent: this.newMatch.opponent,
      location: this.newMatch.location,
    };
    this.http.post(`${this.API}/matches`, payload).subscribe(() => {
      this.showAddMatch = false;
      this.newMatch = { day: '', opponent: '', location: '' };
      this.load();
      this.cdr.markForCheck();
    });
  }

  deleteMatch(id: number) {
    this.http.delete(`${this.API}/matches/${id}`).subscribe(() => this.load());
  }

  deleteUser(id: number) {
    this.http.delete(`${this.API}/players/${id}`).subscribe(() => this.load());
  }
}
