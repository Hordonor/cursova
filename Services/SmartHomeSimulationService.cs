using Microsoft.EntityFrameworkCore;
using SmartHome.Data;
using SmartHome.Models;

namespace SmartHome.Services;

public class SmartHomeSimulationService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<SmartHomeSimulationService> _logger;

    private static readonly TimeSpan CycleInterval = TimeSpan.FromSeconds(5);
    private const double AmbientTemperature = 20.0;
    private const double TemperatureStep = 0.2;
    private const int HighFanSpeed = 3;

    public SmartHomeSimulationService(
        IServiceScopeFactory scopeFactory,
        ILogger<SmartHomeSimulationService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "Симуляція розумного будинку запущена (цикл кожні {Seconds} с)",
            CycleInterval.TotalSeconds);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunSimulationCycleAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Помилка під час циклу симуляції");
            }

            await Task.Delay(CycleInterval, stoppingToken);
        }

        _logger.LogInformation("Симуляція розумного будинку зупинена");
    }

    private async Task RunSimulationCycleAsync(CancellationToken stoppingToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logService = scope.ServiceProvider.GetRequiredService<ILogService>();

        var thermostats = await context.Thermostats.ToListAsync(stoppingToken);
        var activeFans = await context.SmartFans
            .Where(f => f.IsOn)
            .ToListAsync(stoppingToken);

        foreach (var thermostat in thermostats)
        {
            SimulateThermostat(thermostat);
        }

        if (activeFans.Count > 0)
        {
            var thermostatsByRoom = thermostats
                .GroupBy(t => t.RoomId)
                .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var fan in activeFans)
            {
                if (!thermostatsByRoom.TryGetValue(fan.RoomId, out var roomThermostats))
                {
                    continue;
                }

                var cooling = GetFanCoolingDelta(fan.Speed);
                foreach (var thermostat in roomThermostats)
                {
                    thermostat.CurrentTemperature -= cooling;
                }
            }
        }

        if (thermostats.Count > 0 || activeFans.Count > 0)
        {
            await context.SaveChangesAsync(stoppingToken);
        }

        await EvaluateAutomationRulesAsync(context, logService, stoppingToken);

        LogCycleSummary(thermostats, activeFans);
    }

    private async Task EvaluateAutomationRulesAsync(
        AppDbContext context,
        ILogService logService,
        CancellationToken stoppingToken)
    {
        var rules = await context.AutomationRules
            .Where(r => r.IsActive)
            .ToListAsync(stoppingToken);

        if (rules.Count == 0)
        {
            return;
        }

        var deviceIds = rules
            .SelectMany(r => new[] { r.TriggerDeviceId, r.ActionDeviceId })
            .Distinct()
            .ToList();

        var devices = await context.SmartDevices
            .Where(d => deviceIds.Contains(d.Id))
            .ToListAsync(stoppingToken);

        var deviceMap = devices.ToDictionary(d => d.Id);
        var rulesApplied = false;

        foreach (var rule in rules)
        {
            if (!deviceMap.TryGetValue(rule.TriggerDeviceId, out var triggerDevice))
            {
                continue;
            }

            if (!IsConditionMet(rule, triggerDevice))
            {
                continue;
            }

            if (!deviceMap.TryGetValue(rule.ActionDeviceId, out var actionDevice))
            {
                continue;
            }

            if (!TryApplyRuleAction(rule, actionDevice, out var logMessage))
            {
                continue;
            }

            await logService.LogActionAsync(actionDevice.Id, actionDevice.Name, logMessage);
            rulesApplied = true;
        }

        if (rulesApplied)
        {
            await context.SaveChangesAsync(stoppingToken);
        }
    }

    private static bool IsConditionMet(AutomationRule rule, SmartDevice triggerDevice)
    {
        if (triggerDevice is not Thermostat thermostat)
        {
            return false;
        }

        return rule.Condition switch
        {
            RuleCondition.Above => thermostat.CurrentTemperature > rule.ThresholdValue,
            RuleCondition.Below => thermostat.CurrentTemperature < rule.ThresholdValue,
            _ => false
        };
    }

    private static bool TryApplyRuleAction(
        AutomationRule rule,
        SmartDevice actionDevice,
        out string logMessage)
    {
        logMessage = string.Empty;

        switch (actionDevice)
        {
            case SmartFan fan when rule.ActionToPerform == RuleActionType.TurnOn:
                if (fan.IsOn && fan.Speed == HighFanSpeed)
                {
                    return false;
                }

                fan.IsOn = true;
                fan.Speed = HighFanSpeed;
                logMessage = $"Автоматично змінено режим вентилятора на швидкість {fan.Speed} за правилом: [{rule.Name}]";
                return true;

            case SmartFan fanOff when rule.ActionToPerform == RuleActionType.TurnOff:
                if (!fanOff.IsOn)
                {
                    return false;
                }

                fanOff.IsOn = false;
                logMessage = $"Автоматично вимкнено вентилятор за правилом: [{rule.Name}]";
                return true;

            case SmartLock smartLock when rule.ActionToPerform == RuleActionType.TurnOn:
                if (smartLock.IsLocked && smartLock.IsOn)
                {
                    return false;
                }

                smartLock.IsOn = true;
                smartLock.IsLocked = true;
                logMessage = $"Автоматично заблоковано замок за правилом: [{rule.Name}]";
                return true;

            case SmartLock smartLockOff when rule.ActionToPerform == RuleActionType.TurnOff:
                if (!smartLockOff.IsLocked && !smartLockOff.IsOn)
                {
                    return false;
                }

                smartLockOff.IsOn = false;
                smartLockOff.IsLocked = false;
                logMessage = $"Автоматично розблоковано замок за правилом: [{rule.Name}]";
                return true;

            case SmartLight light when rule.ActionToPerform == RuleActionType.TurnOn:
                if (light.IsOn)
                {
                    return false;
                }

                light.IsOn = true;
                logMessage = $"Автоматично увімкнено світло за правилом: [{rule.Name}]";
                return true;

            case SmartLight lightOff when rule.ActionToPerform == RuleActionType.TurnOff:
                if (!lightOff.IsOn)
                {
                    return false;
                }

                lightOff.IsOn = false;
                logMessage = $"Автоматично вимкнено світло за правилом: [{rule.Name}]";
                return true;

            default:
                return false;
        }
    }

    private static void SimulateThermostat(Thermostat thermostat)
    {
        if (thermostat.IsOn)
        {
            if (thermostat.CurrentTemperature < thermostat.TargetTemperature)
            {
                thermostat.CurrentTemperature = Math.Min(
                    thermostat.CurrentTemperature + TemperatureStep,
                    thermostat.TargetTemperature);
            }
            else if (thermostat.CurrentTemperature > thermostat.TargetTemperature)
            {
                thermostat.CurrentTemperature = Math.Max(
                    thermostat.CurrentTemperature - TemperatureStep,
                    thermostat.TargetTemperature);
            }
        }
        else
        {
            if (thermostat.CurrentTemperature < AmbientTemperature)
            {
                thermostat.CurrentTemperature = Math.Min(
                    thermostat.CurrentTemperature + TemperatureStep,
                    AmbientTemperature);
            }
            else if (thermostat.CurrentTemperature > AmbientTemperature)
            {
                thermostat.CurrentTemperature = Math.Max(
                    thermostat.CurrentTemperature - TemperatureStep,
                    AmbientTemperature);
            }
        }
    }

    private static double GetFanCoolingDelta(int speed) => speed switch
    {
        1 => 0.05,
        2 => 0.10,
        3 => 0.15,
        _ => 0.05
    };

    private void LogCycleSummary(IReadOnlyList<Thermostat> thermostats, IReadOnlyList<SmartFan> activeFans)
    {
        if (thermostats.Count == 0)
        {
            _logger.LogInformation(
                "Цикл симуляції: активних вентиляторів — {FanCount}",
                activeFans.Count);
            return;
        }

        var summary = string.Join(
            "; ",
            thermostats.Select(t =>
                $"{t.Name}: {t.CurrentTemperature:F1}°C → ціль {t.TargetTemperature:F1}°C ({(t.IsOn ? "увімк." : "вимк.")})"));

        _logger.LogInformation(
            "Цикл симуляції [{FanCount} вентил.]: {Summary}",
            activeFans.Count,
            summary);
    }
}
