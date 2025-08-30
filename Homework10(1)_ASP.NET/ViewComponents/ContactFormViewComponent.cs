using BookStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System;

namespace BookStore.ViewComponents
{
    public class ContactFormViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            string captcha = GenerateCaptcha(5);
            HttpContext.Session.SetString("CaptchaCode", captcha);

            ViewBag.Captcha = captcha;
            return View("Default", new ContactFormModel());
        }

        private string GenerateCaptcha(int length)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var random = new Random();
            var code = new char[length];
            for (int i = 0; i < length; i++)
                code[i] = chars[random.Next(chars.Length)];
            return new string(code);
        }
    }
}
