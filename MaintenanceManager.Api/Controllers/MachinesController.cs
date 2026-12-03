using MaintenanceManager.Api.Data;
using MaintenanceManager.Api.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MaintenanceManager.Core;

namespace MaintenanceManager.Api.Controllers;


[ApiController]
[Route("api/[machines]")]
public class MachinesController : ControllerBase
{
    private readonly MaintenanceDbContext _db;
    
    public MachinesController(MaintenanceDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<Machine>>> GetAll()
    {
        return await _db.Machines.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Machine>> GetById(int id)
    {
        var machine = await _db.Machines.FindAsync(id);
        if (machine is null)
            return NotFound();

        return machine;
    }

    [HttpPost]
    public async Task<ActionResult<Machine>> Create(CreateMachineRequests request)
    {
        Machine machine;
        try
        {
            machine = new Machine(request.Name, request.Location);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        _db.Machines.Add(machine);
        await _db.SaveChangesAsync();
        
        return CreatedAtAction(nameof(GetById), new { id = machine.Id }, machine);
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(int id)
    {
        var machine = await _db.Machines.FindAsync(id);
        if (machine is null)
            return NotFound();

        bool hasOpenOrders = await _db.WorkOrders.AnyAsync(w =>
            w.MachineId == id &&
                          (w.Status == WorkOrderStatus.Open || w.Status == WorkOrderStatus.InProgress));
        if (hasOpenOrders)
            return Conflict("Machine still has open work orders");
        _db.Machines.Remove(machine);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}