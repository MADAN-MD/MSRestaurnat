using System.ComponentModel.DataAnnotations;

namespace Restaurant.Services.CouponAPI.Models
{
    public class Coupon
    {
        public int Id { get; set; }

        [Required]
        public string CouponCode { get; set; }

        [Required]
        public double Discount { get; set; }
        public int MinAmmount { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
