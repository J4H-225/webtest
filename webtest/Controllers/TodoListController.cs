using Microsoft.AspNetCore.Mvc;
using webtest.Models;
using webtest.Services;

namespace webtest.Controllers
{
    public class TodoListController : Controller
    {
        public IActionResult ToDo()
        {
            var items = TodoService.GetAll();
            return View(items);
        }

        public IActionResult Create()
        {
            return View(new TodoItem());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TodoItem model)
        {
            if (ModelState.IsValid)
            {
                TodoService.Add(model);
                return RedirectToAction(nameof(ToDo));
            }
            return View(model);
        }

        public IActionResult Edit(int id)
        {
            var item = TodoService.GetById(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int originalId, TodoItem model)
        {
            if (ModelState.IsValid)
            {
                // Update using originalId so we can handle MaCongViec changes
                TodoService.Update(originalId, model);
                return RedirectToAction(nameof(ToDo));
            }
            return View(model);
        }

        public IActionResult Details(int id)
        {
            var item = TodoService.GetById(id);
            if (item == null) return NotFound();
            return View(item);
        }

        public IActionResult Delete(int id)
        {
            var item = TodoService.GetById(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            TodoService.Delete(id);
            return RedirectToAction(nameof(ToDo));
        }
    }
}
