namespace MaintenanceManager.Core;

public class Machine
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Location { get; private set; }

    public Machine(string name, string location)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name must not be empty.", nameof(name));
        if (string.IsNullOrWhiteSpace(location))
            throw new ArgumentException("Location must not be empty.", nameof(location));
        
        Name = name;
        Location = location;
    }
    
}