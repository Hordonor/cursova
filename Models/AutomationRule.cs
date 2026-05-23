using System.ComponentModel.DataAnnotations;

namespace SmartHome.Models;

public class AutomationRule
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public int TriggerDeviceId { get; set; }

    public SmartDevice? TriggerDevice { get; set; }

    public RuleCondition Condition { get; set; }

    public double ThresholdValue { get; set; }

    public int ActionDeviceId { get; set; }

    public SmartDevice? ActionDevice { get; set; }

    public RuleActionType ActionToPerform { get; set; }

    public bool IsActive { get; set; } = true;
}
