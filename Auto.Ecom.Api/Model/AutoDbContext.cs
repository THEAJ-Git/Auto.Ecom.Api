using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto.Ecom.Api.Model
{
    public class AutoDbContext : DbContext
    {
        public AutoDbContext(DbContextOptions<AutoDbContext> options) : base(options)
        {
        }

        public DbSet<categoryMaster> CategoryMasters { get; set; }
        public DbSet<childCategoryMaster> ChildCategoryMasters { get; set; }
        public DbSet<cartMaster> CartMasters { get; set; }
        public DbSet<orderMaster> OrderMasters { get; set; }
        public DbSet<customerMaster> customerMasters{ get; set; }
        public DbSet<orderDetails> orderDetails { get; set; }
        public DbSet<productMaster> productMaster { get; set; }
    }
}
