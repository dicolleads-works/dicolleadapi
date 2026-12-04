using System.Linq.Expressions;
using DicolLead.Application.Abstractions.Persistence;
using Microsoft.EntityFrameworkCore;
namespace DicolLead.Infrastructure.Persistence;

public sealed class GenericRepository<TEntity>(DicolLeadDbContext db) : IRepository<TEntity> where TEntity : class
{
    private readonly DbSet<TEntity> set = db.Set<TEntity>();
    public IQueryable<TEntity> Query(bool asNoTracking = true) => asNoTracking ? set.AsNoTracking() : set;
    public async Task<TEntity?> GetByIdAsync(object[] keys, CancellationToken ct = default) => await set.FindAsync(keys, ct);
    public async Task<List<TEntity>> ListAsync(Expression<Func<TEntity, bool>>? p = null, CancellationToken ct = default) => await (p is null ? set.AsNoTracking() : set.AsNoTracking().Where(p)).ToListAsync(ct);
    public Task AddAsync(TEntity e, CancellationToken ct = default) => set.AddAsync(e, ct).AsTask(); public void Update(TEntity e) => set.Update(e); public void Remove(TEntity e) => set.Remove(e);
}
