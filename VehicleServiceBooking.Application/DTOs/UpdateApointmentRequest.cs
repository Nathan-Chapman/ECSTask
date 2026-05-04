namespace VehicleServiceBooking.Application.DTOs;

public class UpdateAppointmentRequest
{
    public string CustomerName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string VehicleVIN { get; set; }
    public int ServiceTypeId { get; set; }
    public DateTime ScheduledDate { get; set; }
}