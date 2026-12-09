# Volleyball Club

Final project for 3EHIF at HTL Spengergasse: a web app for a volleyball club ("VC Wien"). Players see trainings and matches, book private lessons with a trainer and buy club merch. Trainers get a discount in the shop, and admins manage everything.

![Dashboard](docs/screenshots/dashboard.png)

![Schedule](docs/screenshots/schedule.png)

| Folder | What's in it |
|---|---|
| [`backend/`](backend) | REST API: C# / ASP.NET Core 9, Entity Framework Core with SQLite, JWT login |
| [`frontend/`](frontend) | Angular 21 app with Angular Material (dark theme) |
| [`docs/`](docs) | [project plan](docs/project-plan.md) (use cases, tables, endpoints) and [notes on frontend fixes](docs/frontend-fixes.md) |

## Features

- **Login and register**, passwords hashed with BCrypt, JWT for every request after that
- **Dashboard** with this week's trainings, matches and your lessons
- **Schedule**: weekly timetable (Mon–Sun), like WebUntis
- **Lessons**: book or cancel a private lesson with a trainer
- **Shop** with cart and **orders** page
- **Admin panel**: add and delete trainings and matches

| Shop | Admin panel |
|---|---|
| ![Shop](docs/screenshots/shop.png) | ![Admin](docs/screenshots/admin.png) |

## Run it

You need the [.NET 9 SDK](https://dotnet.microsoft.com/download) and [Node.js](https://nodejs.org).

**1. Backend** (runs on http://localhost:5098)

```
cd backend/VolleyballClub.Api
dotnet run
```

On the first start it creates `test.db` and fills it with test data.

**2. Frontend** (in a second terminal, runs on http://localhost:4200)

```
cd frontend
npm install
npm start
```

Then open http://localhost:4200 and log in with one of the test accounts (all made up):

| User | Password | Role |
|---|---|---|
| admin | admin123 | Admin |
| annika | annika123 | Trainer |
| nora | nora123 | Player |

## Data model

`User` is the base class, and `Player`, `Trainer` and `Admin` inherit from it. Besides that there are `Profiles` (1:1 with users), `Trainings`, `Matches`, `PrivateLessons`, `Products`, `Orders` and `OrderItems`.

## API

| Route | What it does | Who |
|---|---|---|
| `POST /auth/register`, `POST /auth/login` | Sign up as a player, log in (with username or email) and get a JWT | everyone |
| `/matches`, `/products` | List matches and products | everyone; changes only by admins |
| `/trainings` | Trainings with their trainer | list: everyone; create/edit: trainers and admins |
| `/lessons` | Book and cancel private lessons | logged in (admins see all) |
| `/orders` | Place orders and see your own | logged in (admins see all) |
| `/players`, `/trainers` | Manage users | admins |
| `/profiles` | Phone and address for a user | logged in |

Example requests are in `backend/VolleyballClub.Api/VolleyballClub.Api.http` (opens in Rider or VS Code).
