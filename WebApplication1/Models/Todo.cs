using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Todo
    {
        [Display(Name = "Mã công việc")]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Tên công việc")]
        public string Name { get; set; }

        [Display(Name = "Trạng thái hoàn thành")]
        public bool IsCompleted { get; set; }
    }
}
