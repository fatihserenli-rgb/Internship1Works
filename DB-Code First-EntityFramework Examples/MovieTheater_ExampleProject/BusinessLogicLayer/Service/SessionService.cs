using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer.Services;
using DataAccessLayer.Entity;
using System.Drawing;

namespace BusinessLogicLayer.Service
{
    public class SessionService
    {
        public SessionService() { }

        private EFSessionServiceDal sessionService = new EFSessionServiceDal();

        public List<Session> GetAllSessions()
        {
            return sessionService.GetAll();
        }

        public string AddSession(string duration)
        {
            if (string.IsNullOrWhiteSpace(duration)) return "Adding Failed: Invalid Duration!";
            if (duration.Length > 5) return "Adding Failed: Invalid Duration!";
            if (duration[0].CompareTo('0') > 9 || duration[0].CompareTo('0') < 0
                || duration[1].CompareTo('0') > 9 || duration[1].CompareTo('0') < 0)
            {
                return "Adding Failed: Invalid Duration!";
            }
            try
            {
                Session s = new Session();
                s.Duration = duration;
                sessionService.Insert(s);
                return "Sessions Added";
            }
            catch (Exception ex) {
                return ex.Message;
            }
        }

        public string DeleteSession(int id)
        {
            Session? session = sessionService.GetById(id);
            if (session == null)
            {
                return $"Deleting Failed: A Session with {id} could not found!";
            }
            try
            {
                sessionService.Delete(session);
                return "Session Deleted";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public string UpdateSession(int id, String duration)
        {

            Session? session = sessionService.GetById(id);
            if (session == null)
            {
                return $"Updating Failed: A Session with {id} could not found!";
            }

            if (string.IsNullOrWhiteSpace(duration)) return "Updating Failed: Invalid Duration!";
            if (duration.Length > 5) return "Updating Failed: Invalid Duration!";
            if (duration[0].CompareTo('0') > 9 || duration[0].CompareTo('0') < 0
                || duration[1].CompareTo('0') > 9 || duration[1].CompareTo('0') < 0)
            {
                return "Updating Failed: Invalid Duration!";
            }

            try
            {
                session.Duration = duration;
                sessionService.Update(session);
                return "Session Updated";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
