using LiveShare.DAL.Entity;
using LiveShare.DAL.Repository;

namespace LiveShare.DAL.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IRepository<RoomRepo> RoomRepo { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            RoomRepo = new Repository<RoomRepo>(_context);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }

}
