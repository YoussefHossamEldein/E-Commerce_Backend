using E_Commerce.Domain.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Contracts
{
    public interface ISpecifications<TEntity,TKey> where TEntity : BaseEntity<TKey>
    {
         ICollection<Expression<Func<TEntity,object>>> Includes { get; set; }
         Expression<Func<TEntity,bool>> Criteria { get; set; }
         Expression<Func<TEntity,object>>? OrderBy { get; set; }
         Expression<Func<TEntity,object>>? OrderByDescending { get; set; }


        int Skip { get; }
        int Take { get; }
        bool IsPaginated { get; }

    }
}
