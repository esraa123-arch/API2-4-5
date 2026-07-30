using Ecommerce.Domin.Contracts;
using Ecommerce.Domin.Entities;
using Ecommerce.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Infrastructure.Repositories
{
    public class UnitOfWork(StoreDbContext dbcontext) : IUnitOfWork
    {
        private readonly Dictionary<string, object> repositories = [];
        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
            var TypeName = typeof(TEntity).Name;

            if (repositories.TryGetValue(TypeName, out object? value))
                return (IGenericRepository<TEntity, TKey>) value ;
            else
            {
               var repo = new GenericRepository<TEntity, TKey>(dbcontext);
                repositories[TypeName] = repo;
                return repo;
            }
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
            => await dbcontext.SaveChangesAsync(ct);
    }
}
