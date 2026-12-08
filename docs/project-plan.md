# Final Project Plan: Volleyball Club Web App

## 1. Project idea

A web application for managing a volleyball club where users can view schedules, book private lessons, and buy products.

**Actors**

- User: can register, log in, view schedule (trainings/matches), book private lessons, and buy products.
- Trainer: can view their assigned lessons and personal schedule, and gets a discount in the shop.
- Admin: can do everything, plus create/edit/delete trainings, matches, products, and manage users.

## 2. Main pages / use cases

**Public pages**

- Home page: general club information
- Register page
- Login page
- Shop preview (view products only)

**User pages**

- Dashboard: overview of upcoming trainings and matches
- Schedule page: shows personal timetable (like WebUntis)
- Private lessons page: book or cancel lessons
- Shop page: buy merch or equipment
- Orders page: view past purchases

**Trainer pages**

- Trainer dashboard: shows assigned lessons
- Schedule page: personal timetable
- Shop page: same as user but with discount

**Admin pages**

- Admin dashboard: overview of all data
- Training management: create/edit/delete trainings
- Match management: create/edit/delete matches
- Product management: create/edit/delete products
- User management: view and manage users

## 3. Domain model

**Core idea**

- User registers and logs in
- User views their schedule (trainings + matches)
- User can book private lessons with trainers
- User can buy products from the shop
- Admin manages all data (trainings, matches, products)
- Trainers see only their assigned lessons

## 4. Database tables

**1. Users**

- Id
- Username
- Email
- PasswordHash
- Role (User, Trainer, Admin)
- CreatedAt

**2. Profiles (1:1 with Users)**

- Id
- UserId (FK)
- Phone
- Address

**3. Trainings**

- Id
- Date
- Time
- Location
- TrainerId (FK)

**4. Matches**

- Id
- Date
- Opponent
- Location

**5. PrivateLessons**

- Id
- UserId (FK)
- TrainerId (FK)
- Date
- Time
- Status

**6. Products**

- Id
- Name
- Price
- Category (Merch, Equipment)
- Stock

**7. Orders**

- Id
- UserId (FK)
- TotalPrice
- Date

**8. OrderItems**

- Id
- OrderId (FK)
- ProductId (FK)
- Quantity

## 5. Relationships

**1:1 relationship**

- Users ↔ Profiles
- (one user has exactly one profile)

**1:n relationships**

- User → Orders
- User → PrivateLessons
- Trainer → Trainings
- Trainer → PrivateLessons
- Order → OrderItems

## 6. Inheritance

Use a base class:

- **User** (base class): Id, Username, Email
  - **Player** inherits from User
  - **Trainer** inherits from User, plus Discount
  - **Admin** inherits from User

## 7. Use case list

**Public use cases**

- Register account
- Log in
- View homepage
- Browse products

**User use cases**

- View schedule
- Book private lesson
- Cancel lesson
- Buy products
- View orders

**Trainer use cases**

- View assigned lessons
- View personal schedule
- Buy products with discount

**Admin use cases**

- Create training
- Edit training
- Delete training
- Create match
- Edit match
- Delete match
- Create product
- Edit product
- Delete product
- View all users and bookings
- Generate test data

## 8. REST API plan

**Authentication**

- POST /api/auth/register
- POST /api/auth/login

**Trainings**

- GET /api/trainings
- POST /api/trainings
- PUT /api/trainings/{id}
- DELETE /api/trainings/{id}

**Matches**

- GET /api/matches
- POST /api/matches
- PUT /api/matches/{id}
- DELETE /api/matches/{id}

**Private lessons**

- GET /api/lessons
- POST /api/lessons
- DELETE /api/lessons/{id}

**Products**

- GET /api/products
- POST /api/products
- PUT /api/products/{id}
- DELETE /api/products/{id}

**Orders**

- GET /api/orders
- POST /api/orders

## 9. Frontend pages in Angular

- Possible routes:
- /home
- /register
- /login
- /dashboard
- /schedule
- /lessons
- /shop
- /orders
- /admin
- /admin/trainings
- /admin/matches
- /admin/products

## 10. Test data plan

- Generate test data on the server for:
- sample users (user, trainer, admin)
- trainings and matches
- products
- example bookings and orders

## 11. CRUD operations

**Create**

- admin creates trainings, matches, products
- user books lessons
- user creates orders

**Read**

- users view schedule and products
- admin views all data

**Update**

- admin updates trainings, matches, products
- user can cancel bookings

**Delete**

- admin deletes trainings, matches, products
