using field_day.Api.Controllers;
using field_day.ApplicationCore;
using Microsoft.AspNetCore.Mvc;
using Moq;
using LaunchDarkly.Sdk;
using LaunchDarkly.Sdk.Server.Integrations;
using LaunchDarkly.Sdk.Server;
using LaunchDarkly.Sdk.Server.Interfaces;

namespace field_day.Api.Tests;

public class FieldDayControllerTests
{
    private static ILdClient FakeLdClient(bool statusFilter)
    {
        var td = TestData.DataSource();
        td.Update(td.Flag("status-filter").VariationForAll(statusFilter));
        Configuration config = Configuration.Builder("local-file-only").DataSource(td).Events(Components.NoEvents).Build();
        return new LdClient(config);
    }

    [Fact]
    public async Task GetFieldDays_ReturnsOk_WithTheServicesList()
    {
        // Arrange - setup all the preconditions inputs and mock objects and environment before config
        var mockService = new Mock<IFieldDayService>();
        mockService.Setup(service => service.GetAllAsync()).ReturnsAsync(new List<FieldDay> { new FieldDay(new DateOnly(1995, 05, 12), FieldDayStatus.Published), new FieldDay(new DateOnly(1993, 11, 30), FieldDayStatus.Published) });

        var controller = new FieldDaysController(mockService.Object, Microsoft.Extensions.Logging.Abstractions.NullLogger<FieldDaysController>.Instance, FakeLdClient(true));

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


        var controller = new FieldDaysController(mockService.Object, Microsoft.Extensions.Logging.Abstractions.NullLogger<FieldDaysController>.Instance, FakeLdClient(true));

        // Act
        var result = await controller.GetFieldDay(Guid.NewGuid());

        // Assert
        // The suffix means carries a body so NotFoundObjectResult would be not found which returned an object vs NotFound is just
        // returns a not found which is what we want here it wont return anything in the notfound.
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetFieldDaysByStatus_ReturnsNotFound_WhenFlagIsOff()
    {
        // Arrange
        var mockService = new Mock<IFieldDayService>();
        var controller = new FieldDaysController(mockService.Object, Microsoft.Extensions.Logging.Abstractions.NullLogger<FieldDaysController>.Instance, FakeLdClient(false));

        // Act
        var result = await controller.GetFieldDaysByStatus(FieldDayStatus.Error);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);

        // This checks whether a call happened on mock NOT the same as assert which checks what value came back
        mockService.Verify(s => s.GetByStatusAsync(It.IsAny<FieldDayStatus>()), Times.Never);
    }
}
