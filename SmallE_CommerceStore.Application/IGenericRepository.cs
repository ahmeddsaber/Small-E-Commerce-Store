using SmallE_CommerceStore.Models;
using System.Linq.Expressions;

namespace SmallE_CommerceStore.Application
{
    public interface IGenericRepoistory<TEntity, TId> where TEntity : BaseEntity<TId>
    {
        public void DeleteAll();
        public void DeleteById(TId Id);
        public void Update(TEntity entity);
        public void Delete(TEntity entity);

        public void Create(TEntity entity);
        public IQueryable<TEntity>? Get(Expression<Func<TEntity, bool>>? filter = null, Expression<Func<TEntity, object>>[]? includeProps = null, bool tracked = true);
        public TEntity? GetById(TId id);

        public TEntity? GetItem(Expression<Func<TEntity, bool>>? filter = null, Expression<Func<TEntity, object>>[]? includeProps = null, bool tracked = true);

    }
}
