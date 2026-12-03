namespace MaintenanceManager.Api.Dtos;
using MaintenanceManager.Core;

public record CreateMachineRequests(string Name, string Location);

public record CreateWorkOrderRequest(int MachineId, string Title, string? Description, Priority Priority);