using TodoListApp.Data.Repositories;

namespace TodoListApp.Data
{
    public class UnitOfWork:IUnitOfWork
    {
        private readonly TodoContext context;

        public UnitOfWork(TodoContext context)
        {
            this.context = context;
        }

        private ITodoRepository? todoRepository;
        public ITodoRepository TodoRepository => todoRepository ??= new TodoRepository(context);

        public async Task CommitAsync()
        {
            try
            {
                await context.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async ValueTask DisposeAsync() => await context.DisposeAsync();
    }
}
