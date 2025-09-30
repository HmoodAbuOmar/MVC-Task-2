using Microsoft.AspNetCore.Mvc;
using Mvc1.Data;

namespace Mvc1.Controllers
{
    public class CategoryController : Controller
    {
        public ApplicationDbContext context = new ApplicationDbContext();
       public ViewResult Index()
        {
            var categories=context.Categories.ToList();
            return View("Index",categories);
        }
        public ViewResult Details(int id)
        {
            var category= context.Categories.Find(id);
            return View("Details",category);
        }
    }
}
