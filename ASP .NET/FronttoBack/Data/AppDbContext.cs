using Microsoft.EntityFrameworkCore;

namespace WebAppPractiece.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Models.Slider> Sliders { get; set; }
    }
}
