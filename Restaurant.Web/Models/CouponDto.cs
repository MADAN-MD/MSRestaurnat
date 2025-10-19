using System.ComponentModel.DataAnnotations;

namespace Restaurant.Web.Models
{
    public class CouponDto
    {
        public int Id { get; set; }

        [Display(Name ="Coupon Code")]
        public string CouponCode { get; set; }

        public double Discount { get; set; }

        [Display(Name = "Minimum Ammount")]
        public int MinAmmount { get; set; }
    }
}
