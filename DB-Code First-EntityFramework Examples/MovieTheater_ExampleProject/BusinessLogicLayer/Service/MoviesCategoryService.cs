using DataAccessLayer.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer.Services;
using DataAccessLayer.Entity;

namespace BusinessLogicLayer.Service
{
    public class MoviesCategoryService
    {
        public MoviesCategoryService() { }

        private EFMoviesCategoryServiceDal service = new EFMoviesCategoryServiceDal();

        public List<MoviesCategory> GetAllMoviesCategories()
        {
            return service.GetAll();
        }

        public string AddMoviesCategory(int movieid, int categoryid)
        {
            EFMovieServiceDal movieService = new EFMovieServiceDal();
            if (movieService.GetById(movieid) == null)
            {
                return $"Adding Failed: A movie with {movieid} could not found!";
            }
            EFCategoryServiceDal categoryService = new EFCategoryServiceDal();
            if (categoryService.GetById(categoryid) == null)
            {
                return $"Adding Failed: A category with {categoryid} could not found!";
            }

            try
            {
                MoviesCategory mc = new MoviesCategory();
                mc.MovieId = movieid;
                mc.CategoryId = categoryid;
                service.Insert(mc);
                return "MoviesCategory Added.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public string DeleteMoviesCategory(int id) {
            MoviesCategory? mc = service.GetById(id);
            if (mc == null) { 
                return $"Deleting Failed: A movie with {id} could not found!";
            }
            try
            {
                service.Delete(mc);
                return "MoviesCategory Deleted";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public string UpdateMoviesCategory(int id, int movieid, int categoryid) {
            MoviesCategory? mc = service.GetById(id);
            if (mc == null)
            {
                return $"Updating Failed: A movie with {id} could not found!";
            }
            EFMovieServiceDal movieService = new EFMovieServiceDal();
            if (movieService.GetById(movieid) == null)
            {
                return $"Updating Failed: A movie with {movieid} could not found!";
            }
            EFCategoryServiceDal categoryService = new EFCategoryServiceDal();
            if (categoryService.GetById(categoryid) == null)
            {
                return $"Updating Failed: A category with {categoryid} could not found!";
            }
            try
            {
                mc.MovieId = movieid;
                mc.CategoryId = categoryid;
                service.Update(mc);
                return "MoviesCategory Updated.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public MoviesCategory GetDetailedMoviesCategory(int id)
        {
            return service.GetDetailedMoviesCategory(id);
        }
    }
}
