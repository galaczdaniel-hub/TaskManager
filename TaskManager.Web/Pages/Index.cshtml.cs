using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TaskManager.Web.Models;
using TaskManager.Web.Services;

namespace TaskManager.Web.Pages;

public class IndexModel : PageModel
{
    private readonly TaskService _taskService;

    public IndexModel(TaskService taskService)
    {
        _taskService = taskService;
    }

    public List<TaskItem> Tasks { get; set; } = new();

    [BindProperty]
    [Required(ErrorMessage = "Add meg a feladat címét.")]
    [StringLength(120)]
    public string NewTitle { get; set; } = string.Empty;

    [BindProperty]
    [StringLength(500)]
    public string? NewDescription { get; set; }

    public async Task OnGetAsync()
    {
        Tasks = await _taskService.GetAllAsync();
    }

    public async Task<IActionResult> OnPostCreateAsync()
    {
        if (!ModelState.IsValid)
        {
            Tasks = await _taskService.GetAllAsync();
            return Page();
        }

        await _taskService.CreateAsync(NewTitle, NewDescription);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostToggleAsync(int id)
    {
        await _taskService.ToggleCompletedAsync(id);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        await _taskService.DeleteAsync(id);
        return RedirectToPage();
    }
}
