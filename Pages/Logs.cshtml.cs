using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartHome.Models;
using SmartHome.Services;
using SmartHome.ViewModels;

namespace SmartHome.Pages;

[Authorize]
public class LogsModel : PageModel
{
    private readonly ILogService _logService;

    public LogsModel(ILogService logService)
    {
        _logService = logService;
    }

    public List<DeviceLog> Logs { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public LogEventFilter Filter { get; set; } = LogEventFilter.All;

    public int TotalCount => Logs.Count;

    public bool IsAdmin => User.IsInRole("Admin");

    public async Task OnGetAsync()
    {
        await LoadLogsAsync();
    }

    public async Task<IActionResult> OnPostClearLogsAsync()
    {
        if (!User.IsInRole("Admin"))
        {
            return Forbid();
        }

        await _logService.ClearAllLogsAsync();
        return RedirectToPage(new { Search, Filter });
    }

    private async Task LoadLogsAsync()
    {
        Logs = await _logService.GetFilteredLogsAsync(Search, Filter);
    }
}
