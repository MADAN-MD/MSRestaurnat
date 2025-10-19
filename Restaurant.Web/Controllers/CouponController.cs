using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Restaurant.Web.Models;
using Restaurant.Web.Service.IService;

namespace Restaurant.Web.Controllers
{
    public class CouponController : Controller
    {
        private readonly ICouponService _couponService;
        public CouponController(ICouponService couponService)
        {
            _couponService = couponService;
        }
        public async Task<IActionResult> Index()
        {
            ResponseDto? response = await _couponService.GetAllCouponsAsync();
            List<CouponDto> list = new List<CouponDto>();
            if (response.IsSuccess && response.Result != null)
            {
                list = JsonConvert.DeserializeObject<List<CouponDto>>(Convert.ToString(response.Result));
            }
            else
            {
                TempData["error"] = response?.Message;
            }
            return View(list);
        }

        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CouponDto model)
        {
            if (ModelState.IsValid)
            {
                TempData["success"] = "Coupon Created sccessfully!";

                await _couponService.CreateCouponAsync(model);
            }
            else
            {
                TempData["error"] = "Not created";
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(CouponDto model)
        {
            if (ModelState.IsValid)
            {
                TempData["success"] = "Coupon deleted!";

                await _couponService.UpdateCouponAsync(model);
            }
            
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var coupon = await _couponService.GetCouponByIdAsync(id);
            if (coupon != null)
            {
                TempData["success"] = "Coupon deleted!";
                await _couponService.DeleteCouponAsync(id);
            }
            else
            {
                TempData["error"] = coupon?.Message;
            }
            return RedirectToAction("Index");
        }
    }
}
