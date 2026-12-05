using E_Commerce.Domain.Common;
using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Data;
using E_Commerce.Infrastructure.Specifications;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Repositories
{
    public class GenericRepository<TEntity, TKey>(StoreDbContext _dbContext) : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default) =>
           await _dbContext.Set<TEntity>().ToListAsync(ct);

        public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default) =>
            await _dbContext.Set<TEntity>().FirstOrDefaultAsync(ct);
        public void Add(TEntity entity) =>
            _dbContext.Set<TEntity>().Add(entity);

        public void Delete(TEntity entity) =>
            _dbContext.Set<TEntity>().Remove(entity);

        public void Update(TEntity entity)=> 
            _dbContext.Set<TEntity>().Update(entity);

        public async Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> spec, CancellationToken ct = default)
        {
            var query = SpecificationEvaluator.CreateQuery<TEntity, TKey>(_dbContext.Set<TEntity>(), spec, ct);
            return await query.ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, TKey> spec, CancellationToken ct = default)
            {
                var query = SpecificationEvaluator.CreateQuery<TEntity, TKey>(_dbContext.Set<TEntity>(), spec, ct);
                return await query.FirstOrDefaultAsync();
            }
        public Task<int> CountAsync(ISpecifications<TEntity, TKey> spec, CancellationToken ct = default)
        {
            var query = SpecificationEvaluator.CreateQuery(_dbContext.Set<TEntity>(), spec).CountAsync(ct);
            return query;
        }

    }
    }

