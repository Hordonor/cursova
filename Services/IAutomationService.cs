using SmartHome.Models;

namespace SmartHome.Services;

public interface IAutomationService
{
    Task<List<AutomationRule>> GetAllRulesAsync();

    Task<List<AutomationRule>> GetActiveRulesAsync();

    Task<AutomationRule?> GetRuleByIdAsync(int id);

    Task<int> CreateRuleAsync(AutomationRule rule);

    Task<bool> UpdateRuleAsync(AutomationRule rule);

    Task<bool> DeleteRuleAsync(int id);

    Task<bool> SetRuleActiveAsync(int id, bool isActive);
}
