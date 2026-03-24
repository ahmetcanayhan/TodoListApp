using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TodoListApp.BusinessLogic.DTOs;
using TodoListApp.BusinessLogic.Services;

namespace TodoListApp.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly ITodoService todoService;

        public IEnumerable<TodoDto> Todos { get; set; } = [];
        public TodoDto? SelectedTodo { get; set; }

        public IndexModel(ILogger<IndexModel> logger, ITodoService todoservice)
        {
            _logger = logger;
            this.todoService = todoservice;
        }

        public async Task OnGetAsync()
        {
            Todos = await todoService.GetAllAsync();
        }
        public async Task<IActionResult> OnGetEditAsync(int id)
        {
            SelectedTodo = await todoService.GettByIdAsync(id);
            if(SelectedTodo == null)
            {
                return NotFound(); // 404 Bulunamadý sayfasý.
            }
            Todos = await todoService.GetAllAsync();
            return Page();
        }
        public async Task<IActionResult> OnPostAsync(string Content)
        {
            await todoService.NewAsync(Content);
            return RedirectToPage("./index");
        } 

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await todoService.DeleteAsync(id);
            return RedirectToPage("./index");
        }
        public async Task<IActionResult> OnPostEditAsync(int id, string Content)
        {
            await todoService.UpdateAsync(id, Content);
            return RedirectToPage("./index");
        }
        public async Task<IActionResult> OnPostToggleDoneAsync(int id) // Toggle (Tamamlandý/Geri Aldýk) üzerini çizer veya geri alýr.
        {
            await todoService.ToggleAsync(id);
            return RedirectToPage("./index");
        }
    }
}
