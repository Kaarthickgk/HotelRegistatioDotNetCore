using HotelRegistration.Dal;
using HotelRegistration.Models;
using Microsoft.AspNetCore.Mvc;

namespace HotelRegistration.Controllers
{
    public class HotelController : Controller
    {

        private readonly HotelDal _hotelDal;

        public HotelController(HotelDal hotelDal)
        {
            _hotelDal = hotelDal;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(HotelCheckInModel model)
        {
            if (ModelState.IsValid)
            {
                _hotelDal.AddCheckIn(model);
                ViewBag.Message = "Check-in registration successful!";
                return View();
            }
            return View(model);
        }
    }
}
