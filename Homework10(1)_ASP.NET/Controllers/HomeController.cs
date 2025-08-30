using BookStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace BookStore.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SubmitContact(ContactFormModel model)
        {
            string sessionCaptcha = HttpContext.Session.GetString("CaptchaCode");

            if (sessionCaptcha == null || model.CaptchaCode != sessionCaptcha)
            {
                ViewBag.Error = "Код капчи неверный";
                return View("Index");
            }

            return RedirectToAction("Success");
        }

        public IActionResult Success()
        {
            return View();
        }
    }
}
