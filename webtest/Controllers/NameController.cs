using Microsoft.AspNetCore.Mvc;

namespace webtest.Controllers
{
    public class NameController : Controller
    {
        public IActionResult Name()
        {
            return View();
        }
    }
}
