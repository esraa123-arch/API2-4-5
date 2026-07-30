using Ecommerce.Domin.Contracts;
using Ecommerce.Domin.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;


namespace Ecommerce.Infrastructure.Specification
{
    public static class SpecificationEvaluator
    {
        public static object Skip { get; private set; }

        public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(IQueryable<TEntity> entrypoint, ISpecification<TEntity, TKey> spec) where TEntity : BaseEntity<TKey>
        {
            //1. Entry point to the query

            var query = entrypoint;
            //2.Where
            if (spec.Criteria != null)
            {
                query = query.Where(spec.Criteria);
            }
            //3. Apply includes
            //if (spec.IncludeExpressions.Any())
            //{
            //    foreach (var expression in spec.IncludeExpressions)
            //    {
            //        query = query.Include(expression);
            //    }

            //}
            query = spec.IncludeExpressions.Aggregate(query, (current, nexExp) => current.Include(nexExp));

            //4. Apply OrderBy
            if (spec.OrderBy != null)
            {
                query = query.OrderBy(spec.OrderBy);
            }
            else if (spec.OrderByDescending != null)
            {
                query = query.OrderByDescending(spec.OrderByDescending);
            }

            //5.Pagination
            if (spec.IsPaginated)
            {
                query = query.Skip(spec.Skip).Take(spec.Take);
            }

            return query;

        }
    }
}