using ClubEventApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ClubEventApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Club> Clubs => Set<Club>();
} 