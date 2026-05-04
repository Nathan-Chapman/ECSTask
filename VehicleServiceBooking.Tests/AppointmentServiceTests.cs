using System.Linq.Expressions;
using AutoMapper;
using Moq;
using VehicleServiceBooking.Application.DTOs;
using VehicleServiceBooking.Application.Services;
using VehicleServiceBooking.Data.Models;
using VehicleServiceBooking.Data.Repository;

namespace VehicleServiceBooking.Tests;

[TestFixture]
public class AppointmentServiceTests
{
    private Mock<IRepository<Appointment>> _repositoryMock;
    private Mock<IMapper> _mapperMock;
    private AppointmentService _service;
    private static readonly DateTime ValidSlot = new DateTime(2026, 5, 4, 9, 0, 0); // Monday 09:00

    [SetUp]
    public void SetUp()
    {
        _repositoryMock = new Mock<IRepository<Appointment>>();
        _mapperMock = new Mock<IMapper>();
        _service = new AppointmentService(_repositoryMock.Object, _mapperMock.Object);
    }

    [Test]
    public async Task CreateAsync_ShouldThrow_WhenVINIsNot17Characters()
    {
        CreateAppointmentRequest request = new CreateAppointmentRequest
        {
            VehicleVIN = "SHORT", ScheduledDate = ValidSlot
        };
        Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(request));
    }

    [Test]
    public async Task CreateAsync_ShouldThrow_WhenSlotIsOutsideBusinessHours()
    {
        CreateAppointmentRequest request = new CreateAppointmentRequest
        {
            VehicleVIN = "1HGBH41JXMN109186", ScheduledDate = new DateTime(2026, 5, 4, 19, 0, 0) // 7pm
        };
        Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(request));
    }

    [Test]
    public async Task CreateAsync_ShouldThrow_WhenSlotIsOnAWeekend()
    {
        CreateAppointmentRequest request = new CreateAppointmentRequest
        {
            VehicleVIN = "1HGBH41JXMN109186", ScheduledDate = new DateTime(2026, 5, 9, 9, 0, 0) // Saturday
        };
        Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(request));
    }

    [Test]
    public async Task CreateAsync_ShouldThrow_WhenSlotIsAlreadyTaken()
    {
        _repositoryMock.Setup(r => r.AnyAsync(It.IsAny<Expression<Func<Appointment, bool>>>())).ReturnsAsync(true);
        CreateAppointmentRequest request = new CreateAppointmentRequest
        {
            VehicleVIN = "1HGBH41JXMN109186", ScheduledDate = ValidSlot
        };
        Assert.ThrowsAsync<InvalidOperationException>(() => _service.CreateAsync(request));
    }

    [Test]
    public async Task CreateAsync_ShouldReturnAppointmentDto_WhenRequestIsValid()
    {
        _repositoryMock.Setup(r => r.AnyAsync(It.IsAny<Expression<Func<Appointment, bool>>>())).ReturnsAsync(false);
        Appointment appointment;
        appointment = new Appointment();
        AppointmentDto appointmentDto = new AppointmentDto();
        _mapperMock.Setup(m => m.Map<Appointment>(It.IsAny<CreateAppointmentRequest>())).Returns(appointment);
        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<Appointment>())).ReturnsAsync(appointment);
        _mapperMock.Setup(m => m.Map<AppointmentDto>(It.IsAny<Appointment>())).Returns(appointmentDto);
        CreateAppointmentRequest request = new CreateAppointmentRequest
        {
            VehicleVIN = "1HGBH41JXMN109186", ScheduledDate = ValidSlot
        };
        AppointmentDto result = await _service.CreateAsync(request);
        Assert.That(result, Is.EqualTo(appointmentDto));
    }

    [Test]
    public async Task CancelAsync_ShouldReturnFalse_WhenAppointmentDoesNotExist()
    {
        _repositoryMock.Setup(r => r.GetAsync(It.IsAny<Expression<Func<Appointment, bool>>>(), null))
            .ReturnsAsync((Appointment?)null);
        bool result = await _service.CancelAsync(999);
        Assert.That(result, Is.False);
    }

    [Test]
    public async Task CancelAsync_ShouldReturnTrue_WhenAppointmentExists()
    {
        Appointment appointment = new Appointment();
        typeof(Appointment).GetProperty(nameof(Appointment.Id))!.SetValue(appointment, 1);
        _repositoryMock.Setup(r => r.GetAsync(It.IsAny<Expression<Func<Appointment, bool>>>(), null))
            .ReturnsAsync(appointment);
        _repositoryMock.Setup(r => r.DeleteAsync(appointment)).Returns(Task.CompletedTask);
        bool result = await _service.CancelAsync(1);
        Assert.That(result, Is.True);
    }
}