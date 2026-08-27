using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Abstract
{
    public interface IGenericDal<T> where T : class
    {
        void Insert(T entity);
        void Update(T entity);
        void Delete(T entity);
        List<T> GetAll();
        List<T> GetList(Expression<Func<T, bool>> filter = null);
        T? GetById(int id);
        List<T> GetAllOrdered<TKey>(Expression<Func<T, TKey>> keySelector, bool ascending = true);
        T? Get(Expression<Func<T, bool>> filter);

        List<TReturn> Select<TReturn>(Expression<Func<T, TReturn>> selector);
    }
}
