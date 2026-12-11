# Music Library - Database Project

A database course project: a music library (songs, albums, authors, musicians, playlists) with a REST API back end and an Angular front end. The database was designed and built first in MySQL/MariaDB; the .NET API was scaffolded from it with EF Core Power Tools.

## What is in the repo

```
Back/     .NET 8 Web API
  Controllers/   Songs, Albums, Authors, Musicians, Playlists (GET/POST/PUT/DELETE)
  Models/        EF Core entities + the scaffolded musiclibraryContext
  DTOs/          request/response DTOs
  SeedData/      JSON seed data for every table
  MapProfile.cs  AutoMapper mappings
  Program.cs     wiring: EF Core, AutoMapper, Swagger, CORS for the Angular dev server
Front/    Angular 21 front end
  src/app/       songs, albums, authors, musicians and playlists components
  src/app/api.config.ts   API base URL (http://localhost:5267/api)
```

The many-to-many links (songs to authors, songs to musicians, songs to playlists) are modelled as their own entities with Fluent API configuration in `Models/Configurations`.

## Tech stack

- Back end: .NET 8, ASP.NET Core Web API, Entity Framework Core 9, Pomelo MySQL provider, AutoMapper, Swagger
- Front end: Angular 21 (standalone components), TypeScript
- Database: MySQL / MariaDB

## How to run

1. Create a `musiclibrary` database in MySQL/MariaDB. The connection string is in `Back/Models/musiclibraryContext.cs`:
   `server=localhost;port=3306;database=musiclibrary;user=root` (no password) - change it to match your server.
2. Back end:
   ```
   cd Back
   dotnet restore
   dotnet run
   ```
   Swagger opens at `https://localhost:7017/swagger`. On start the app applies pending migrations and seeds the tables from `Back/SeedData` if they are empty.
3. Front end:
   ```
   cd Front
   npm install
   npm start
   ```
   Then open `http://localhost:4200`. The API allows CORS from that origin.

## Screenshots

No screenshots are included in this repository yet.
