import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { API_BASE_URL } from './api.config';

interface Playlist {
  playlistId: number;
  name: string;
}

@Component({
  selector: 'app-playlists',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './playlists.component.html',
  styleUrl: './playlists.component.css'
})
export class PlaylistsComponent {
  private http = inject(HttpClient);

  playlists = signal<Playlist[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);
  editingId = signal<number | null>(null);

  formName = signal('');

  constructor() {
    this.loadPlaylists();
  }

  loadPlaylists(): void {
    this.loading.set(true);
    this.error.set(null);
    this.http.get<Playlist[]>(`${API_BASE_URL}/Playlists`).subscribe({
      next: (playlists) => {
        this.playlists.set(playlists);
        this.loading.set(false);
      },
      error: (err) => {
        console.error(err);
        this.error.set('Failed to load playlists.');
        this.loading.set(false);
      }
    });
  }

  resetForm(): void {
    this.editingId.set(null);
    this.formName.set('');
  }

  startCreate(): void {
    this.resetForm();
  }

  startEdit(playlist: Playlist): void {
    this.editingId.set(playlist.playlistId);
    this.formName.set(playlist.name);
  }

  submitForm(): void {
    const name = this.formName();

    if (!name) {
      this.error.set('Please fill in all fields.');
      return;
    }

    this.loading.set(true);
    this.error.set(null);

    const payload = { name };
    const id = this.editingId();

    if (id === null) {
      this.http.post<Playlist>(`${API_BASE_URL}/Playlists`, payload).subscribe({
        next: (created) => {
          this.playlists.update((current) => [...current, created]);
          this.resetForm();
          this.loading.set(false);
        },
        error: (err) => {
          console.error(err);
          this.error.set('Failed to create playlist.');
          this.loading.set(false);
        }
      });
    } else {
      this.http.put(`${API_BASE_URL}/Playlists/${id}`, payload, { responseType: 'text' }).subscribe({
        next: () => {
          this.playlists.update((current) =>
            current.map((p) => (p.playlistId === id ? { ...p, ...payload } as Playlist : p))
          );
          this.resetForm();
          this.loading.set(false);
        },
        error: (err) => {
          console.error(err);
          this.error.set('Failed to update playlist.');
          this.loading.set(false);
        }
      });
    }
  }

  delete(playlist: Playlist): void {
    if (!confirm(`Delete playlist "${playlist.name}"?`)) {
      return;
    }

    this.loading.set(true);
    this.error.set(null);

    this.http.delete(`${API_BASE_URL}/Playlists/${playlist.playlistId}`, { responseType: 'text' }).subscribe({
      next: () => {
        this.playlists.update((current) => current.filter((p) => p.playlistId !== playlist.playlistId));
        this.loading.set(false);
      },
      error: (err) => {
        console.error(err);
        this.error.set('Failed to delete playlist.');
        this.loading.set(false);
      }
    });
  }
}
