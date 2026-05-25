using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Confirmit.CatiSupervisor.Api
{
    public static class EntityFrameworkExtensions
    {
        public static IQueryable<TEntity> Where<TEntity>(this DbSet<TEntity> obj, System.Linq.Expressions.Expression<Func<TEntity, bool>> predicate) where TEntity : class
        {
            return Queryable.Where(obj, predicate);
        }

        public static Task<TEntity> FirstOrDefaultAsync<TEntity>(this DbSet<TEntity> obj, System.Linq.Expressions.Expression<Func<TEntity, bool>> predicate) where TEntity : class
        {
            return EntityFrameworkQueryableExtensions.FirstOrDefaultAsync(obj, predicate);
        }

        public static Task<TEntity> FirstAsync<TEntity>(this DbSet<TEntity> obj, System.Linq.Expressions.Expression<Func<TEntity, bool>> predicate) where TEntity : class
        {
            return EntityFrameworkQueryableExtensions.FirstAsync(obj, predicate);
        }

        public static Task<List<TEntity>> ToListAsync<TEntity>(this IQueryable<TEntity> obj) where TEntity : class
        {
            return EntityFrameworkQueryableExtensions.ToListAsync(obj);
        }

        public static Task<TEntity> SingleOrDefaultAsync<TEntity>(this DbSet<TEntity> obj, System.Linq.Expressions.Expression<Func<TEntity, bool>> predicate) where TEntity : class
        {
            return EntityFrameworkQueryableExtensions.SingleOrDefaultAsync(obj, predicate);
        }
    }
}