using DataAccessLayer.Services;
using DataAccessLayer.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Service
{
    public class WeekService
    {

        public WeekService() { }

        private EFWeekServiceDal weekService = new EFWeekServiceDal();

        public List<Week> GetAllWeeks() {
            return weekService.GetAll();
        }

        public string AddWeek(string WeekName, DateTime WeekFirstDay, DateTime WeekLastDay)
        {
            try
            {
                Week w = new Week();
                w.WeekName = WeekName;
                w.WeekFirstDay = WeekFirstDay;
                w.WeekLastDay = WeekLastDay;
                weekService.Insert(w);
                return "Week Added";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public string DeleteWeek(int id)
        {
            Week? w = weekService.GetById(id);
            if(w == null)
            {
                return $"Deleting Failed: A week with id = {id} could not found";
            }
            try
            {
                weekService.Delete(w);
                return "Week Deleted.";
            }
            catch (Exception ex) 
            {
                return ex.Message;
            }
        }

        public string UpdateWeek(int id, string WeekName, DateTime WeekFirstDay, DateTime WeekLastDay)
        {
            Week? w = weekService.GetById(id);
            if (w == null)
            {
                return $"Updating Failed: A week with id = {id} could not found";
            }
            try
            {
                w.WeekName = WeekName;
                w.WeekFirstDay = WeekFirstDay;
                w.WeekLastDay = WeekLastDay;
                weekService.Update(w);
                return "Week Updated.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
