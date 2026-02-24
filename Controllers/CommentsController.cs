using Microsoft.AspNetCore.Mvc;

namespace TicketManagment.Controllers
{
    public class CommentsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
