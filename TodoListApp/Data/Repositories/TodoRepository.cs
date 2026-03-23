using TodoListApp.Data.Entities;
using TodoListApp.Utils;

namespace TodoListApp.Data.Repositories
{
    public class TodoRepository:Repository<Todo>, ITodoRepository
    {
        public TodoRepository(TodoContext context) : base (context)
        {
            
        }
    }
}
