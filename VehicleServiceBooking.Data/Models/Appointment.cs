namespace VehicleServiceBooking.Data.Models;

public class Appointment
{
    public int Id { private set; get; }
    public string CustomerName { private set; get; }
    public string Email { private set; get; }
    public string Phone { private set; get; }
    public string VehicleVin { private set; get; }
    public int ServiceTypeId { private set; get; }
    public ServiceType ServiceType { get; set; }
    public DateTime ScheduledDate { private set; get; }
}