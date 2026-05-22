using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebApplication3.Migrations;

namespace gymmangemen.dal.reposutore.internal_interface
{
    public interface IPlanRepository
    {
        Task<IEnumerable<plan>> getallasync(bool tracking=false,CancellationToken ct=default);
        Task<plan?> getbyidasync(int id ,CancellationToken ct=default);
            Task<int> addasync(plan plan,CancellationToken ct=default);
            Task<int> updateasync(plan plan,CancellationToken ct=default);
                Task<int> deleteasync(plan plan, CancellationToken ct=default);





    }
  
}
