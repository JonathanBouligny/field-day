using field_day.Api.Controllers;
using field_day.ApplicationCore;
using Microsoft.AspNetCore.Mvc;
using Moq;
using LaunchDarkly.Sdk;
using LaunchDarkly.Sdk.Server.Integrations;
using LaunchDarkly.Sdk.Server;
using LaunchDarkly.Sdk.Server.Interfaces;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace field_day.Api.Tests;

public class FieldDaysControllerTests
{
    // Params accepts true, "one", "two", "trhee" and wraps them up into the one teams varaible
    private static ILdClient FakeLdClient(bool fallthrough, params string[] teams)
    {
        var td = TestData.DataSource();
        // I need variation for all here because it lets me set the value in each place i want
        // Variation works like this in a boolean its 0 - true 1 - false so when we ask for status filter its saying spot 0 false and putting false there

        td.Update(td.Flag("status-filter")
          .IfMatch("role", LdValue.Of("admin")).ThenReturn(true)
          .IfMatch("teamId", teams.Select(LdValue.Of).ToArray()).ThenReturn(true)
          // This fallthrough comes when no rule is matched
          .FallthroughVariation(fallthrough));


        // td.Update(td.Flag("status-filter").VariationForAll(statusFilter));

        // var items = new List<LdValue>();
        // foreach (var team in teams)
        // {
        //     items.Add(LdValue.Of(team));
        // }
        // var teamArray = LdValue.ArrayOf(items.ToArray());

        var teamArray = LdValue.ArrayOf(teams.Select(LdValue.Of).ToArray());
        td.Update(td.Flag("status-filter-teams").Variations(teamArray).VariationForAll(0));

        Configuration config = Configuration.Builder("local-file-only").DataSource(td).Events(Components.NoEvents).Build();
        return new LdClient(config);
    }

    private static void SignIn(ControllerBase controller, string name, string teamId, bool admin = false)
    {
        var claims = new List<Claim> { new(ClaimTypes.Name, name), new("teamId", teamId) };
        if (admin) claims.Add(new(ClaimTypes.Role, "admin"));
        controller.ControllerContext = new ControllerContext
        {
            // {} object initializer () constructor
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "Test")) }
        };
    }

    [Fact]
    public async Task GetFieldDays_ReturnsOk_WithTheServicesList()
    {
        // Arrange - setup all the preconditions inputs and mock objects and environment before config
        var mockService = new Mock<IFieldDayService>();
        mockService.Setup(service => service.GetAllAsync()).ReturnsAsync(new List<FieldDay> { new FieldDay(new DateOnly(1995, 05, 12), FieldDayStatus.Published), new FieldDay(new DateOnly(1993, 11, 30), FieldDayStatus.Published) });

        var controller = new FieldDaysController(mockService.Object, NullLogger<FieldDaysController>.Instance, FakeLdClient(true, "team-a"));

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
        var controller = new FieldDaysController(mockService.Object, NullLogger<FieldDaysController>.Instance, FakeLdClient(true, "team-a"));

        // Act
        var result = await controller.GetFieldDay(Guid.NewGuid());

        // Assert
        // The suffix means carries a body so NotFoundObjectResult would be not found which returned an object vs NotFound is just
        // returns a not found which is what we want here it wont return anything in the notfound.
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetFieldDaysByStatus_ReturnsNotFound_WhenFallthroughIsOff()
    {
        // Arrange
        var mockService = new Mock<IFieldDayService>();
        var controller = new FieldDaysController(mockService.Object, NullLogger<FieldDaysController>.Instance, FakeLdClient(false, "team-a"));
        SignIn(controller, "carol", "team-z");
        // Act
        var result = await controller.GetFieldDaysByStatus(FieldDayStatus.Error);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);

        // This checks whether a call happened on mock NOT the same as assert which checks what value came back
        mockService.Verify(s => s.GetByStatusAsync(It.IsAny<FieldDayStatus>()), Times.Never);
    }

    [Fact]
    public async Task GetFieldDaysByStatus_ReturnsNotFound_WhenTeamIsNotAllowed()
    {
        // arrange
        var mockService = new Mock<IFieldDayService>();
        var controller = new FieldDaysController(mockService.Object, NullLogger<FieldDaysController>.Instance, FakeLdClient(false, "team-a"));
        SignIn(controller, "bob", "team-c");

        // act
        var result = await controller.GetFieldDaysByStatus(FieldDayStatus.Error);

        // assert
        Assert.IsType<NotFoundResult>(result.Result);
        mockService.Verify(service => service.GetByStatusAsync(It.IsAny<FieldDayStatus>()), Times.Never);
    }

    [Fact]
    public async Task GetFieldDaysByStatus_ReturnsOk_WhenAdminRuleMatches()
    {
        // Arrange
        var mockService = new Mock<IFieldDayService>();
        mockService.Setup(service => service.GetByStatusAsync(It.IsAny<FieldDayStatus>())).ReturnsAsync([new FieldDay(new DateOnly(1995, 5, 12), FieldDayStatus.Error)]);
        var controller = new FieldDaysController(mockService.Object, NullLogger<FieldDaysController>.Instance, FakeLdClient(false, "team-a", "team-b"));
        SignIn(controller, "alice", "team-a", admin: true);

        // Act
        var result = await controller.GetFieldDaysByStatus(FieldDayStatus.Error);

        // Assert
        var actionResult = Assert.IsType<OkObjectResult>(result.Result);

        var dataResult = Assert.IsType<List<FieldDay>>(actionResult.Value);

        Assert.Single(dataResult);
    }

    [Fact]
    public async Task GetFieldDaysByStatus_ReturnsOk_WhenTeamRuleMatches()
    {
        // arrange
        var mockService = new Mock<IFieldDayService>();
        mockService.Setup(service => service.GetByStatusAsync(It.IsAny<FieldDayStatus>())).ReturnsAsync([new FieldDay(new DateOnly(1995, 5, 12), FieldDayStatus.Error)]);
        var controller = new FieldDaysController(mockService.Object, NullLogger<FieldDaysController>.Instance, FakeLdClient(false, "team-a", "team-b"));
        SignIn(controller, "alice", "team-a", admin: false);

        // act
        var result = await controller.GetFieldDaysByStatus(FieldDayStatus.Error);

        // assert
        var actionResult = Assert.IsType<OkObjectResult>(result.Result);
        var dataResult = Assert.IsType<List<FieldDay>>(actionResult.Value);

        Assert.Single(dataResult);
    }

    [Fact]
    public async Task GetFieldDaysByStatus_ReturnsNotFound_WhenNoRuleMatches()
    {
        // arrange
        var mockService = new Mock<IFieldDayService>();
        var controller = new FieldDaysController(mockService.Object, NullLogger<FieldDaysController>.Instance, FakeLdClient(false, "team-a", "team-b"));
        SignIn(controller, "alice", "team-z", admin: false);

        // act
        var result = await controller.GetFieldDaysByStatus(FieldDayStatus.Error);

        // assert
        Assert.IsType<NotFoundResult>(result.Result);
        mockService.Verify(service => service.GetByStatusAsync(It.IsAny<FieldDayStatus>()), Times.Never);
    }

    [Theory]
    [InlineData("alice", "team-a", true, true)]
    [InlineData("alice", "team-a", false, true)]
    [InlineData("alice", "team-z", false, false)]
    public async Task GetFieldDaysByStatus_FollowsTheTargetingRules(string name, string teamId, bool admin, bool expectOk)
    {
        // arrange
        var mockService = new Mock<IFieldDayService>();
        mockService.Setup(s => s.GetByStatusAsync(It.IsAny<FieldDayStatus>())).ReturnsAsync([new FieldDay(new DateOnly(1995, 5, 12), FieldDayStatus.Error)]);

        var controller = new FieldDaysController(mockService.Object, NullLogger<FieldDaysController>.Instance, FakeLdClient(false, "team-a", "team-b"));
        SignIn(controller, name, teamId, admin);

        // act
        var result = await controller.GetFieldDaysByStatus(FieldDayStatus.Error);

        // assert
        if (expectOk)
        {
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Single(Assert.IsType<List<FieldDay>>(ok.Value));
        }
        else
        {
            Assert.IsType<NotFoundResult>(result.Result);
            mockService.Verify(s => s.GetByStatusAsync(It.IsAny<FieldDayStatus>()), Times.Never);
        }
    }

}
