using DataAccessLayer.Context;
using DataAccessLayer.Entity;
using DataAccessLayer.Services;
using Microsoft.Identity.Client;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Service
{
    public class MovieService
    {
        public MovieService() { }

        private EFMovieServiceDal movieService = new EFMovieServiceDal();
        public List<Movie> GetAllMovies()
        {
            return movieService.GetAll();
        }
        public string AddMovie(string? MovieName, int duration, string? description)
        {
            if(string.IsNullOrWhiteSpace(MovieName))
            {
                return "Adding Failed: MovieName can't be null";
            }
            if(duration <= 0)
            {
                return "Adding Failed: Duration must be > 0";
            }

            description ??= string.Empty;

            Movie? Exist = movieService.GetMovieByName(MovieName);
            if (Exist != null) {
                if (Exist.Duration == duration && (Exist.Description ?? "") == description) 
                {
                    return "Addind Failed: A movie with this properties is already exists!";
                }
            }
            try
            {
                Movie movie = new Movie
                {
                    MovieName = MovieName,
                    Duration = duration,
                    Description = description
                };

                movieService.Insert(movie);
                return "Movie Added.";
            }
            catch (Exception ex)
            {
                return "Adding Failed: " + ex.Message;
            }
        }

        public string DeleteMovie(int id)
        {
            try
            {
                Movie? movie = movieService.GetById(id);
                if (movie == null) return $"{id}'sine sahip bir film bulunamadı.";
                movieService.Delete(movie);
                return "Movie Deleted.";
            }
            catch (Exception ex) {
                return ex.Message;
            }
        }

        public string UpdateMovie(int id, string name, int duration, string description)
        {
            Movie? movie = movieService.GetById(id);
            if (movie == null) return $"Update Failed: {id}'sine sahip bir film bulunamadı!";
            if (duration <= 0) return "Update Failed: Duration must be >= 0!";
            if (string.IsNullOrWhiteSpace(name)) return "Adding Failed: MovieName can't be null";

            try
            {
                movie.MovieName = name;
                movie.Duration = duration;
                movie.Description = description;
                movieService.Update(movie);
                return "Movie Updated.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public List<Movie> WatchBeforeDie()
        {
            List<Movie> result = new List<Movie>();
            Movie m = movieService.GetMovieByName("green book");
            if (m != null) result.Add(m);

            m = movieService.GetMovieByName("The Hateful Eight");
            if (m != null) result.Add(m);

            m = movieService.GetMovieByName("The Shawshank Redemption");
            if (m != null) result.Add(m);

            m = movieService.GetMovieByName("Whiplash");
            if (m != null) result.Add(m);

            m = movieService.GetMovieByName("Forrest Gump");
            if (m != null) result.Add(m);

            m = movieService.GetMovieByName("Fight Club");
            if (m != null) result.Add(m);

            m = movieService.GetMovieByName("John Wick 1");
            if (m != null) result.Add(m);

            m = movieService.GetMovieByName("The Departed");
            if (m != null) result.Add(m);

            m = movieService.GetMovieByName("American History X");
            if (m != null) result.Add(m);

            return result;
        }

        public List<Movie> MyTopFive()
        {
            List<Movie> result = new List<Movie>();
            Movie m = movieService.GetMovieByName("green book");
            if(m != null) result.Add(m);

            m = movieService.GetMovieByName("The Hateful Eight");
            if (m != null) result.Add(m);

            m = movieService.GetMovieByName("The Shawshank Redemption");
            if (m != null) result.Add(m);

            m = movieService.GetMovieByName("Whiplash");
            if (m != null) result.Add(m);

            m = movieService.GetMovieByName("Forrest Gump");
            if (m != null) result.Add(m);

            return result;
        }

        public List<Movie> SerialMovies()
        {
            return movieService.SearchMovieByName("John Wick");
        }

        public List<Category> GetAllCategories()
        {
            CategoryService categoriesService = new CategoryService();
            return categoriesService.GetAllCategories();
        }

        public List<Movie> ListByCategory(int CategoryId)
        {
            return movieService.ListByCategory(CategoryId);
        }

        public List<Movie> ListByCategory(string CategoryName)
        {
            return movieService.ListByCategory(CategoryName);
        }

        public List<Movie> SearchMovieByName(string Name)
        {
            return movieService.SearchMovieByName(Name);
        }
    }
}
