using Microsoft.EntityFrameworkCore;
using SmartHome.Data;
using SmartHome.Models;

namespace SmartHome.Services;

public class AutomationService : IAutomationService
{
    private readonly AppDbContext _context;

    public AutomationService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<AutomationRule>> GetAllRulesAsync()
    {
        return await _context.AutomationRules
            .Include(r => r.TriggerDevice)
            .Include(r => r.ActionDevice)
            .OrderBy(r => r.Name)
            .ToListAsync();
    }

    public async Task<List<AutomationRule>> GetActiveRulesAsync()
    {
        return await _context.AutomationRules
            .Where(r => r.IsActive)
            .ToListAsync();
    }

    public async Task<AutomationRule?> GetRuleByIdAsync(int id)
    {
        return await _context.AutomationRules
            .Include(r => r.TriggerDevice)
            .Include(r => r.ActionDevice)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<int> CreateRuleAsync(AutomationRule rule)
    {
        _context.AutomationRules.Add(rule);
        await _context.SaveChangesAsync();
        return rule.Id;
    }

    public async Task<bool> UpdateRuleAsync(AutomationRule rule)
    {
        var existing = await _context.AutomationRules.FindAsync(rule.Id);
        if (existing == null)
        {
            return false;
        }

        existing.Name = rule.Name;
        existing.TriggerDeviceId = rule.TriggerDeviceId;
        existing.Condition = rule.Condition;
        existing.ThresholdValue = rule.ThresholdValue;
        existing.ActionDeviceId = rule.ActionDeviceId;
        existing.ActionToPerform = rule.ActionToPerform;
        existing.IsActive = rule.IsActive;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteRuleAsync(int id)
    {
        var rule = await _context.AutomationRules.FindAsync(id);
        if (rule == null)
        {
            return false;
        }

        _context.AutomationRules.Remove(rule);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SetRuleActiveAsync(int id, bool isActive)
    {
        var rule = await _context.AutomationRules.FindAsync(id);
        if (rule == null)
        {
            return false;
        }

        rule.IsActive = isActive;
        await _context.SaveChangesAsync();
        return true;
    }
}
