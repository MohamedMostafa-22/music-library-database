import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { API_BASE_URL } from './api.config';

interface Author {
  authorId: number;
  name: string;
  origin: string;
}

@Component({
  selector: 'app-authors',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './authors.component.html',
  styleUrl: './authors.component.css'
})
export class AuthorsComponent {
  private http = inject(HttpClient);

  authors = signal<Author[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);
  editingId = signal<number | null>(null);

  formName = signal('');
  formOrigin = signal('');

  constructor() {
    this.loadAuthors();
  }

  loadAuthors(): void {
    this.loading.set(true);
    this.error.set(null);
    this.http.get<Author[]>(`${API_BASE_URL}/Authors`).subscribe({
      next: (authors) => {
        this.authors.set(authors);
        this.loading.set(false);
      },
      error: (err) => {
        console.error(err);
        this.error.set('Failed to load authors.');
        this.loading.set(false);
      }
    });
  }

  resetForm(): void {
    this.editingId.set(null);
    this.formName.set('');
    this.formOrigin.set('');
  }

  startCreate(): void {
    this.resetForm();
  }

  startEdit(author: Author): void {
    this.editingId.set(author.authorId);
    this.formName.set(author.name);
    this.formOrigin.set(author.origin);
  }

  submitForm(): void {
    const name = this.formName();
    const origin = this.formOrigin();

    if (!name || !origin) {
      this.error.set('Please fill in all fields.');
      return;
    }

    this.loading.set(true);
    this.error.set(null);

    const payload = { name, origin };
    const id = this.editingId();

    if (id === null) {
      this.http.post<Author>(`${API_BASE_URL}/Authors`, payload).subscribe({
        next: (created) => {
          this.authors.update((current) => [...current, created]);
          this.resetForm();
          this.loading.set(false);
        },
        error: (err) => {
          console.error(err);
          this.error.set('Failed to create author.');
          this.loading.set(false);
        }
      });
    } else {
      this.http.put(`${API_BASE_URL}/Authors/${id}`, payload, { responseType: 'text' }).subscribe({
        next: () => {
          this.authors.update((current) =>
            current.map((a) => (a.authorId === id ? { ...a, ...payload } as Author : a))
          );
          this.resetForm();
          this.loading.set(false);
        },
        error: (err) => {
          console.error(err);
          this.error.set('Failed to update author.');
          this.loading.set(false);
        }
      });
    }
  }

  delete(author: Author): void {
    if (!confirm(`Delete author "${author.name}"?`)) {
      return;
    }

    this.loading.set(true);
    this.error.set(null);

    this.http.delete(`${API_BASE_URL}/Authors/${author.authorId}`, { responseType: 'text' }).subscribe({
      next: () => {
        this.authors.update((current) => current.filter((a) => a.authorId !== author.authorId));
        this.loading.set(false);
      },
      error: (err) => {
        console.error(err);
        this.error.set('Failed to delete author.');
        this.loading.set(false);
      }
    });
  }
}
