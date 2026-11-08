using field_day.Api.Controllers;
using field_day.ApplicationCore;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace field_day.Api.Tests;

public class FieldDayControllerTests
{
    [Fact]
    public async Task GetFieldDays_ReturnsOk_WithTheServicesList()
    {
        // Arrange - setup all the preconditions inputs and mock objects and environment before config
        var mockService = new Mock<IFieldDayService>();
        mockService.Setup(service => service.GetAllAsync()).ReturnsAsync(new List<FieldDay> { new FieldDay(new DateOnly(1995, 05, 12), FieldDayStatus.Published), new FieldDay(new DateOnly(1993, 11, 30), FieldDayStatus.Published) });

        var controller = new FieldDaysController(mockService.Object, Microsoft.Extensions.Logging.Abstractions.NullLogger<FieldDaysController>.Instance);

        // act - execute the target method function or abi behavior under test idealy focused on a single action
        var result = await controller.GetFieldDays();

        // assert - verify that the actual output or side effect matches the expected result using framework assertion methods
        // We say OkObjectResult because object suffix means a body and in this OK we should have a body.
        var actionResult = Assert.IsType<OkObjectResult>(result.Result);

        var dataResult = Assert.IsType<List<FieldDay>>(actionResult.Value);

        Assert.Equal(2, dataResult.Count);
    }

    [Fact]
    public async Task GetFieldDay_ReturnsNotFound_WhenServiceReturnsNull()
    {
        // Arrange
        var mockService = new Mock<IFieldDayService>();
        mockService.Setup(service => service.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((FieldDay?)null);

        var controller = new FieldDaysController(mockService.Object, Microsoft.Extensions.Logging.Abstractions.NullLogger<FieldDaysController>.Instance);

        // Act
        var result = await controller.GetFieldDay(Guid.NewGuid());

        // Assert
        // The suffix means carries a body so NotFoundObjectResult would be not found which returned an object vs NotFound is just
        // returns a not found which is what we want here it wont return anything in the notfound.
        Assert.IsType<NotFoundResult>(result.Result);

    }
}
