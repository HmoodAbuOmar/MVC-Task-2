using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using Mvc1.Data;
using Mvc1.Models;

namespace Mvc1.Controllers
{
    public class CategoryController : Controller
    {
        public ApplicationDbContext context = new ApplicationDbContext();
        public ViewResult Index()
        {
            var categories = context.Categories.ToList();
            return View("Index", categories);
        }
        public ViewResult Details(int id)
        {
            var category = context.Categories.Find(id);
            return View("Details", category);
        }
        public ViewResult Create()   ////
        {
            return View("Create", new Category());
        }
        public IActionResult Store(Category request)
        {
            if (ModelState.IsValid)
            {
                context.Categories.Add(request);
                context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("Create", request);
        }
        public RedirectToActionResult Delete(int id)
        {
            var category = context.Categories.Find(id);
            context.Categories.Remove(category);
            context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var category = context.Categories.Find(id);
            return View("Edit", category);
        }


        //[HttpPost]
        //public IActionResult Edit(Category category)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        context.Categories.Update(category);
        //        context.SaveChanges();
        //        return RedirectToAction("Index");
        //    }
        //    return View(category);
        //}
        [HttpPost]
        public IActionResult Edit(Category reguest)
        {
            if (ModelState.IsValid)
            {
                var category = context.Categories.Find(reguest.Id);
                category.Name = reguest.Name;
                category.Description = reguest.Description;
                context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(Request);
        }
    }
}
