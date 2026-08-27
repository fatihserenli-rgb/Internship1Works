using DataAccessLayer.Services;
using DataAccessLayer.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Service
{
    public class TheaterService
    {
        public TheaterService() { }

        private EFTheaterServiceDal theaterService = new EFTheaterServiceDal();

        public string AddTheater(int movieID,int SaloonID,int SessionID,int WeekID)
        {
            EFMovieServiceDal ms = new EFMovieServiceDal();
            if (ms.GetById(movieID) == null) return $"Adding Failed: A movie with {movieID} could not found!";
            EFSaloonServiceDal ss = new EFSaloonServiceDal();
            if (ss.GetById(SaloonID) == null) return $"Adding Failed: A saloon with {SaloonID} could not found!";
            EFSessionServiceDal sess = new EFSessionServiceDal();
            if(sess.GetById(SessionID) == null) return $"Adding Failed: A session with {SessionID} could not found!";
            EFWeekServiceDal ws = new EFWeekServiceDal();
            if(ws.GetById(WeekID) == null) return $"Adding Failed: A week with {WeekID} could not found!";

            try
            {
                Theater t = new Theater();
                t.SessionId = SessionID;
                t.MovieId = movieID;
                t.SaloonId = SaloonID;
                t.WeekId = WeekID;

                theaterService.Insert(t);
                return "Theater Added";
            }
            catch (Exception ex) 
            {
                return ex.Message;
            }
        }

        public string DeleteTheaters(int theaterID)
        {
            Theater? theater = theaterService.GetById(theaterID);
            if (theater == null) return $"Adding Failed: A theater with {theaterID} could not found!";

            try
            {
                theaterService.Delete(theater);
                return "Theater Deleted";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public string UpdateTheaters(int theaterID, int movieID, int saloonID, int sessionID, int weekID)
        {
            Theater? theater = theaterService.GetById(theaterID);
            if (theater == null) return $"Updating Failed: A theater with {theaterID} could not found!";

            EFMovieServiceDal ms = new EFMovieServiceDal();
            if (ms.GetById(movieID) == null) return $"Updating Failed: A movie with {movieID} could not found!";
            EFSaloonServiceDal ss = new EFSaloonServiceDal();
            if (ss.GetById(saloonID) == null) return $"Updating Failed: A saloon with {saloonID} could not found!";
            EFSessionServiceDal sess = new EFSessionServiceDal();
            if (sess.GetById(sessionID) == null) return $"Updating Failed: A session with {sessionID} could not found!";
            EFWeekServiceDal ws = new EFWeekServiceDal();
            if (ws.GetById(weekID) == null) return $"Updating Failed: A week with {weekID} could not found!";

            try
            {
                theater.MovieId = movieID;
                theater.SessionId = sessionID;
                theater.SaloonId = saloonID;
                theater.WeekId = weekID;
                theaterService.Update(theater);
                return "Theater Updated";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public List<Theater> GetAllTheaters()
        {
            return theaterService.GetAll();
        }

        public Theater TheaterDetails(int id)
        {
            return theaterService.GetTheaterDetails(id);
        }
    }
}
