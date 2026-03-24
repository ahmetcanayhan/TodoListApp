using TodoListApp.BusinessLogic.DTOs;
using TodoListApp.Data;
using TodoListApp.Data.Entities;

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
                await unitOfWork.CommitAsync();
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

        public async Task NewAsync(string content)
        {
            Todo todo = new Todo {  Content = content };
            await unitOfWork.TodoRepository.CreateAsync(todo);
            await unitOfWork.CommitAsync();
        }

        public async Task ToggleAsync(int id)
        {
            var todo = await unitOfWork.TodoRepository.FindByIdAsync(id);
            if (todo  != null)
            {
                todo.Done = !todo.Done;
                await unitOfWork.TodoRepository.UpdateAsync(todo);
                await unitOfWork.CommitAsync();
            }
        }

        public async Task UpdateAsync(int id, string content)
        {
            var todo = await unitOfWork.TodoRepository.FindByIdAsync(id);
            if (todo != null)
            {
                todo.Content = content;
                await unitOfWork.TodoRepository.UpdateAsync(todo);
                await unitOfWork.CommitAsync();
            }
        }
    }
}
