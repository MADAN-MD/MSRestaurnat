using System.ComponentModel.DataAnnotations;

namespace Restaurant.Services.CouponAPI.Models.Dtos
{
    public class CouponDto
    {
        public int Id { get; set; }

        public string CouponCode { get; set; }

        public double Discount { get; set; }
        public int MinAmmount { get; set; }
    }
}
