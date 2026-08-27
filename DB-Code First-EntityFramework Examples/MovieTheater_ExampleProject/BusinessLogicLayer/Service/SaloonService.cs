using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer.Entity;
using DataAccessLayer.Services;

namespace BusinessLogicLayer.Service
{

    public class SaloonService
    {
        public SaloonService() { }

        private EFSaloonServiceDal saloonService = new EFSaloonServiceDal();

        public List<Saloon> GetAllSaloons()
        {
            return saloonService.GetAll();
        }

        public string AddSaloon(string name, short capacity)
        {
            if (capacity <= 0) return "Adding Failed: capacity must be > 0";
            if (string.IsNullOrWhiteSpace(name)) return "Adding Failed: saloon name cant be null";

            try
            {
                Saloon saloon = new Saloon();
                saloon.Capacity = capacity;
                saloon.SaloonName = name;
                saloonService.Insert(saloon);
                return "Saloon Added";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public string DeleteSaloon(int id)
        {
            Saloon? saloon = saloonService.GetById(id);
            if (saloon == null) return $"Deleting Failed: A saloon with {id} could not found!";
            try
            {
                saloonService.Delete(saloon);
                return "Saloon Deleted";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public string UpdateSaloon(int id, string name, short capacity)
        {
            Saloon? saloon = saloonService.GetById(id);
            if (saloon == null) return $"Updating Failed: A saloon with {id} could not found!";

            if(capacity <= 0) return "Updating Failed: capacity must be > 0";

            try
            {
                saloon.SaloonName = name;
                saloon.Capacity = capacity;
                saloonService.Update(saloon);
                return "Saloon Updated.";
            }
            catch (Exception ex) {
                return ex.Message;
            }
        }
    }
}
    
