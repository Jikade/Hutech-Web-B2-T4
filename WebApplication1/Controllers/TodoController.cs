using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class TodoController : Controller
    {
        // Dữ liệu tạm thời (không database)
        private static List<Todo> todos = new List<Todo>()
        {
            new Todo { Id = 1, Name = "Đi chợ", IsCompleted = true },
            new Todo { Id = 2, Name = "Chơi thể thao", IsCompleted = false },
            new Todo { Id = 3, Name = "Chơi game", IsCompleted = false },
            new Todo { Id = 4, Name = "Học bài", IsCompleted = true }
        };

        public IActionResult Index()
        {
            return View(todos);
        }

        public IActionResult Details(int id)
        {
            var todo = todos.FirstOrDefault(t => t.Id == id);
            return View(todo);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Todo todo)
        {
            // Kiểm tra trùng mã
            if (todos.Any(t => t.Id == todo.Id))
            {
                ModelState.AddModelError("", "Mã công việc đã tồn tại!");
                return View(todo);
            }

            todos.Add(todo);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var todo = todos.FirstOrDefault(t => t.Id == id);
            return View(todo);
        }

        [HttpPost]
        public IActionResult Edit(Todo todo)
        {
            var oldTodo = todos.FirstOrDefault(t => t.Id == todo.Id);
            oldTodo.Name = todo.Name;
            oldTodo.IsCompleted = todo.IsCompleted;

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var todo = todos.FirstOrDefault(t => t.Id == id);
            todos.Remove(todo);
            return RedirectToAction("Index");
        }
    }
}
