import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', redirectTo: 'songs', pathMatch: 'full' },
  {
    path: 'songs',
    loadComponent: () => import('./songs.component').then(m => m.SongsComponent)
  },
  {
    path: 'albums',
    loadComponent: () => import('./albums.component').then(m => m.AlbumsComponent)
  },
  {
    path: 'authors',
    loadComponent: () => import('./authors.component').then(m => m.AuthorsComponent)
  },
  {
    path: 'musicians',
    loadComponent: () => import('./musicians.component').then(m => m.MusiciansComponent)
  },
  {
    path: 'playlists',
    loadComponent: () => import('./playlists.component').then(m => m.PlaylistsComponent)
  }
];
