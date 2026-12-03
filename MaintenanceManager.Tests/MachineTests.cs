namespace MaintenanceManager.Tests;
using MaintenanceManager.Core;

public class MachineTests

{

    [Fact]
    public void Constructor_SetsNameAndLocation()
    {
        var machine = new Machine("Vacuum pump 3", "Hall B");
        
        Assert.Equal("Vacuum pump 3", machine.Name);
        Assert.Equal("Hall B", machine.Location);
    }

    [Fact]
    public void Constructor_WithEmptyName_Throws()
    {
        Assert.Throws<ArgumentException>(() => new Machine("", "Hall B"));
    }

    [Fact]
    public void Constructor_WithEmptyLocation_Throws()
    {
        Assert.Throws<ArgumentException>(() => new Machine("Vacuum pump 3", ""));
    }
    
}