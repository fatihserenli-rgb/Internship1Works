using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Abstracts
{
    public interface ICategoryDal
    {
        void Insert(Category category);
        void Delete(Category category);

        void Update(Category category);
        List<Category> GetAll();
        Category GetById(int id);
    }
}
