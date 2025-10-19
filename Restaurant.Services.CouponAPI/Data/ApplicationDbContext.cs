using Microsoft.EntityFrameworkCore;
using Restaurant.Services.CouponAPI.Models;

namespace Restaurant.Services.CouponAPI.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options) 
        {
            
        }

        public DbSet<Coupon> Coupons { get; set; }


        //seed data into the table
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Coupon>().HasData(new List<Coupon>() {
            new Coupon {Id = 1, CouponCode = "MD110", Discount=10, MinAmmount=20, CreatedDate =DateTime.Now, UpdatedDate = DateTime.Now},
            new Coupon {Id = 2, CouponCode = "ME243", Discount=10, MinAmmount=20, CreatedDate =DateTime.Now, UpdatedDate = DateTime.Now}

            } );
        }
    }
}
