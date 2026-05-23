using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartHome.Models;
using SmartHome.Services;
using SmartHome.ViewModels;

namespace SmartHome.Pages.Admin;

[Authorize(Roles = "Admin")]
public class RulesModel : PageModel
{
    private readonly IAutomationService _automationService;
    private readonly IRoomService _roomService;

    public RulesModel(IAutomationService automationService, IRoomService roomService)
    {
        _automationService = automationService;
        _roomService = roomService;
    }

    public List<AutomationRuleListItemViewModel> Rules { get; set; } = new();

    public List<RoomDto> Rooms { get; set; } = new();

    [BindProperty]
    public CreateAutomationRuleViewModel NewRule { get; set; } = new();

    public async Task OnGetAsync()
    {
        await LoadPageDataAsync();
    }

    public async Task<IActionResult> OnPostCreateRuleAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadPageDataAsync();
            return Page();
        }

        var rule = new AutomationRule
        {
            Name = NewRule.Name.Trim(),
            TriggerDeviceId = NewRule.TriggerDeviceId,
            Condition = NewRule.Condition,
            ThresholdValue = NewRule.ThresholdValue,
            ActionDeviceId = NewRule.ActionDeviceId,
            ActionToPerform = NewRule.ActionToPerform,
            IsActive = NewRule.IsActive
        };

        await _automationService.CreateRuleAsync(rule);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteRuleAsync(int ruleId)
    {
        await _automationService.DeleteRuleAsync(ruleId);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostToggleActiveAsync(int ruleId, bool isActive)
    {
        await _automationService.SetRuleActiveAsync(ruleId, isActive);
        return RedirectToPage();
    }

    private async Task LoadPageDataAsync()
    {
        Rooms = await _roomService.GetRoomsWithDevicesAsync();

        var rules = await _automationService.GetAllRulesAsync();
        Rules = rules.Select(r => new AutomationRuleListItemViewModel
        {
            Id = r.Id,
            Name = r.Name,
            TriggerDeviceName = r.TriggerDevice?.Name ?? $"ID {r.TriggerDeviceId}",
            ConditionDisplay = r.Condition == RuleCondition.Above ? "вище" : "нижче",
            ThresholdValue = r.ThresholdValue,
            ActionDeviceName = r.ActionDevice?.Name ?? $"ID {r.ActionDeviceId}",
            ActionDisplay = r.ActionToPerform == RuleActionType.TurnOn ? "Увімкнути" : "Вимкнути",
            IsActive = r.IsActive
        }).ToList();

        if (Rooms.Count > 0 && NewRule.TriggerDeviceId == 0)
        {
            var firstDevice = Rooms[0].Devices.FirstOrDefault();
            if (firstDevice != null)
            {
                NewRule.TriggerDeviceId = firstDevice.Id;
                NewRule.ActionDeviceId = firstDevice.Id;
            }
        }
    }
}
