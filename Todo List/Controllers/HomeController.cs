using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Session;
using System.Diagnostics;
using System.Net.WebSockets;
using Todo_List.Helper;
using Todo_List.Models;
using static System.Net.Mime.MediaTypeNames;

namespace Todo_List.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            TodoList list = GetListFromSession();

            string message = GetStringFromSession();
            //list.AddItem("Task 1", 1);

            if (!string.IsNullOrEmpty(message))
            {
                TempData["message"] = message;
                ClearStringFromSession();
            }

            return View(list);
        }

        public IActionResult Add(string task, int priority)
        {
            TodoList list = GetListFromSession();

            list.AddItem(task, priority);

            SaveListToSession(list);


            return RedirectToAction("Index");
        }

        public IActionResult Remove(int id)
        {
            TodoList list = GetListFromSession();

            list.RemoveItem(id);

            SaveListToSession(list);

            return RedirectToAction("Index");
        }

        public IActionResult GetMissingPriorities()
        {
            TodoList list = GetListFromSession();
            string output = list.GetMissingPriority();

            SaveStringToSession(output);

            return RedirectToAction("Index");
        }

        public IActionResult About()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private TodoList GetListFromSession()
        {
            var list = HttpContext.Session.Get<TodoList>("ToDoList");

            if (list == default)
                return new TodoList();
            else
                return list;
        }

        private void SaveListToSession(TodoList list)
        {
            HttpContext.Session.Set<TodoList>("ToDoList", list);
        }

        private void SaveStringToSession(string text) 
        {
            HttpContext.Session.SetString("message", text);
        }
        private string GetStringFromSession()
        {
            string output = string.Empty;

            if (HttpContext.Session.Keys.Contains("message"))
                return HttpContext.Session.GetString("message");
            else
                return "";
        }
        private void ClearStringFromSession()
        {
            HttpContext.Session.Remove("message");
        }

    }
}
