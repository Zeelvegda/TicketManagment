using Microsoft.AspNetCore.Mvc;

namespace TicketManagment.Controllers
{
    public class TicketsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
