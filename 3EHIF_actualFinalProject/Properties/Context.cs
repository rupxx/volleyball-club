using _3EHIF_FinalProject;
using Microsoft.EntityFrameworkCore;

public partial class Context : DbContext
{
    public Context() { }
    public Context(DbContextOptions<Context> options) : base(options) { }

    public DbSet<User>           Users          { get; set; }
    public DbSet<Player>         Players        { get; set; }
    public DbSet<Trainer>        Trainers       { get; set; }
    public DbSet<Admin>          Admins         { get; set; }
    public DbSet<Matches>        Matches        { get; set; }
    public DbSet<OrderItems>     OrderItems     { get; set; }
    public DbSet<Orders>         Orders         { get; set; }
    public DbSet<PrivateLessons> PrivateLessons { get; set; }
    public DbSet<Products>       Products       { get; set; }
    public DbSet<Profiles>       Profiles       { get; set; }
    public DbSet<Trainings>      Trainings      { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlite("DataSource=test.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasDiscriminator<string>("Role")
            .HasValue<Player>("Player")
            .HasValue<Trainer>("Trainer")
            .HasValue<Admin>("Admin");

        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();

        modelBuilder.Entity<Profiles>()
            .HasOne(p => p.User).WithMany().HasForeignKey(p => p.UserId);

        modelBuilder.Entity<Orders>()
            .HasOne(o => o.User).WithMany().HasForeignKey(o => o.UserId);

        modelBuilder.Entity<OrderItems>()
            .HasOne(oi => oi.Order).WithMany(o => o.Items).HasForeignKey(oi => oi.OrderId);
        modelBuilder.Entity<OrderItems>()
            .HasOne(oi => oi.Product).WithMany().HasForeignKey(oi => oi.ProductId);

        modelBuilder.Entity<PrivateLessons>()
            .HasOne(pl => pl.User).WithMany().HasForeignKey(pl => pl.UserId);
        modelBuilder.Entity<PrivateLessons>()
            .HasOne(pl => pl.Trainer).WithMany().HasForeignKey(pl => pl.TrainerId);

        modelBuilder.Entity<Trainings>()
            .HasOne(t => t.Trainer).WithMany().HasForeignKey(t => t.TrainerId);

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

    public void Seed()
    {
        if (Users.Any()) return;

        var auth = new AuthService(new ConfigurationBuilder().Build());

        var admin    = new Admin  ("admin",  "admin@club.at",  auth.HashPassword("admin123"));
        // FIX: trainer2 was defined but never added to Users.AddRange — now both are included
        var trainer  = new Trainer("annika", "annika@club.at", auth.HashPassword("annika123"), 0.15);
        var trainer2 = new Trainer("mark",   "mark@club.at",   auth.HashPassword("mark123"),   0.10);
        var p1       = new Player ("nora",   "nora@club.at",   auth.HashPassword("nora123"));
        var p2       = new Player ("felix",  "felix@club.at",  auth.HashPassword("felix123"));
        var p3       = new Player ("pilip",  "pilip@club.at",  auth.HashPassword("pilip123"));
        Users.AddRange(admin, trainer, trainer2, p1, p2, p3);  // trainer2 was missing here!
        SaveChanges();

        Profiles.AddRange(
            new Profiles(p1, "+43 650 1111111", "Hauptstraße 1, Wien"),
            new Profiles(p2, "+43 650 2222222", "Ringstraße 10, Wien"),
            new Profiles(p3, "+43 650 3333333", "Mariahilfer Str. 5, Wien")
        );
        SaveChanges();

        Matches.AddRange(
            new Matches(new DateTime(2026, 6, 10), "SC Rapid",   "Happel-Stadion"),
            new Matches(new DateTime(2026, 6, 20), "FK Austria", "Generali-Arena"),
            new Matches(new DateTime(2026, 7, 5),  "FC Admira",  "Südstadt-Arena")
        );
        SaveChanges();

        var volleyball    = new Products("Volleyball (Indoor)",        24.99, "Equipment",   30);
        var volleyballOut = new Products("Volleyball (Beach/Outdoor)", 22.99, "Equipment",   25);
        var net           = new Products("Outdoor Volleyball Net",     89.99, "Equipment",   10);
        var netIndoor     = new Products("Indoor Volleyball Net",     129.99, "Equipment",    8);
        var kneePads      = new Products("Knee Pads",                  19.99, "Protection",  40);
        var indoorShoes   = new Products("Indoor Volleyball Shoes",    79.99, "Footwear",    20);
        var waterBottle   = new Products("Club Water Bottle (750ml)",   9.99, "Accessories", 60);
        var shirt         = new Products("VC Wien Jersey",             34.99, "Clothing",    50);
        var shorts        = new Products("VC Wien Shorts",             24.99, "Clothing",    35);
        var bag           = new Products("Sports Bag",                 49.99, "Equipment",   20);
        Products.AddRange(volleyball, volleyballOut, net, netIndoor, kneePads, indoorShoes, waterBottle, shirt, shorts, bag);
        SaveChanges();

        var order1 = new Orders(p1, 104.98);
        var order2 = new Orders(p2, 34.99);
        Orders.AddRange(order1, order2);
        SaveChanges();

        OrderItems.AddRange(
            new OrderItems(order1, volleyball,  1),
            new OrderItems(order1, indoorShoes, 1),
            new OrderItems(order2, shirt,       1)
        );
        SaveChanges();

        var t1 = new Trainings(new DateTime(2026, 6, 11, 9, 0, 0),  "Court A", trainer);
        var t2 = new Trainings(new DateTime(2026, 6, 14, 11, 0, 0), "Court B", trainer2);
        var t3 = new Trainings(new DateTime(2026, 6, 18, 9, 0, 0),  "Court A", trainer);
        Trainings.AddRange(t1, t2, t3);
        SaveChanges();

        PrivateLessons.AddRange(
            new PrivateLessons(p1, trainer,  new DateTime(2026, 6, 12, 10, 0, 0), "Confirmed"),
            new PrivateLessons(p2, trainer2, new DateTime(2026, 6, 15, 14, 0, 0), "Pending"),
            new PrivateLessons(p3, trainer,  new DateTime(2026, 6, 19,  9, 0, 0), "Confirmed")
        );
        SaveChanges();
    }
}