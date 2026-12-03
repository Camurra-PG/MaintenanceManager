using System.Data;
using MaintenanceManager.Core;

namespace MaintenanceManager.Tests;

public class WorkOrderTests
{
    private static WorkOrder CreateWorkOrder() =>
        new WorkOrder(machineId: 1, title: "Replace seal", description: null, priority: Priority.High);

    [Fact]
    public void NewWorkOrder_IsOpen()
    {
        var order = CreateWorkOrder();
        
        Assert.Equal(WorkOrderStatus.Open, order.Status);
        Assert.Null(order.CompletedAt);
        Assert.False(order.isFinished);
    }
}