import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { API_BASE_URL } from './api.config';

interface Musician {
  musicianId: number;
  fullName: string;
  primaryInstrument: string;
}

@Component({
  selector: 'app-musicians',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './musicians.component.html',
  styleUrl: './musicians.component.css'
})
export class MusiciansComponent {
  private http = inject(HttpClient);

  musicians = signal<Musician[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);
  editingId = signal<number | null>(null);

  formFullName = signal('');
  formPrimaryInstrument = signal('');

  constructor() {
    this.loadMusicians();
  }

  loadMusicians(): void {
    this.loading.set(true);
    this.error.set(null);
    this.http.get<Musician[]>(`${API_BASE_URL}/Musicians`).subscribe({
      next: (musicians) => {
        this.musicians.set(musicians);
        this.loading.set(false);
      },
      error: (err) => {
        console.error(err);
        this.error.set('Failed to load musicians.');
        this.loading.set(false);
      }
    });
  }

  resetForm(): void {
    this.editingId.set(null);
    this.formFullName.set('');
    this.formPrimaryInstrument.set('');
  }

  startCreate(): void {
    this.resetForm();
  }

  startEdit(musician: Musician): void {
    this.editingId.set(musician.musicianId);
    this.formFullName.set(musician.fullName);
    this.formPrimaryInstrument.set(musician.primaryInstrument);
  }

  submitForm(): void {
    const fullName = this.formFullName();
    const primaryInstrument = this.formPrimaryInstrument();

    if (!fullName || !primaryInstrument) {
      this.error.set('Please fill in all fields.');
      return;
    }

    this.loading.set(true);
    this.error.set(null);

    const payload = { fullName, primaryInstrument };
    const id = this.editingId();

    if (id === null) {
      this.http.post<Musician>(`${API_BASE_URL}/Musicians`, payload).subscribe({
        next: (created) => {
          this.musicians.update((current) => [...current, created]);
          this.resetForm();
          this.loading.set(false);
        },
        error: (err) => {
          console.error(err);
          this.error.set('Failed to create musician.');
          this.loading.set(false);
        }
      });
    } else {
      this.http.put(`${API_BASE_URL}/Musicians/${id}`, payload, { responseType: 'text' }).subscribe({
        next: () => {
          this.musicians.update((current) =>
            current.map((m) => (m.musicianId === id ? { ...m, ...payload } as Musician : m))
          );
          this.resetForm();
          this.loading.set(false);
        },
        error: (err) => {
          console.error(err);
          this.error.set('Failed to update musician.');
          this.loading.set(false);
        }
      });
    }
  }

  delete(musician: Musician): void {
    if (!confirm(`Delete musician "${musician.fullName}"?`)) {
      return;
    }

    this.loading.set(true);
    this.error.set(null);

    this.http.delete(`${API_BASE_URL}/Musicians/${musician.musicianId}`, { responseType: 'text' }).subscribe({
      next: () => {
        this.musicians.update((current) => current.filter((m) => m.musicianId !== musician.musicianId));
        this.loading.set(false);
      },
      error: (err) => {
        console.error(err);
        this.error.set('Failed to delete musician.');
        this.loading.set(false);
      }
    });
  }
}
