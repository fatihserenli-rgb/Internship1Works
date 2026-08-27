using DataAccessLayer.Abstract;
using DataAccessLayer.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Concrete
{
    public class GenericRepository<T> : IGenericDal<T> where T : class
    {
        public void Insert(T entity)
        {
            using (var context = new ProjectContext())
            {
                context.Add(entity); // Gelen entity Product ise Product, Category ise Category ekler.
                context.SaveChanges();
            }
        }

        public void Delete(T entity)
        {
            using (var context = new ProjectContext())
            {
                context.Remove(entity);
                context.SaveChanges();
            }
        }

        public void Update(T entity)
        {
            using (var context = new ProjectContext())
            {
                context.Update(entity);
                context.SaveChanges();
            }
        }

        public List<T> GetAll()
        {
            using (var context = new ProjectContext())
            {
                return context.Set<T>().ToList();
            }
        }

        public List<T> GetList(Expression<Func<T, bool>> filter = null)
        {
            using (var context = new ProjectContext())
            {
                if (filter == null)
                {
                    return context.Set<T>().ToList();
                }

                return context.Set<T>().Where(filter).ToList();
            }
        }//List<Movie> longMovies = dal.GetList(x => x.Duration > 120);

        public T? GetById(int id)
        {
            using (var context = new ProjectContext())
            {
                return context.Set<T>().Find(id);
            }
        }
        public T? Get(Expression<Func<T, bool>> filter)
        {
            using (var context = new ProjectContext())
            {
                return context.Set<T>().SingleOrDefault(filter);
            }
        }//Movie? movie = dal.Get(x => x.MovieName == "John Wick");

        public List<T> GetAllOrdered<TKey>(Expression<Func<T, TKey>> keySelector, bool ascending = true)
        {
            using (var context = new ProjectContext())
            {
                return ascending
                    ? context.Set<T>().OrderBy(keySelector).ToList()
                    : context.Set<T>().OrderByDescending(keySelector).ToList();
            }
        }//var moviesByDuration = dal.GetAllOrdered(x => x.Duration);

        
        // TReturn: Seçtiğimiz alanların oluşturduğu yeni nesne veya tip
        public List<TReturn> Select<TReturn>(Expression<Func<T, TReturn>> selector)
        {
            using (var context = new ProjectContext())
            {
                return context.Set<T>().Select(selector).ToList();
            }
        }// Kullanımı (Sadece film isimlerini string listesi olarak çeker):
        //List<string> movieNames = dal.Select(x => x.MovieName);

    }
}
