using EtkinlikBiletAPI.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace EtkinlikBiletAPI.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Event> Events { get; set; }
    }
}