namespace LiveShare.DAL
{
    using LiveShare.DAL.Entity;
    using Microsoft.EntityFrameworkCore;

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<RoomRepo> Rooms => Set<RoomRepo>();
    }

}
