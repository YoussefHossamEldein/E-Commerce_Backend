using E_Commerce.Domain.Common;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Specifications
{
    public class BaseSpecifications<TEntity,TKey> : ISpecifications<TEntity, TKey> where TEntity : BaseEntity<TKey> 
    {
        public ICollection<Expression<Func<TEntity, object>>> Includes { get; set; } = [];
        public void AddInclude(Expression<Func<TEntity, object>> include)
        {
            Includes.Add(include);
        }

        public Expression<Func<TEntity, bool>> Criteria { get ; set ; }
        public BaseSpecifications(Expression<Func<TEntity, bool>> criteria)
        {
            Criteria = criteria;
        }
        public Expression<Func<TEntity, object>>? OrderBy { get ; set ; }
       public void AddOrderBy(Expression<Func<TEntity,object>> orderBy)
        {
            OrderBy = orderBy;
        }
        public Expression<Func<TEntity, object>>? OrderByDescending { get ; set; }
       public void AddOrderByDescending(Expression<Func<TEntity,object>> orderByDescending)
        {
            OrderByDescending = orderByDescending;
        }
        public int Skip { get; private set; }
        public int Take { get; private set; }

        public bool IsPaginated { get; private set; }
    

        public void ApplyPagination(int pageSize,int pageIndex)
        {
            IsPaginated = true;
            Take = pageSize;
            Skip = (pageIndex - 1) * pageSize;
        }
    }
}
