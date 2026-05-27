using Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Core.DataAccess.EntityFramework
{
    public class EfEntityRepositoryBase<TEntity, TContext> : IEntityRepository<TEntity>
         where TEntity : class, IEntity, new()
         where TContext : DbContext, new()
    {
        public void Add(TEntity entity)
        { //IDısposable pattern implementation of c#
            using (TContext context = new TContext())//c# özel usingin işi bitince hemen garbacge collector bellekten atılır .
            {
                var addedEntity = context.Entry(entity); //Entry framewore özwell  takio eder.
                addedEntity.State = EntityState.Added;//ekle 
                context.SaveChanges();
            }
        }

        public void Add(IEntity entity)
        {
            throw new NotImplementedException();
        }

        public void Delete(TEntity entity)
        {
            using (TContext context = new TContext())//c# özel usingin işi bitince hemen garbacge collector bellekten atılır .
            {
                var DeletedEntity = context.Entry(entity); //Entry framewore özwell  takio eder.
                DeletedEntity.State = EntityState.Deleted;//ekle 
                context.SaveChanges();
            }
        }

        public void Delete(IEntity entity)
        {
            throw new NotImplementedException();
        }

        public TEntity Get(Expression<Func<TEntity, bool>> filter = null)
        {
            using (TContext context = new TContext())
            {
                return context.Set<TEntity>().SingleOrDefault(filter);

            }
        }

        public IEntity Get(Expression<Func<IEntity, bool>> filter = null)
        {
            throw new NotImplementedException();
        }

        public List<TEntity> GetAll(Expression<Func<TEntity, bool>> filter = null)
        {
            using (TContext contex = new TContext())
            {
                return filter == null ? contex.Set<TEntity>().ToList() : contex.Set<TEntity>().Where(filter).ToList();
            }
        }

        public List<IEntity> GetAll(Expression<Func<IEntity, bool>> filter = null)
        {
            throw new NotImplementedException();
        }

        public void Update(TEntity entity)
        {
            using (TContext context = new TContext())//c# özel usingin işi bitince hemen garbacge collector bellekten atılır .
            {
                var UpdatedEntity = context.Entry(entity); //Entry framewore özwell  takio eder.
                UpdatedEntity.State = EntityState.Modified;//ekle 
                context.SaveChanges();
            }
        }

        public void Update(IEntity entity)
        {
            throw new NotImplementedException();
        }
    }
}
