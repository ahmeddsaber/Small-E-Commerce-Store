using Microsoft.EntityFrameworkCore;
using SmallE_CommerceStore.Application;
using SmallE_CommerceStore.Models;
using System.Linq.Expressions;

namespace SmallE_CommerceStore.Infrastructure
{
    public class GenericRepoistory<TEntity, TID> : IGenericRepoistory<TEntity, TID>
        where TEntity : BaseEntity<TID>
    {
        private readonly DbContext _dbContext;
        private readonly DbSet<TEntity> _dbSet;

        public GenericRepoistory(DbContext dbContext)
        {
            _dbContext = dbContext;
            _dbSet = _dbContext.Set<TEntity>();
        }

        public void Create(TEntity entity)
        {
            _dbSet.Add(entity);
        }

        public void Update(TEntity entity)
        {
            _dbSet.Update(entity);
        }

        public void Delete(TEntity entity)
        {
            _dbSet.Remove(entity);
        }

        public void DeleteAll()
        {
            _dbSet.RemoveRange(_dbSet);
        }

        public void DeleteById(TID id)
        {
            var entity = _dbSet.Find(id);
            if (entity != null)
                _dbSet.Remove(entity);
        }

        public IQueryable<TEntity> Get(Expression<Func<TEntity, bool>>? filter = null,
                                       Expression<Func<TEntity, object>>[]? includeProps = null,
                                       bool tracked = true)
        {
            IQueryable<TEntity> query = _dbSet;

            if (!tracked)
                query = query.AsNoTracking();

            if (filter != null)
                query = query.Where(filter);

            if (includeProps != null)
            {
                foreach (var includeProp in includeProps)
                {
                    query = query.Include(includeProp);
                }
            }

            return query;
        }

        public TEntity? GetById(TID id)
        {
            return _dbSet.Find(id);
        }

        public TEntity? GetItem(Expression<Func<TEntity, bool>>? filter = null,
                                Expression<Func<TEntity, object>>[]? includeProps = null,
                                bool tracked = true)
        {
            return Get(filter, includeProps, tracked).FirstOrDefault();
        }

       
    }
}
