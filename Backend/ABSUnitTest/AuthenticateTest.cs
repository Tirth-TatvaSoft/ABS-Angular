using AppointmentBookingSystemCore.Models;
using AppointmentBookingSystemRepository;
using AppointmentBookingSystemRepository.Implementation;
using Microsoft.EntityFrameworkCore;
namespace ABSUnitTest;

public class UnitTest1
{
    [Theory]
    [InlineData("admin@gmail.com", "Tirth@07", true)]
    [InlineData("customer@gmail.com", "WrongPass", false)]
    [InlineData("customer@gmail.com", "Customer@07", true)]
    [InlineData("wrong@gmail.com", "Tirth@07", false)]
    [InlineData("customer@gmail.com", "", false)]
    [InlineData("", "Tirth@07", false)]
    public async Task Authenticate_ReturnsAuthentication_ForUser(string email, string password, bool expected)
    {

        var options = new DbContextOptionsBuilder<AppointmentBookingSystemDbContext>()
    .UseInMemoryDatabase("TestDb" + Guid.NewGuid())
    .Options;

        using var context = new AppointmentBookingSystemDbContext(options);
        // Arrange: fake appointment list
        context.Users.AddRange(new Users
        {
            UserId = 1,
            Email = "admin@gmail.com",
            IsDeleted = false,
            HashPassword = BCrypt.Net.BCrypt.HashPassword("Tirth@07"),
            Name = "admin",
            PhoneNo = "1234567895",
            Role = "Admin"
        },
        new Users
        {
            UserId = 2,
            Email = "customer@gmail.com",
            IsDeleted = false,
            HashPassword = BCrypt.Net.BCrypt.HashPassword("Customer@07"),
            Name = "Customer",
            PhoneNo = "1234567895",
            Role = "Customer"
        });

        await context.SaveChangesAsync();

        var repo = new LoginRepo(context);

        // Act
        var result = await repo.Authenticate(email, password);

        // Assert
        Assert.Equal(expected, result);
    }
}