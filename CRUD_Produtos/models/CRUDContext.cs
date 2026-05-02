using Microsoft.EntityFrameworkCore;

namespace CRUDApi.Models
{
    public class CRUDContext : DbContext
    {
        public CRUDContext(DbContextOptions<CRUDContext> options)
            : base(options)
        {
        }

        public DbSet<CRUDItem> CRUDItems { get; set; } = null!;
    }
}