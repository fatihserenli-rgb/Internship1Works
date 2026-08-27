using DataAccessLayer.Concrete;
using DataAccessLayer.Context;
using DataAccessLayer.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Services
{
    public class EFMoviesCategoryServiceDal : GenericRepository<MoviesCategory>
    {
        public EFMoviesCategoryServiceDal() { }

        public MoviesCategory GetDetailedMoviesCategory(int id)
        {
            using (var context = new ProjectContext())
            {
                return context.MoviesCategories.Where(x => x.ID == id).Include(x => x.Category).Include(x => x.Movie).FirstOrDefault();
            }
        }
    }
}
