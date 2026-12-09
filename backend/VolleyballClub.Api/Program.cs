using System.Security.Claims;
using System.Text;
using _3EHIF_FinalProject;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

var jwtSecret = builder.Configuration["Jwt:Secret"] ?? "supersecret_dev_key_min32chars!!";
var jwtIssuer  = builder.Configuration["Jwt:Issuer"]  ?? "3EHIF";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer           = true,
            ValidateAudience         = true,
            ValidateLifetime         = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer              = jwtIssuer,
            ValidAudience            = jwtIssuer,
            IssuerSigningKey         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddSingleton<AuthService>();
builder.Services.AddDbContext<Context>(opt =>
    opt.UseSqlite("DataSource=test.db"));

builder.Services.AddCors(opt =>
    opt.AddDefaultPolicy(p => p
        .WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod()));

// FIX 1: Prevents 500 errors on /orders and /lessons caused by circular references
// (e.g. Order → OrderItems → Product → OrderItems again)
builder.Services.ConfigureHttpJsonOptions(options => {
    options.SerializerOptions.ReferenceHandler =
        System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<Context>();
    db.Database.EnsureCreated();
    db.Seed();
}

Console.WriteLine("DB → " + Path.GetFullPath("test.db"));

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();


// ─── AUTH ────────────────────────────────────────────────────────────────────

var auth = app.MapGroup("/auth");

auth.MapPost("/register", (RegisterDto dto, Context db, AuthService svc) =>
{
    if (db.Users.Any(u => u.Email == dto.Email || u.Username == dto.Username))
        return Results.BadRequest("Username or email already in use.");

    var player = new Player(dto.Username, dto.Email, svc.HashPassword(dto.Password));
    db.Players.Add(player);
    db.SaveChanges();
    return Results.Ok(new { player.Id, player.Username, player.Email, player.CreatedAt });
});

auth.MapPost("/login", (LoginDto dto, Context db, AuthService svc) =>
{
    // Accepts either username OR email in the Email field
    var user = db.Users.FirstOrDefault(u => u.Email == dto.Email || u.Username == dto.Email);
    if (user is null || !svc.VerifyPassword(dto.Password, user.PasswordHash))
        return Results.Unauthorized();

    // FIX 2: Include Role in the response so the frontend can show/hide Admin tab
    return Results.Ok(new
    {
        token    = svc.GenerateToken(user),
        user.Role,       // ← was missing before!
        user.Id,
        user.Username
    });
});


// ─── PLAYERS ─────────────────────────────────────────────────────────────────

var players = app.MapGroup("/players").RequireAuthorization();

players.MapGet("/", (Context db) =>
    db.Players.Select(p => new { p.Id, p.Username, p.Email, p.CreatedAt }).ToList()
).RequireAuthorization(p => p.RequireRole("Admin"));

players.MapGet("/{id}", (int id, Context db) =>
    db.Players.Find(id) is Player p
        ? Results.Ok(new { p.Id, p.Username, p.Email })
        : Results.NotFound());

players.MapPut("/{id}", (int id, UpdateUserDto dto, Context db, HttpContext http) =>
{
    var callerId = int.Parse(http.User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    var role     = http.User.FindFirst(ClaimTypes.Role)!.Value;
    if (callerId != id && role != "Admin") return Results.Forbid();

    var p = db.Players.Find(id);
    if (p is null) return Results.NotFound();
    if (!string.IsNullOrEmpty(dto.Username)) p.Username = dto.Username;
    if (!string.IsNullOrEmpty(dto.Email))    p.Email    = dto.Email;
    db.SaveChanges();
    return Results.Ok(p);
});

players.MapDelete("/{id}", (int id, Context db) =>
{
    var p = db.Players.Find(id);
    if (p is null) return Results.NotFound();
    db.Players.Remove(p);
    db.SaveChanges();
    return Results.NoContent();
}).RequireAuthorization(p => p.RequireRole("Admin"));


// ─── TRAINERS ────────────────────────────────────────────────────────────────
// FIX 3: /trainers endpoint was missing — needed for the lesson booking dropdown

var trainers = app.MapGroup("/trainers").RequireAuthorization();

trainers.MapGet("/", (Context db) =>
    db.Trainers.Select(t => new { t.Id, t.Username, t.Email, t.Discount }).ToList());

trainers.MapGet("/{id}", (int id, Context db) =>
    db.Trainers.Find(id) is Trainer t ? Results.Ok(t) : Results.NotFound());

trainers.MapPost("/", (TrainerDto dto, Context db, AuthService svc) =>
{
    if (db.Users.Any(u => u.Email == dto.Email || u.Username == dto.Username))
        return Results.BadRequest("Username or email already in use.");

    var trainer = new Trainer(dto.Username, dto.Email, svc.HashPassword(dto.Password), dto.Discount);
    db.Trainers.Add(trainer);
    db.SaveChanges();
    return Results.Ok(new { trainer.Id, trainer.Username, trainer.Email, trainer.Discount });
}).RequireAuthorization(p => p.RequireRole("Admin"));

trainers.MapPut("/{id}", (int id, UpdateTrainerDto dto, Context db) =>
{
    var t = db.Trainers.Find(id);
    if (t is null) return Results.NotFound();
    if (!string.IsNullOrEmpty(dto.Username)) t.Username = dto.Username;
    if (!string.IsNullOrEmpty(dto.Email))    t.Email    = dto.Email;
    if (dto.Discount.HasValue)               t.Discount = dto.Discount.Value;
    db.SaveChanges();
    return Results.Ok(t);
}).RequireAuthorization(p => p.RequireRole("Admin"));

trainers.MapDelete("/{id}", (int id, Context db) =>
{
    var t = db.Trainers.Find(id);
    if (t is null) return Results.NotFound();
    db.Trainers.Remove(t);
    db.SaveChanges();
    return Results.NoContent();
}).RequireAuthorization(p => p.RequireRole("Admin"));


// ─── MATCHES ─────────────────────────────────────────────────────────────────

var matches = app.MapGroup("/matches");

matches.MapGet("/", (Context db) => db.Matches.ToList());   // public — no auth needed
matches.MapGet("/{id}", (int id, Context db) =>
    db.Matches.Find(id) is Matches m ? Results.Ok(m) : Results.NotFound());

matches.MapPost("/", (MatchDto dto, Context db) =>
{
    var m = new Matches(dto.Date, dto.Opponent, dto.Location);
    db.Matches.Add(m); db.SaveChanges();
    return Results.Created($"/matches/{m.Id}", m);
}).RequireAuthorization(p => p.RequireRole("Admin"));

matches.MapPut("/{id}", (int id, MatchDto dto, Context db) =>
{
    var m = db.Matches.Find(id);
    if (m is null) return Results.NotFound();
    m.Date     = dto.Date;
    m.Opponent = dto.Opponent;
    m.Location = dto.Location;
    db.SaveChanges();
    return Results.Ok(m);
}).RequireAuthorization(p => p.RequireRole("Admin"));

matches.MapDelete("/{id}", (int id, Context db) =>
{
    var m = db.Matches.Find(id);
    if (m is null) return Results.NotFound();
    db.Matches.Remove(m); db.SaveChanges();
    return Results.NoContent();
}).RequireAuthorization(p => p.RequireRole("Admin"));


// ─── PRODUCTS ────────────────────────────────────────────────────────────────

var products = app.MapGroup("/products");

products.MapGet("/", (Context db) => db.Products.ToList());   // public
products.MapGet("/{id}", (int id, Context db) =>
    db.Products.Find(id) is Products p ? Results.Ok(p) : Results.NotFound());

products.MapPost("/", (ProductDto dto, Context db) =>
{
    var p = new Products(dto.Name, dto.Price, dto.Category, dto.Stock);
    db.Products.Add(p); db.SaveChanges();
    return Results.Created($"/products/{p.Id}", p);
}).RequireAuthorization(p => p.RequireRole("Admin"));

products.MapPut("/{id}", (int id, ProductDto dto, Context db) =>
{
    var p = db.Products.Find(id);
    if (p is null) return Results.NotFound();
    p.Name     = dto.Name;
    p.Price    = dto.Price;
    p.Category = dto.Category;
    p.Stock    = dto.Stock;
    db.SaveChanges();
    return Results.Ok(p);
}).RequireAuthorization(p => p.RequireRole("Admin"));

products.MapDelete("/{id}", (int id, Context db) =>
{
    var p = db.Products.Find(id);
    if (p is null) return Results.NotFound();
    db.Products.Remove(p); db.SaveChanges();
    return Results.NoContent();
}).RequireAuthorization(p => p.RequireRole("Admin"));


// ─── ORDERS ──────────────────────────────────────────────────────────────────

var orders = app.MapGroup("/orders").RequireAuthorization();

orders.MapGet("/", (Context db, HttpContext ctx) =>
{
    var userId = int.Parse(ctx.User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    var role   = ctx.User.FindFirst(ClaimTypes.Role)?.Value;

    var query = db.Orders
        .Include(o => o.Items)
        .ThenInclude(i => i.Product)
        .AsQueryable();

    if (role != "Admin")
        query = query.Where(o => o.UserId == userId);

    return query
        .OrderByDescending(o => o.CreatedAt)
        .Select(o => new {
            o.Id,
            o.TotalPrice,
            o.CreatedAt,
            Items = o.Items.Select(i => new {
                i.Quantity,
                ProductName = i.Product.Name
            })
        })
        .ToList();
});

orders.MapGet("/{id}", (int id, Context db, HttpContext http) =>
{
    var o = db.Orders
        .Include(o => o.Items).ThenInclude(i => i.Product)
        .FirstOrDefault(o => o.Id == id);
    if (o is null) return Results.NotFound();
    var callerId = int.Parse(http.User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    var role     = http.User.FindFirst(ClaimTypes.Role)!.Value;
    if (o.UserId != callerId && role != "Admin") return Results.Forbid();
    return Results.Ok(new
    {
        o.Id, o.UserId, o.TotalPrice, o.Date,
        Items = o.Items.Select(i => new { i.Id, i.Quantity, i.ProductId, ProductName = i.Product.Name })
    });
});

orders.MapPost("/", (OrderDto dto, Context db, HttpContext http) =>
{
    var callerId = int.Parse(http.User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    var player   = db.Players.Find(callerId);
    if (player is null) return Results.BadRequest("Player not found.");

    var order = new Orders(player, dto.TotalPrice);
    db.Orders.Add(order);
    db.SaveChanges();

    // FIX: save the actual cart items as OrderItems so they appear in the orders list
    if (dto.Items != null)
    {
        foreach (var item in dto.Items)
        {
            var product = db.Products.Find(item.ProductId);
            if (product is not null)
                db.OrderItems.Add(new OrderItems(order, product, item.Quantity));
        }
        db.SaveChanges();
    }

    return Results.Created($"/orders/{order.Id}", new { order.Id, order.UserId, order.TotalPrice, order.Date });
});

orders.MapDelete("/{id}", (int id, Context db) =>
{
    var o = db.Orders.Find(id);
    if (o is null) return Results.NotFound();
    db.Orders.Remove(o); db.SaveChanges();
    return Results.NoContent();
}).RequireAuthorization(p => p.RequireRole("Admin"));


// ─── TRAININGS ───────────────────────────────────────────────────────────────

var trainings = app.MapGroup("/trainings");

trainings.MapGet("/", (Context db) =>
    db.Trainings
        .Include(t => t.Trainer)
        .Select(t => new { t.Id, t.Date, t.Location, t.TrainerId, TrainerName = t.Trainer.Username })
        .ToList());

trainings.MapGet("/{id}", (int id, Context db) =>
{
    var t = db.Trainings.Include(t => t.Trainer).FirstOrDefault(t => t.Id == id);
    return t is null ? Results.NotFound() : Results.Ok(new
    {
        t.Id, t.Date, t.Location, t.TrainerId, TrainerName = t.Trainer.Username
    });
});

trainings.MapPost("/", (TrainingDto dto, Context db) =>
{
    var trainer = db.Trainers.Find(dto.TrainerId);
    if (trainer is null) return Results.BadRequest("Trainer not found.");
    var t = new Trainings(dto.Date, dto.Location, trainer);
    db.Trainings.Add(t); db.SaveChanges();
    return Results.Created($"/trainings/{t.Id}", new { t.Id, t.Date, t.Location, t.TrainerId });
}).RequireAuthorization(p => p.RequireRole("Admin", "Trainer"));

trainings.MapPut("/{id}", (int id, TrainingDto dto, Context db) =>
{
    var t = db.Trainings.Find(id);
    if (t is null) return Results.NotFound();
    var trainer = db.Trainers.Find(dto.TrainerId);
    if (trainer is null) return Results.BadRequest("Trainer not found.");
    t.Date      = dto.Date;
    t.Location  = dto.Location;
    t.Trainer   = trainer;
    t.TrainerId = trainer.Id;
    db.SaveChanges();
    return Results.Ok(new { t.Id, t.Date, t.Location, t.TrainerId });
}).RequireAuthorization(p => p.RequireRole("Admin", "Trainer"));

trainings.MapDelete("/{id}", (int id, Context db) =>
{
    var t = db.Trainings.Find(id);
    if (t is null) return Results.NotFound();
    db.Trainings.Remove(t); db.SaveChanges();
    return Results.NoContent();
}).RequireAuthorization(p => p.RequireRole("Admin"));


// ─── LESSONS ─────────────────────────────────────────────────────────────────

var lessons = app.MapGroup("/lessons").RequireAuthorization();

lessons.MapGet("/", GetLessons).RequireAuthorization();

IResult GetLessons(Context db, HttpContext ctx)
{
    var role = ctx.User.FindFirst(ClaimTypes.Role)?.Value ?? "Player";
    var idStr = ctx.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (idStr is null) return Results.Unauthorized();
    var id = int.Parse(idStr);

    var q = db.PrivateLessons
        .Include(l => l.User)
        .Include(l => l.Trainer)
        .AsQueryable();
    if (role != "Admin") q = q.Where(l => l.UserId == id);
    return Results.Ok(q.Select(l => new
    {
        l.Id, l.Date, l.Status, l.UserId, l.TrainerId,
        PlayerName  = l.User.Username,
        TrainerName = l.Trainer.Username
    }).ToList());
}



lessons.MapGet("/{id}", (int id, Context db) =>
{
    var l = db.PrivateLessons
        .Include(l => l.User)
        .Include(l => l.Trainer)
        .FirstOrDefault(l => l.Id == id);
    return l is null ? Results.NotFound() : Results.Ok(new
    {
        l.Id, l.Date, l.Status, l.UserId, l.TrainerId,
        PlayerName  = l.User.Username,
        TrainerName = l.Trainer.Username
    });
});

lessons.MapPost("/", (LessonDto dto, Context db, HttpContext http) =>
{
    var callerId = int.Parse(http.User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    var player   = db.Players.Find(callerId);
    var trainer  = db.Trainers.Find(dto.TrainerId);
    if (player is null || trainer is null) return Results.BadRequest("Player or Trainer not found.");
    var l = new PrivateLessons(player, trainer, dto.Date, "Pending");
    db.PrivateLessons.Add(l); db.SaveChanges();
    return Results.Created($"/lessons/{l.Id}", new { l.Id, l.Date, l.Status, l.UserId, l.TrainerId });
});

lessons.MapPut("/{id}", (int id, LessonStatusDto dto, Context db) =>
{
    var l = db.PrivateLessons.Find(id);
    if (l is null) return Results.NotFound();
    l.Status = dto.Status;
    db.SaveChanges();
    return Results.Ok(new { l.Id, l.Status });
}).RequireAuthorization(p => p.RequireRole("Admin", "Trainer"));

lessons.MapDelete("/{id}", (int id, Context db) =>
{
    var l = db.PrivateLessons.Find(id);
    if (l is null) return Results.NotFound();
    db.PrivateLessons.Remove(l); db.SaveChanges();
    return Results.NoContent();
}).RequireAuthorization(p => p.RequireRole("Admin"));


// ─── PROFILES ────────────────────────────────────────────────────────────────

var profiles = app.MapGroup("/profiles").RequireAuthorization();

profiles.MapGet("/", (Context db) =>
    db.Profiles
        .Include(p => p.User)
        .Select(p => new { p.Id, p.Phone, p.Address, p.UserId, Username = p.User.Username })
        .ToList()
).RequireAuthorization(p => p.RequireRole("Admin"));

profiles.MapGet("/{id}", (int id, Context db, HttpContext http) =>
{
    var p = db.Profiles.Include(p => p.User).FirstOrDefault(p => p.Id == id);
    if (p is null) return Results.NotFound();
    var callerId = int.Parse(http.User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    var role     = http.User.FindFirst(ClaimTypes.Role)!.Value;
    if (p.UserId != callerId && role != "Admin") return Results.Forbid();
    return Results.Ok(new { p.Id, p.Phone, p.Address, p.UserId, Username = p.User.Username });
});

profiles.MapPost("/", (ProfileDto dto, Context db, HttpContext http) =>
{
    var callerId = int.Parse(http.User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    var user = db.Users.Find(callerId);
    if (user is null) return Results.BadRequest("User not found.");
    var p = new Profiles(user, dto.Phone, dto.Address);
    db.Profiles.Add(p); db.SaveChanges();
    return Results.Created($"/profiles/{p.Id}", new { p.Id, p.Phone, p.Address, p.UserId });
});

profiles.MapPut("/{id}", (int id, ProfileDto dto, Context db, HttpContext http) =>
{
    var p = db.Profiles.Find(id);
    if (p is null) return Results.NotFound();
    var callerId = int.Parse(http.User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    var role     = http.User.FindFirst(ClaimTypes.Role)!.Value;
    if (p.UserId != callerId && role != "Admin") return Results.Forbid();
    p.Phone   = dto.Phone;
    p.Address = dto.Address;
    db.SaveChanges();
    return Results.Ok(new { p.Id, p.Phone, p.Address, p.UserId });
});

profiles.MapDelete("/{id}", (int id, Context db) =>
{
    var p = db.Profiles.Find(id);
    if (p is null) return Results.NotFound();
    db.Profiles.Remove(p); db.SaveChanges();
    return Results.NoContent();
}).RequireAuthorization(p => p.RequireRole("Admin"));


app.Run();


// ─── DTOs ────────────────────────────────────────────────────────────────────

record RegisterDto      (string Username, string Email, string Password);
record LoginDto         (string Email, string Password);
record UpdateUserDto    (string? Username, string? Email);
record TrainerDto       (string Username, string Email, string Password, double Discount);
record UpdateTrainerDto (string? Username, string? Email, double? Discount);
record MatchDto         (DateTime Date, string Opponent, string Location);
record ProductDto       (string Name, double Price, string Category, int Stock);
record OrderItemDto     (int ProductId, int Quantity);
record OrderDto         (double TotalPrice, List<OrderItemDto>? Items);
record TrainingDto      (DateTime Date, string Location, int TrainerId);
record LessonDto        (int TrainerId, DateTime Date);
record LessonStatusDto  (string Status);
record ProfileDto       (string Phone, string Address);