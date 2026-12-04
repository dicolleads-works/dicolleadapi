using System.Collections.Concurrent;
using DicolLead.Application.Abstractions.Persistence;
using Microsoft.EntityFrameworkCore.Storage;
namespace DicolLead.Infrastructure.Persistence;

public sealed class UnitOfWork(DicolLeadDbContext db) : IUnitOfWork { private readonly ConcurrentDictionary<Type, object> repos = new(); public IRepository<TEntity> Repository<TEntity>() where TEntity : class => (IRepository<TEntity>)repos.GetOrAdd(typeof(TEntity), _ => new GenericRepository<TEntity>(db)); public Task<int> SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct); public async Task ExecuteInTransactionAsync(Func<CancellationToken, Task> action, CancellationToken ct = default) { await using IDbContextTransaction tx = await db.Database.BeginTransactionAsync(ct); try { await action(ct); await db.SaveChangesAsync(ct); await tx.CommitAsync(ct); } catch { await tx.RollbackAsync(ct); throw; } } }
