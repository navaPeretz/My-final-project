using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dal;
using Microsoft.EntityFrameworkCore;

namespace Dal
{
    public interface IContaxt
    {
        //טיולים
        public DbSet<Trip> Trips { get; set; }
        //הזמנות
        public DbSet<Invention> Inventions { get; set; }
        //סוגי טיול
        public DbSet<TypeTrip> TypeTrips { get; set; }
        //משתמשים
        public DbSet<User> Users { get; set; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default(CancellationToken));

    }
}
