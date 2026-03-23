using Microsoft.EntityFrameworkCore;
using TodoListApp.Data.Entities;

namespace TodoListApp.Data
{
    public class TodoContext : DbContext
    {
        public TodoContext(DbContextOptions<TodoContext> options) : base(options)
        {
        }
        public virtual DbSet<Todo> Todos { get; set; }
    }
}
