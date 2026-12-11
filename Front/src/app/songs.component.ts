import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { API_BASE_URL } from './api.config';

interface Song {
  songId: number;
  title: string;
  genre: string;
  duration: number;
  albumId: number;
}

@Component({
  selector: 'app-songs',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './songs.component.html',
  styleUrl: './songs.component.css'
})
export class SongsComponent {
  private http = inject(HttpClient);

  songs = signal<Song[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);
  editingSongId = signal<number | null>(null);

  formTitle = signal('');
  formGenre = signal('');
  formDuration = signal<number | null>(null);
  formAlbumId = signal<number | null>(null);

  constructor() {
    this.loadSongs();
  }

  loadSongs(): void {
    this.loading.set(true);
    this.error.set(null);
    this.http.get<Song[]>(`${API_BASE_URL}/Songs`).subscribe({
      next: (songs) => {
        this.songs.set(songs);
        this.loading.set(false);
      },
      error: (err) => {
        console.error(err);
        this.error.set('Failed to load songs.');
        this.loading.set(false);
      }
    });
  }

  resetForm(): void {
    this.editingSongId.set(null);
    this.formTitle.set('');
    this.formGenre.set('');
    this.formDuration.set(null);
    this.formAlbumId.set(null);
  }

  startCreate(): void {
    this.resetForm();
  }

  startEdit(song: Song): void {
    this.editingSongId.set(song.songId);
    this.formTitle.set(song.title);
    this.formGenre.set(song.genre);
    this.formDuration.set(song.duration);
    this.formAlbumId.set(song.albumId);
  }

  submitForm(): void {
    const title = this.formTitle();
    const genre = this.formGenre();
    const duration = this.formDuration();
    const albumId = this.formAlbumId();

    if (!title || !genre || !duration || !albumId) {
      this.error.set('Please fill in all fields.');
      return;
    }

    this.loading.set(true);
    this.error.set(null);

    const payload = { title, genre, duration, albumId };
    const id = this.editingSongId();

    if (id === null) {
      this.http.post<Song>(`${API_BASE_URL}/Songs`, payload).subscribe({
        next: (created) => {
          this.songs.update((current) => [...current, created]);
          this.resetForm();
          this.loading.set(false);
        },
        error: (err) => {
          console.error(err);
          this.error.set('Failed to create song.');
          this.loading.set(false);
        }
      });
    } else {
      this.http.put(`${API_BASE_URL}/Songs/${id}`, payload, { responseType: 'text' }).subscribe({
        next: () => {
          this.songs.update((current) =>
            current.map((s) => (s.songId === id ? { ...s, ...payload } as Song : s))
          );
          this.resetForm();
          this.loading.set(false);
        },
        error: (err) => {
          console.error(err);
          this.error.set('Failed to update song.');
          this.loading.set(false);
        }
      });
    }
  }

  deleteSong(song: Song): void {
    if (!confirm(`Delete song "${song.title}"?`)) {
      return;
    }

    this.loading.set(true);
    this.error.set(null);

    this.http.delete(`${API_BASE_URL}/Songs/${song.songId}`, { responseType: 'text' }).subscribe({
      next: () => {
        this.songs.update((current) => current.filter((s) => s.songId !== song.songId));
        this.loading.set(false);
      },
      error: (err) => {
        console.error(err);
        this.error.set('Failed to delete song.');
        this.loading.set(false);
      }
    });
  }
}
