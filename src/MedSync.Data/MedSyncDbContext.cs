using Microsoft.EntityFrameworkCore;

namespace MedSync.Data
{
    public class MedSyncDbContext : DbContext
    {
        public MedSyncDbContext(DbContextOptions<MedSyncDbContext> options) : base(options) { }
        // Define DbSets for Patients, Appointments, Records, Billing
    }
}
