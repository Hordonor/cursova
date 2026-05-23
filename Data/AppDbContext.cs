using Microsoft.EntityFrameworkCore;
using SmartHome.Models;

namespace SmartHome.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<SmartDevice> SmartDevices => Set<SmartDevice>();
    public DbSet<SmartLight> SmartLights => Set<SmartLight>();
    public DbSet<Thermostat> Thermostats => Set<Thermostat>();
    public DbSet<SmartLock> SmartLocks => Set<SmartLock>();
    public DbSet<SmartFan> SmartFans => Set<SmartFan>();
    public DbSet<DeviceLog> DeviceLogs => Set<DeviceLog>();
    public DbSet<User> Users => Set<User>();
    public DbSet<AutomationRule> AutomationRules => Set<AutomationRule>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Налаштування Table-Per-Hierarchy (TPH) для ієрархії SmartDevice
        modelBuilder.Entity<SmartDevice>()
            .HasDiscriminator<DeviceType>("DeviceType")
            .HasValue<SmartLight>(DeviceType.Light)
            .HasValue<Thermostat>(DeviceType.Thermostat)
            .HasValue<SmartLock>(DeviceType.Lock)
            .HasValue<SmartFan>(DeviceType.Fan);

        // Налаштування один-до-багатьох: Room -> SmartDevice
        modelBuilder.Entity<Room>()
            .HasMany(r => r.Devices)
            .WithOne(d => d.Room)
            .HasForeignKey(d => d.RoomId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AutomationRule>(entity =>
        {
            entity.Property(r => r.Condition).HasConversion<string>();
            entity.Property(r => r.ActionToPerform).HasConversion<string>();

            entity.HasOne(r => r.TriggerDevice)
                .WithMany()
                .HasForeignKey(r => r.TriggerDeviceId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.ActionDevice)
                .WithMany()
                .HasForeignKey(r => r.ActionDeviceId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AutomationRule>().HasData(
            new AutomationRule
            {
                Id = 1,
                Name = "Охолодження",
                TriggerDeviceId = 2,
                Condition = RuleCondition.Above,
                ThresholdValue = 25.0,
                ActionDeviceId = 4,
                ActionToPerform = RuleActionType.TurnOn,
                IsActive = true
            });

        // Seed Data для користувачів
        var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<User>();
        
        var adminUser = new User 
        { 
            Id = 1, 
            Username = "admin", 
            Role = "Admin" 
        };
        adminUser.PasswordHash = hasher.HashPassword(adminUser, "Admin123!");

        var regularUser = new User 
        { 
            Id = 2, 
            Username = "user", 
            Role = "User" 
        };
        regularUser.PasswordHash = hasher.HashPassword(regularUser, "User123!");

        modelBuilder.Entity<User>().HasData(adminUser, regularUser);

        // Seed Data для кімнат
        modelBuilder.Entity<Room>().HasData(
            new Room { Id = 1, Name = "Вітальня" },
            new Room { Id = 2, Name = "Кухня" },
            new Room { Id = 3, Name = "Спальня" }
        );

        // Seed Data для пристроїв
        // Вітальня (RoomId = 1)
        modelBuilder.Entity<SmartLight>().HasData(
            new SmartLight { Id = 1, Name = "Основне світло вітальні", IsOn = true, RoomId = 1, Brightness = 80, DeviceType = DeviceType.Light }
        );
        modelBuilder.Entity<Thermostat>().HasData(
            new Thermostat { Id = 2, Name = "Термостат вітальні", IsOn = true, RoomId = 1, TargetTemperature = 22.0, CurrentTemperature = 21.5, DeviceType = DeviceType.Thermostat }
        );
        modelBuilder.Entity<SmartLock>().HasData(
            new SmartLock { Id = 3, Name = "Замок вхідних дверей", IsOn = true, RoomId = 1, IsLocked = true, DeviceType = DeviceType.Lock }
        );
        modelBuilder.Entity<SmartFan>().HasData(
            new SmartFan { Id = 4, Name = "Вентилятор вітальні", IsOn = false, RoomId = 1, Speed = 1, DeviceType = DeviceType.Fan }
        );

        // Кухня (RoomId = 2)
        modelBuilder.Entity<SmartLight>().HasData(
            new SmartLight { Id = 5, Name = "Освітлення робочої зони", IsOn = false, RoomId = 2, Brightness = 100, DeviceType = DeviceType.Light }
        );
        modelBuilder.Entity<SmartFan>().HasData(
            new SmartFan { Id = 6, Name = "Витяжка кухні", IsOn = true, RoomId = 2, Speed = 2, DeviceType = DeviceType.Fan }
        );

        // Спальня (RoomId = 3)
        modelBuilder.Entity<SmartLight>().HasData(
            new SmartLight { Id = 7, Name = "Нічник спальні", IsOn = true, RoomId = 3, Brightness = 30, DeviceType = DeviceType.Light }
        );
        modelBuilder.Entity<Thermostat>().HasData(
            new Thermostat { Id = 8, Name = "Термостат спальні", IsOn = true, RoomId = 3, TargetTemperature = 20.0, CurrentTemperature = 19.8, DeviceType = DeviceType.Thermostat }
        );
    }
}
