namespace MaintenanceManager.Core;

public class InvalidStatusTransitionException : Exception
{
    public WorkOrderStatus From { get; }
    public WorkOrderStatus To { get; }
    
    public InvalidStatusTransitionException(WorkOrderStatus from, WorkOrderStatus to)
        :base($"Invalid status transition from {from} to {to}")
    {
        From = from;
        To = to;
    }
}