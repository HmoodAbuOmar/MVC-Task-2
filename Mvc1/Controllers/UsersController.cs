using Microsoft.AspNetCore.Mvc;

namespace Mvc1.Controllers
{
    public class UsersController : Controller
    {
        public ViewResult GetAll()
        {
            List<string> users = new List<string>()
        {
            "hmood","abd","lana","saeed"
        };
            var age = 30;
            return View("index",users);
        }
        public ViewResult Create()
        {
            return View("Create");
        }
        public ViewResult Details()
        {
            return View("Details");
        }
    }
}
