using Microsoft.EntityFrameworkCore;
using LandingPageWeb_AspNET.Entity;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Brand> Brands { get; set; }
    public DbSet<Shoe> Shoes { get; set; }
    public DbSet<ShoeVariant> ShoeVariants { get; set; }
    public DbSet<UserCart> UserCarts { get; set; }
}