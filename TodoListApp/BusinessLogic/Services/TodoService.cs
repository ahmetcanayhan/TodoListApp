using TodoListApp.BusinessLogic.DTOs;
using TodoListApp.Data;

namespace TodoListApp.BusinessLogic.Services
{
    public class TodoService:ITodoService
    {
        private readonly IUnitOfWork unitOfWork;
        public TodoService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task DeleteAsync(int id)
        {
           var todo = await unitOfWork.TodoRepository.FindByIdAsync(id);
            if (todo != null)
            {
                await unitOfWork.TodoRepository.DeleteAsync(todo);
            }
        }

        public async Task<IEnumerable<TodoDto>> GetAllAsync()
        {
            return from t in await unitOfWork.TodoRepository.ReadManyAsync()
                   select new TodoDto
                   {
                       Id = t.Id,
                       Content = t.Content,
                       CreatedAt = t.CreatedAt,
                       Done = t.Done
                   };
        }

        public async Task<TodoDto?> GettByIdAsync(int id)
        {
            var p = await unitOfWork.TodoRepository.FindByIdAsync(id);
            if (p != null)
            {
                return new TodoDto
                {
                    Id = p.Id,
                    Content = p.Content,
                    CreatedAt = p.CreatedAt,
                    Done = p.Done
                };
            }
            return null;
        }

        public Task NewAsync(string content)
        {
            throw new NotImplementedException();
        }

        public Task ToggleAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(string content)
        {
            throw new NotImplementedException();
        }
    }
}
