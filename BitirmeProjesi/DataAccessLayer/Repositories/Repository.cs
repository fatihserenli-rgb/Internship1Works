using DataAccessLayer.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Teknoroma.DataAccess;

namespace DataAccessLayer.Repositories
{
    public class Repository<T> where T : BaseEntity
    {

        protected readonly TeknoromaContext _context = new TeknoromaContext();
        public readonly DbSet<T> _dbSet;

        public Repository()
        {
            _dbSet = _context.Set<T>();
        }

        public void Add(T entity)
        {
            _dbSet.Add(entity);
            _context.SaveChanges();
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
            _context.SaveChanges();
        }

        public void Delete(T entity)
        {
            entity.IsActive = false;
            _dbSet.Update(entity);
            _context.SaveChanges();
        }

        public T? Get(Expression<Func<T, bool>> filter,Func<IQueryable<T>, IQueryable<T>>? include = null)
        {
            IQueryable<T> query = _dbSet;

            if (include != null)
            {
                query = include(query);
            }

            return query.SingleOrDefault(filter);
        }/*örnek Kullanım:
           var userRepository = new Repository<User>();
           var user = userRepository.Get(
                filter: u => u.Id == 1,
                include: query => query
                            .Include(x => x.Role)
                                .ThenInclude(r => r.RolePermissions)
                                    .ThenInclude(rp => rp.Permission)
            );
        */

        public IEnumerable<T> GetAll(Expression<Func<T, bool>> filter = null,Func<IQueryable<T>, IQueryable<T>>? include = null)
        {
            IQueryable<T> query = _dbSet;

            if (include != null)
            {
                query = include(query);
            }

            if (filter != null)
            {
                query = query.Where(filter);
            }

            return query.ToList();
        }

        public IEnumerable<TResult> GetSelected<TResult>(Expression<Func<T, TResult>> selector,Expression<Func<T, bool>> filter = null)
        {
            IQueryable<T> query = _dbSet;
            if (filter != null)
            {
                query = query.Where(filter);
            }
            return query.Select(selector).ToList();
        }/*
          Kullanım Şekli:
                var productRepository = new Repository<Product>();
                var selectedProducts = productRepository.GetSelected(
                    selector: p => new { p.Id, p.Name }, // Sadece bu kolonlar SELECT edilecek
                    filter: p => p.Price > 100           // WHERE şartı (opsiyonel)
                );

                foreach (var item in selectedProducts)
                {
                    Console.WriteLine($"ID: {item.Id}, Name: {item.Name}");
                }
          */
    }
}