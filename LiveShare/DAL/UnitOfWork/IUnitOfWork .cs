using LiveShare.DAL.Entity;
using LiveShare.DAL.Repository;

namespace LiveShare.DAL.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        public IRepository<RoomRepo> RoomRepo { get; }
        Task<int> SaveChangesAsync();
    }
}
