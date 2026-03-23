using TodoListApp.BusinessLogic.DTOs;

namespace TodoListApp.BusinessLogic.Services
{
    public interface ITodoService
    {
        Task<IEnumerable<TodoDto>> GetAllAsync();
        Task<TodoDto?> GettByIdAsync(int id);
        Task NewAsync(string content);
        Task UpdateAsync(string content);
        Task DeleteAsync(int id);
        Task ToggleAsync(int id);
    }
}
