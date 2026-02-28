using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Perssistence.Repository
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
    {

        private readonly DbContext Context;

        public Repository(DbContext context)
        {
            Context = context;
        }

        public TEntity Get(int id)
        {
            try
            {
                return Context.Set<TEntity>().Find(id);

            }
            catch (Exception e)
            {
                throw new Exception("Find by Id Fail. Error: " + e.Message);
            }
        }
        public IEnumerable<TEntity> GetAll(int id)
        {
            try
            {
                return Context.Set<TEntity>().ToList();

            }
            catch (Exception e)
            {
                throw new Exception("Find GettAll Error " + e.Message);
            }
        }

        public IQueryable<TEntity> GetAllQueryable()
        {
            return Context.Set<TEntity>();
        }
        public List<TEntity> Find(Expression<Func<TEntity, bool>> predicate)
        {
            try
            {
                return Context.Set<TEntity>().Where(predicate).ToList();

            }
            catch (Exception e)
            {
                throw new Exception("Find Data Fail. Error: " + e.Message);

            }
        }

        public TEntity SingleOrDefault(Expression<Func<TEntity, bool>> predicate)
        {
            try
            {
                return Context.Set<TEntity>().SingleOrDefault(predicate);

            }
            catch (Exception e)
            {
                throw new Exception("Find Single Data Fail. Error: " + e.Message);

            }


        }
        public void Add(TEntity entity)
        {
            try
            {
                Context.Set<TEntity>().Add(entity);

            }
            catch (Exception e)
            {
                throw new Exception("Data Save Fail. Error: " + e.Message);

            }
        }

        public void AddRange(IEnumerable<TEntity> entities)
        {
            try
            {
                Context.Set<TEntity>().AddRange(entities);

            }
            catch (Exception e)
            {
                throw new Exception("Data List Save Fail. Error: " + e.Message);

            }
        }

        public void Remove(TEntity entity)
        {
            try
            {
                Context.Set<TEntity>().Remove(entity);

            }
            catch (Exception e)
            {
                throw new Exception("Data Delete Fail. Error: " + e.Message);

            }
        }

        public void RemoveRange(IEnumerable<TEntity> entities)
        {
            try
            {
                Context.Set<TEntity>().RemoveRange(entities);

            }
            catch (Exception e)
            {
                throw new Exception("Data List Delete Fail. Error: " + e.Message);

            }
        }

        public void Update(TEntity entity)
        {
            try
            {
                Context.Set<TEntity>().Update(entity);

            }
            catch (Exception e)
            {
                throw new Exception("Data List Update Fail. Error: " + e.Message);

            }
        }

        public void UpdateRange(IEnumerable<TEntity> entities)
        {
            try
            {
                Context.Set<TEntity>().UpdateRange(entities);

            }
            catch (Exception e)
            {
                throw new Exception("Data List UpdateRange Fail. Error: " + e.Message);

            }
        }

        public IEnumerable<TEntity> GetAll()
        {
            throw new NotImplementedException();
        }
    }
}
