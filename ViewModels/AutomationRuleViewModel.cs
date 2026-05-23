using System.ComponentModel.DataAnnotations;
using SmartHome.Models;

namespace SmartHome.ViewModels;

public class CreateAutomationRuleViewModel
{
    [Required(ErrorMessage = "Назва правила обов'язкова")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Назва має бути від 2 до 100 символів")]
    [Display(Name = "Назва правила")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Оберіть пристрій-тригер")]
    [Display(Name = "Пристрій-тригер")]
    public int TriggerDeviceId { get; set; }

    [Required]
    [Display(Name = "Умова")]
    public RuleCondition Condition { get; set; } = RuleCondition.Above;

    [Required]
    [Range(-50, 100, ErrorMessage = "Поріг має бути від -50 до 100")]
    [Display(Name = "Порогове значення (°C)")]
    public double ThresholdValue { get; set; } = 25.0;

    [Required(ErrorMessage = "Оберіть пристрій дії")]
    [Display(Name = "Пристрій дії")]
    public int ActionDeviceId { get; set; }

    [Required]
    [Display(Name = "Дія")]
    public RuleActionType ActionToPerform { get; set; } = RuleActionType.TurnOn;

    [Display(Name = "Активне правило")]
    public bool IsActive { get; set; } = true;
}

public class AutomationRuleListItemViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string TriggerDeviceName { get; set; } = string.Empty;
    public string ConditionDisplay { get; set; } = string.Empty;
    public double ThresholdValue { get; set; }
    public string ActionDeviceName { get; set; } = string.Empty;
    public string ActionDisplay { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
