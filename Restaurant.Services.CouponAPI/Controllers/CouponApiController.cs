using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Services.CouponAPI.Data;
using Restaurant.Services.CouponAPI.Models;
using Restaurant.Services.CouponAPI.Models.Dtos;

namespace Restaurant.Services.CouponAPI.Controllers
{
    [Route("api/coupon")]
    [ApiController]
    public class CouponApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ResponseDto _response;

        public CouponApiController(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
            _response = new ResponseDto();
        }

        [HttpGet]
        public ResponseDto Get()
        {
            try
            {
                IEnumerable<Coupon> coupon = _context.Coupons.ToList();

                _response.Result = _mapper.Map<IEnumerable<CouponDto>>(coupon);

            }
            catch (Exception ex)
            {

                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }

            return _response;
        }

        [HttpGet]
        [Route("{id:int}")]
        public ResponseDto Get(int id)
        {
            try
            {
                var coupon = _context.Coupons.FirstOrDefault(x => x.Id == id);
                _response.Result = _mapper.Map<CouponDto>(coupon);

            }
            catch (Exception ex)
            {

                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        [HttpGet]
        [Route("GetByCode/{code}")]
        public ResponseDto GetByCode(string code)
        {
            try
            {
                var coupon = _context.Coupons.FirstOrDefault(x => x.CouponCode == code);
                _response.Result = _mapper.Map<CouponDto>(coupon);

            }
            catch (Exception ex)
            {

                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CouponDto couponDto)
        {
            try
            {
                var coupon =  _mapper.Map<Coupon>(couponDto);
                 _context.Coupons.Add(coupon);
                 await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {

                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return Created();
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] CouponDto couponDto)
        {
            try
            {
                var entity =  _context.Coupons.Find(couponDto.Id);
                if (entity != null)
                {
                    _mapper.Map(couponDto, entity);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {

                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return Created();
        }

        [HttpDelete]
        [Route("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var entity = _context.Coupons.Find(id);
                if (entity != null)
                {
                    _context.Coupons.Remove(entity);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {

                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return Created();
        }


    }
}
