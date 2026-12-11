import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { API_BASE_URL } from './api.config';

interface Album {
  albumId: number;
  title: string;
  releaseDate: string; // ISO string
  authorId: number;
}

@Component({
  selector: 'app-albums',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './albums.component.html',
  styleUrl: './albums.component.css'
})
export class AlbumsComponent {
  private http = inject(HttpClient);

  albums = signal<Album[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);
  editingId = signal<number | null>(null);

  formTitle = signal('');
  formReleaseDate = signal<string>('');
  formAuthorId = signal<number | null>(null);

  constructor() {
    this.loadAlbums();
  }

  loadAlbums(): void {
    this.loading.set(true);
    this.error.set(null);
    this.http.get<Album[]>(`${API_BASE_URL}/Albums`).subscribe({
      next: (albums) => {
        this.albums.set(albums);
        this.loading.set(false);
      },
      error: (err) => {
        console.error(err);
        this.error.set('Failed to load albums.');
        this.loading.set(false);
      }
    });
  }

  resetForm(): void {
    this.editingId.set(null);
    this.formTitle.set('');
    this.formReleaseDate.set('');
    this.formAuthorId.set(null);
  }

  startCreate(): void {
    this.resetForm();
  }

  startEdit(album: Album): void {
    this.editingId.set(album.albumId);
    this.formTitle.set(album.title);
    // Convert ISO string to yyyy-MM-dd for input[type=date]
    this.formReleaseDate.set(album.releaseDate.substring(0, 10));
    this.formAuthorId.set(album.authorId);
  }

  submitForm(): void {
    const title = this.formTitle();
    const releaseDate = this.formReleaseDate();
    const authorId = this.formAuthorId();

    if (!title || !releaseDate || !authorId) {
      this.error.set('Please fill in all fields.');
      return;
    }

    this.loading.set(true);
    this.error.set(null);

    const payload = { title, releaseDate, authorId };
    const id = this.editingId();

    if (id === null) {
      this.http.post<Album>(`${API_BASE_URL}/Albums`, payload).subscribe({
        next: (created) => {
          this.albums.update((current) => [...current, created]);
          this.resetForm();
          this.loading.set(false);
        },
        error: (err) => {
          console.error(err);
          this.error.set('Failed to create album.');
          this.loading.set(false);
        }
      });
    } else {
      this.http.put(`${API_BASE_URL}/Albums/${id}`, payload, { responseType: 'text' }).subscribe({
        next: () => {
          this.albums.update((current) =>
            current.map((a) => (a.albumId === id ? { ...a, ...payload } as Album : a))
          );
          this.resetForm();
          this.loading.set(false);
        },
        error: (err) => {
          console.error(err);
          this.error.set('Failed to update album.');
          this.loading.set(false);
        }
      });
    }
  }

  delete(album: Album): void {
    if (!confirm(`Delete album "${album.title}"?`)) {
      return;
    }

    this.loading.set(true);
    this.error.set(null);

    this.http.delete(`${API_BASE_URL}/Albums/${album.albumId}`, { responseType: 'text' }).subscribe({
      next: () => {
        this.albums.update((current) => current.filter((a) => a.albumId !== album.albumId));
        this.loading.set(false);
      },
      error: (err) => {
        console.error(err);
        this.error.set('Failed to delete album.');
        this.loading.set(false);
      }
    });
  }
}
