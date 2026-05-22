using gymmangemen.dal.reposutore.internal_interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebApplication3.DbContexts;
using WebApplication3.Migrations;
using WebApplication3.Models;

namespace gymmangemen.dal.reposutore.internal_class
{
    public class planrepositer : IPlanRepository

    {
        private readonly GymDbContext context;
        public planrepositer(GymDbContext context)
        {
            this.context = context;


        }


        public async Task<int> addasync(plan plan, CancellationToken ct = default)
        {
           context.Plans.Add(plan);
            return await context.SaveChangesAsync(ct);  
        }

        public async Task<int> deleteasync(plan plan, CancellationToken ct = default)
        {
           
            context.Plans.Remove(plan);
                   return await context.SaveChangesAsync(ct);
        }

        public async Task<IEnumerable<plan>> getallasync(bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<plan> quer = (IQueryable<plan>)(tracking ? context.Plans : context.Plans.AsNoTracking());
            return await quer.ToListAsync(ct);
        }

        public async Task<plan?> getbyidasync(int id, CancellationToken ct = default)
        {
           return await context.Plans.FindAsync(id , ct);
        }

        public async Task<int> updateasync(plan plan, CancellationToken ct = default)
        {
            context.Plans.Update(plan);
            return await context.SaveChangesAsync(ct);
        }
    }
}
