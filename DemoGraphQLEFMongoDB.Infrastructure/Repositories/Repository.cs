using DemoGraphQLEFMongoDB.Domain.Interfaces;
using DemoGraphQLEFMongoDB.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DemoGraphQLEFMongoDB.Infrastructure.Repositories
{
    public class Repository<TEntity>(DemoGraphqlDbContext dbContext) : IRepository<TEntity> where TEntity : class
    {
        protected readonly DemoGraphqlDbContext _dbContext = dbContext;
        protected readonly DbSet<TEntity> _dbSet = dbContext.Set<TEntity>();

        public IQueryable<TEntity> GetAllAsQueryable()
        {
            return _dbSet.AsNoTracking().AsQueryable();
        }

        public async Task<TEntity?> GetByIdAsync(object id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<TEntity> AddAsync(TEntity entity)
        {
            await _dbSet.AddAsync(entity);           
            await _dbContext.SaveChangesAsync();
            return entity;
        }

        public Task UpdateAsync(TEntity entity)
        {
            _dbSet.Attach(entity);
            _dbContext.Entry(entity).State = EntityState.Modified;
            _dbContext.SaveChangesAsync();
            return Task.CompletedTask;
        }

        public Task DeleteAsync(TEntity entity)
        {
            _dbSet.Remove(entity);
            _dbContext.SaveChangesAsync();
            return Task.CompletedTask;
        }
    }
}
