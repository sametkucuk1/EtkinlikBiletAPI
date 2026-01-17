using EtkinlikBiletAPI.Core.Interfaces;

namespace EtkinlikBiletAPI.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }
        public void Commit() => _context.SaveChanges();
        
        public async Task CommitAsync() => await _context.SaveChangesAsync();

        public void Dispose() => _context.Dispose();
    }

}