using MaintenanceManager.Api.Data;
using MaintenanceManager.Api.Dtos;
using MaintenanceManager.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MaintenanceManager.Core;

namespace MaintenanceManager.Api.Controllers;

[ApiController]
[Route("api/[workorders")]
public class WorkOrdersController : ControllerBase
{
    private readonly MaintenanceDbContext _db;
    public WorkOrdersController(MaintenanceDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<WorkOrder>>> GetAll([FromQuery] WorkOrderStatus? status)
    {
        var query = _db.WorkOrders.AsQueryable();

        if (status is not null)
        {
            var filter = status.Value;
            query = query.Where(w => w.Status == filter);
        }

        return await query.OrderByDescending(w => w.CreatedAt).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<WorkOrder>> GetById(int id)
    {
        var order = await _db.WorkOrders.FindAsync(id);
        if (order is null)
         return NotFound();   
        
        return order;
    }

    [HttpPost]
    public async Task<ActionResult<WorkOrder>> Create(CreateWorkOrderRequest request)
    {
        bool machineExists = await _db.Machines.AnyAsync(m =>m.Id == request.MachineId);
        if (!machineExists)
        {
            return BadRequest($"Machine {request.MachineId} does not exist");
        }

        WorkOrder order;
        try
        {
            order = new WorkOrder(request.MachineId, request.Title, request.Description, request.Priority);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        _db.WorkOrders.Add(order);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);

    }

    [HttpPost("{id}/start")]
    public Task<ActionResult<WorkOrder>> Start(int id) => ChangeStatus(id, order => order.Start());
    
    [HttpPost("{id}/complete")]
    public Task<ActionResult<WorkOrder>> Complete(int id) => ChangeStatus(id, order => order.Complete());
    
    [HttpPost("{id}/cancel")]
    public Task<ActionResult<WorkOrder>> Cancel(int id) => ChangeStatus(id, order => order.Cancel());

    private async Task<ActionResult<WorkOrder>> ChangeStatus(int id, Action<WorkOrder> action)
    {
        var order = await _db.WorkOrders.FindAsync(id);
        if (order is null)
            return NotFound();

        try
        {
            action(order);
        }
        catch (InvalidStatusTransitionException ex)

        {
            return Conflict(ex.Message);
        }
        await _db.SaveChangesAsync();
        return order;
    }
}