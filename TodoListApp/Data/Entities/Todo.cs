using System.ComponentModel.DataAnnotations;

namespace TodoListApp.Data.Entities
{
    public class Todo
    {
        public int Id { get; set; }
        // null!: Sınıfı oluştururken doldurmak zorunlu değil ama son noktada bu özelliğin dolu olacağına garanti ederim demektir.
        [Required, MaxLength(500)]
        public string Content { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool Done { get; set; } = false;
    }
}
