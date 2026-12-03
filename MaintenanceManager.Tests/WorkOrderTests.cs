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

    [Fact]
    public void Start_FromOpen_SetsInProgress()
    {
        var order = CreateWorkOrder();
        
        order.Start();
        Assert.Equal(WorkOrderStatus.InProgress, order.Status);
    }
    
    [Fact]
    public void Complete_FromInProgress_SetsCompleteAndDate()
    {
        var order = CreateWorkOrder();
        order.Start();

        order.Complete();
        Assert.Equal(WorkOrderStatus.Completed, order.Status);
        Assert.NotNull(order.CompletedAt);
        Assert.True(order.isFinished);
    }
    [Fact]
    public void Cancel_FromInProgress_SetsCancelled()
    {
        var order = CreateWorkOrder();
        
        order.Start();

        order.Cancel();
        Assert.Equal(WorkOrderStatus.Cancelled, order.Status);
        
    }
    
    [Fact]
    public void Cancel_FromOpen_SetsCancelled()
    {
        var order = CreateWorkOrder();
        
        order.Cancel();
        
        Assert.Equal(WorkOrderStatus.Cancelled, order.Status);
    }
    
    [Fact]
    public void Complete_FromOpen_Throws ()
    {
        var order = CreateWorkOrder();
        var ex = Assert.Throws<InvalidStatusTransitionException>(() => order.Complete());
        
        Assert.Equal(WorkOrderStatus.Open, ex.From);
        Assert.Equal(WorkOrderStatus.Completed, ex.To);
        Assert.Equal(WorkOrderStatus.Open, order.Status);
        Assert.Null(order.CompletedAt);
    }
    
    [Fact]
    public void Start_AfterComplete_Throws ()
    {
        var order = CreateWorkOrder();

        order.Start();
        order.Complete();
        
        Assert.Throws<InvalidStatusTransitionException>(() => order.Start());
    }
    [Fact]
    public void Cancel_AfterCompleted_Throws ()
    {
        var order = CreateWorkOrder();
        order.Start();
        order.Complete();
        Assert.Throws<InvalidStatusTransitionException>(() => order.Cancel());
    }
    
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithEmptyTitle_ThrowsArgumentException(string title)
    {
        Assert.Throws<ArgumentException>(() => new WorkOrder(1, title, null, Priority.Low));
    }
}