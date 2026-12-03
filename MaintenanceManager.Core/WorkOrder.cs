namespace MaintenanceManager.Core;

public class WorkOrder
{
    public int Id { get; private set; }
    public int MachineId { get; private set; }  
    public string Title { get; private set; }
    public string? Description { get; private set; }
    public Priority Priority { get; private set; }
    public WorkOrderStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    private static readonly Dictionary<WorkOrderStatus, WorkOrderStatus[]> AllowedTransitions = new()
    {
        [WorkOrderStatus.Open] = [WorkOrderStatus.InProgress, WorkOrderStatus.Cancelled],
        [WorkOrderStatus.InProgress] = [WorkOrderStatus.Completed, WorkOrderStatus.Cancelled],
        [WorkOrderStatus.Completed] = [],
        [WorkOrderStatus.Cancelled] = []
    };

    public WorkOrder(int machineId, string title, string description, Priority priority, WorkOrderStatus status)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title must not be empty", nameof(title));
        
        MachineId = machineId;
        Title = title;
        Description = description;
        Priority = priority;
        Status = WorkOrderStatus.Open;
        CreatedAt = DateTime.UtcNow;
    }

    public bool isFinished => Status is WorkOrderStatus.Completed or WorkOrderStatus.Cancelled;
    
    public void Start() => ChangeStatus(WorkOrderStatus.InProgress);

    public void Complete()
    {
        ChangeStatus(WorkOrderStatus.Completed);
        CompletedAt = DateTime.UtcNow;
    }
    
    public void Cancel() => ChangeStatus(WorkOrderStatus.Cancelled);

    private void ChangeStatus(WorkOrderStatus newStatus)
    {
        if (!AllowedTransitions[Status].Contains(newStatus))
            throw new InvalidStatusTransitionException(Status, newStatus);
        Status = newStatus;
    }

}