using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ToDoApp.Data;
using ToDoApp.Models;

namespace ToDoApp.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public IList<TaskItem> TaskItems { get; set; }

        // Метод для отображения списка задач
        public async Task OnGetAsync()
        {
            TaskItems = await _context.TaskItems.ToListAsync();
        }

        // Модель для привязки данных из формы добавления
        [BindProperty]
        public TaskItem NewTask { get; set; }

        // Метод для добавления новой задачи
        public async Task<IActionResult> OnPostAddAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            NewTask.CreatedDate = DateTime.Now;
            NewTask.IsCompleted = false;
            _context.TaskItems.Add(NewTask);
            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }

        // Метод для удаления задачи
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var taskToDelete = await _context.TaskItems.FindAsync(id);

            if (taskToDelete != null)
            {
                _context.TaskItems.Remove(taskToDelete);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
        // Метод для переключения статуса задачи
        public async Task<IActionResult> OnPostToggleStatusAsync(int id, bool isCompleted)
        {
            var taskToUpdate = await _context.TaskItems.FindAsync(id);
            if (taskToUpdate == null)
            {
                return NotFound();
            }

            taskToUpdate.IsCompleted = !taskToUpdate.IsCompleted;
            _context.TaskItems.Update(taskToUpdate);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}