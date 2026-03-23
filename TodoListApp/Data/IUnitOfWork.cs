using TodoListApp.Data.Repositories;

namespace TodoListApp.Data
{
    public interface IUnitOfWork:IAsyncDisposable
    {
        ITodoRepository TodoRepository { get; }

        Task CommitAsync();
    }
}
