# Volleyball Club API

Final project for 3EHIF at HTL Spengergasse: the backend of a web app for a volleyball club. Players can see trainings and matches, book private lessons with a trainer and buy merch in the club shop. Trainers get a discount, and admins manage everything.

The full plan (use cases, database tables, REST endpoints, Angular routes) is in [`docs/project-plan.md`](docs/project-plan.md).

## Built with

- C# / ASP.NET Core 9 minimal APIs
- Entity Framework Core with SQLite (`test.db`, created on startup)
- JWT login, passwords hashed with BCrypt
- CORS is enabled for the Angular frontend on `http://localhost:4200`

## Data model

`User` is the base class, and `Player`, `Trainer` and `Admin` inherit from it. Besides that there are `Profiles` (1:1 with users), `Trainings`, `Matches`, `PrivateLessons`, `Products`, `Orders` and `OrderItems`.

## Endpoints

| Route | What it does | Who |
|---|---|---|
| `POST /auth/register`, `POST /auth/login` | Sign up as a player, log in (with username or email) and get a JWT | everyone |
| `/matches`, `/products` | List matches and products | everyone; changes only by admins |
| `/trainings` | Trainings with their trainer | list: everyone; create/edit: trainers and admins |
| `/lessons` | Book and cancel private lessons | logged in (admins see all) |
| `/orders` | Place orders and see your own | logged in (admins see all) |
| `/players`, `/trainers` | Manage users | admins |
| `/profiles` | Phone and address for a user | logged in |

## Run it

Needs the [.NET 9 SDK](https://dotnet.microsoft.com/download).

```
cd 3EHIF_actualFinalProject
dotnet run
```

The API runs on `http://localhost:5098`. On the first start it fills the database with test data. These test accounts are all made up:

| User | Password | Role |
|---|---|---|
| admin | admin123 | Admin |
| annika | annika123 | Trainer |
| nora | nora123 | Player |
