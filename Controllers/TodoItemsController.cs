using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;
using WebApplicationDemo.Model;

namespace WebApplicationDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoItemsController : ControllerBase
    {
        private static readonly List<TodoItem> _todoItems = new()
        {
        new TodoItem
        {
            Id = 1,
            Name = "Learn .NET Core",
            IsComplete = true,
            Secret = "Shh!"
        },
        new TodoItem
        {
            Id = 2,
            Name = "Build Web API",
            IsComplete = false,
            Secret = "Secret-2"
        }
        }; 
        private static long _nextId = 3;
        [HttpGet]
        public ActionResult<List<TodoItem>> GetTodoItems()
        {
            return _todoItems;
        }
        [HttpGet("{Id}")]
        public ActionResult<TodoItem> GetTodoItems(long Id)
        {
            var todoItem = _todoItems.FirstOrDefault(t => t.Id == Id);
            if (todoItem == null) { return NotFound(); }
            return todoItem;
        }
        [HttpPost]
        public void PostTodoItems(TodoItem todoItem)
        {
            todoItem.Id = _nextId++;
            _todoItems.Add(todoItem);
        }
        [HttpDelete("{Id}")]
        public void DeleteTodoItems(long id)
        {
            var todoItem = _todoItems.FirstOrDefault(t => t.Id == id);
            _todoItems.Remove(todoItem);
        }
        [HttpPut("{Id}")]
        public ActionResult<TodoItem> UpdateTodoItems(TodoItem todoItem, long id)
        {
            if (id != todoItem.Id)
            {
                return BadRequest("ID mismatch");
            }
            var existingItem = _todoItems.FirstOrDefault(t => t.Id == id);
            if (existingItem == null)
            {
                return NotFound();
            }
            existingItem.Name = todoItem.Name;
            existingItem.IsComplete = todoItem.IsComplete;
            return existingItem;
        }
    }
}
