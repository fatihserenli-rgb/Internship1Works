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
    public class EFTheaterServiceDal : GenericRepository<Theater>
    {
        public Theater GetTheaterDetails(int id)
        {
            using (var context = new ProjectContext())
            {
                return context.Theaters.Where(x => x.ID == id).Include(x => x.Movie).Include(x => x.Saloon).Include(x => x.Session).Include(x => x.Week).FirstOrDefault();
            }
        }
    }
}
