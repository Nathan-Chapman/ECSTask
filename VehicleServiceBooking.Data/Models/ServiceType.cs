namespace VehicleServiceBooking.Data.Models;

public class ServiceType
{
    /// <summary>
    /// For data seeder
    /// </summary>
    public ServiceType(string name, string description, int duration)
    {
        Name = name;
        Description = description;
        Duration = duration;
    }

    public int Id { private set; get; }
    public string Name { private set; get; }
    public string Description { private set; get; }
    public int Duration { private set; get; }
}