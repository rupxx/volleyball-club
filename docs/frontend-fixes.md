> Notes from when the frontend got fixed up. At that time the backend wasn't in the same repo yet; now it's in `backend/`.

# What was broken & what I changed

A friend looked over the project. Summary of every fix, why it was needed, and which files changed.

---

## TL;DR

- The app is **Angular 21 (zoneless)**, but the code updated data the old "zone" way, so the UI didn't re-render until a second click. Fixed across all pages.
- The project **didn't build** — `provideAnimationsAsync()` was used but `@angular/animations` was never installed. Installed it.
- Angular Material was themed **light** on a dark app, so dropdown text was invisible / boxes clashed. Switched Material to **dark** and removed broken CSS.
- Removed the non-functional dates from the schedule.
- Hardened the 401 / auth flow (the backend itself isn't in this repo — see note).
- Fixed a couple of smaller bugs found along the way.

---

## 1. "First click does nothing, second click works" (navigation + booking)

**What was broken:** This is an Angular 21 *zoneless* app (no `zone.js`, no change-detection provider — the v21 default). But every page updated its data inside RxJS `subscribe(...)` callbacks, e.g. `this.lessons = l`. In zoneless mode that does **not** automatically trigger a re-render, so the first navigation/booking fetched the data but never showed it. The second click happened to trigger change detection, revealing data that had already arrived.

**What I changed:** After every async update, the component now tells Angular to re-render via `ChangeDetectorRef.markForCheck()`. Also made the zoneless setup explicit so it can't silently regress.

**Files:**
- `src/app/app.config.ts` — added `provideZonelessChangeDetection()`.
- `src/app/pages/lessons/lessons.ts` — `markForCheck()` after trainers load, lessons load, and booking.
- `src/app/pages/schedule/schedule.ts` — `markForCheck()` after each load.
- `src/app/pages/admin/admin.ts` — `markForCheck()` after each load and after add training/match.
- `src/app/pages/dashboard/dashboard.ts` — `markForCheck()` after the forkJoin load.
- `src/app/pages/shop/shop.ts` — `markForCheck()` after products load and order placement.
- `src/app/pages/orders/orders.ts` — `markForCheck()` after orders load.

---

## 2. The project didn't build

**What was broken:** `app.config.ts` uses `provideAnimationsAsync()`, but `@angular/animations` was never added to the project. `ng build` / `ng serve` failed to bundle with:
`Could not resolve "@angular/animations/browser"`.

**What I changed:** Installed `@angular/animations` at the same version as the rest of Angular (`21.2.16`). This adds it to `package.json` / `package-lock.json`.

---

## 3. Dropdown text invisible / fields clashing with the background

**What was broken:** The whole app uses dark backgrounds, but Angular Material was themed **light** (`color-scheme: light`). So selects/inputs rendered as light boxes with dark text — the selected trainer/day was effectively invisible, and the fields clashed with the dark page. The `.admin-page` / `.booking-page` classes in `styles.css` that were meant to fix text color were **never applied to any element**, so they did nothing (this was the "styles.css vs lessons.css clash").

**What I changed:**
- `src/material-theme.scss` — `color-scheme: light` → `dark`. Material now renders selects, inputs, and dropdown panels as dark surfaces with light text, so they blend with the page and the selected value is readable.
- `src/styles.css` — removed the dead `--field-text` / `.admin-page` / `.booking-page` hacks; kept a simple rule forcing selected/input text to the theme's light color.
- `src/app/pages/lessons/lessons.css` — removed an invalid selector (`.div.booking-card`) and now-redundant color overrides.
- `src/app/pages/admin/admin.css` — fixed a dark (invisible) text caret on the dark form fields.

---

## 4. Non-functional dates in the schedule

**What was broken:** Each schedule event showed a computed date that wasn't meaningful (and for matches the location was glued onto the date string).

**What I changed:** Stopped rendering the date. The match location is preserved; the day is already implied by which column (Mon–Sun) the event sits in.

**Files:** `src/app/pages/schedule/schedule.ts`, `src/app/pages/schedule/schedule.html`.

---

## 5. 401 Unauthorized

**Important:** the backend (`localhost:5098`) is **not** part of this repo, so this can't be fully fixed from the frontend. A 401 means the JWT isn't reaching the backend or is being rejected.

**What I changed (frontend hardening):**
- `src/app/core/services/auth.service.ts` — token reading now tolerates the common field names (`token` / `accessToken` / `jwt`) from the login response.
- `src/app/core/interceptors/auth-interceptor.ts` — on a 401, the app now clears the stale session and redirects to `/login` instead of silently showing empty pages.

**To check:** open the browser console and look at the `Login response:` log on login. Confirm what field the token is actually under. If everything still 401s, that field name (or the backend's token validation / CORS allowing the `Authorization` header) is the culprit.

---

## 6. Smaller fixes found along the way

- **Login redirect:** non-admins were sent to `home`, a route that doesn't exist (it silently bounced via the wildcard). Now everyone goes to `dashboard`. — `src/app/pages/login/login.ts`
- **Memory leaks:** the lessons & schedule pages subscribed to router events and never unsubscribed. Added `takeUntilDestroyed`. — `lessons.ts`, `schedule.ts`
- **Build warnings:** removed two unused `DatePipe` imports. — `admin.ts`, `lessons.ts`

---

## Verification

`ng build` (development) completes cleanly — no errors, no warnings. Not runtime-tested against the live backend, since that server isn't part of this project. Run with the backend up:

```bash
npm start   # ng serve, http://localhost:4200
```
