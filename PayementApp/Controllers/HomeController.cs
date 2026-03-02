using Microsoft.AspNetCore.Mvc;
using PayementApp.Models;
using PayementApp.Services;
using System.Diagnostics;

namespace PayementApp.Controllers
{
    public class HomeController : Controller
    {
       
        private readonly IPaymentFactory _paymentFactory;
        
        public HomeController(IPaymentFactory paymentFactory)
        {
            _paymentFactory = paymentFactory;
        }
        public IActionResult Index()
        {
            return View();
        }


        [HttpPost]
        public IActionResult ProcessPayment(string method, decimal amount)
        {
            var processor = _paymentFactory.Create(method);
            ViewBag.Result = processor.Process(amount);

            return View("Index");
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
