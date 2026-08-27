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
    public class EFMovieServiceDal : GenericRepository<Movie>
    {
        public List<Movie> ListByCategory(int CategoryId)
        {
            using (var context = new ProjectContext()) {
                List<Movie> result = new List<Movie>();
                var mc = context.MoviesCategories.Where(x => x.CategoryId == CategoryId).Include(X => X.Movie).ToList();
                
                foreach (var item in mc) {
                    result.Add(item.Movie);
                }
                return result;
            }
        }
        public List<Movie> ListByCategory(string CategoryName)
        {
            using (var context = new ProjectContext())
            {
                List<Movie> result = new List<Movie>();
                var mc = context.MoviesCategories.Where(x => x.Category.CategoryName == CategoryName).Include(x => x.Movie).ToList();

                foreach (var item in mc)
                {
                    result.Add(item.Movie);
                }
                return result;
            }
        }

        public List<Movie> SearchMovieByName(string Name)
        { 
            using (var context = new ProjectContext()) {
                var result = context.Movies.Where(x => x.MovieName.Contains(Name)).ToList();
                return result;
            }
        }

        public Movie? GetMovieByName(string Name) 
        {
            using (var context = new ProjectContext()) { 
                return context.Movies.Where(x => x.MovieName == Name).FirstOrDefault(); 
            }
        }
    }
}
