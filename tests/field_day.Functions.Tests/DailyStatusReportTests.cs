using field_day.Functions;
using field_day.ApplicationCore;
using Moq;
using LaunchDarkly.Sdk;
using LaunchDarkly.Sdk.Server.Integrations;
using LaunchDarkly.Sdk.Server;
using LaunchDarkly.Sdk.Server.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace field_day.Functions.Tests;

public class DailyStatusReportTests
{
    private static ILdClient FakeLdClient(string version)
    {
        var td = TestData.DataSource();
        td.Update(td.Flag("status-report-template")
            .Variations(LdValue.Of("v1"), LdValue.Of("v2"))
            .VariationForAll(version == "v1" ? 0 : 1));

        var config = Configuration.Builder("local-file-only")
            .DataSource(td)
            .Events(Components.NoEvents)
            .Build();

        return new LdClient(config);
    }

    private static IConfiguration Config(string? recipient) =>
        new Microsoft.Extensions.Configuration.ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["ReportRecipient"] = recipient })
            .Build();

    [Fact]
    public async Task Run_Sends_TEmplateVersion_FromFlag_WithPlaceholdersFillder()
    {
        // Arrange
        var mockService = new Mock<IFieldDayService>();
        var a = new FieldDay(new DateOnly(1995, 5, 12), FieldDayStatus.Error);
        var b = new FieldDay(new DateOnly(1995, 5, 12), FieldDayStatus.Error);

        mockService.Setup(service => service.GetByStatusAsync(FieldDayStatus.Error)).ReturnsAsync([a, b]);

        var mockStore = new Mock<ITemplateStore>();
        mockStore.Setup(service => service.GetAsync("status-report", "v2")).ReturnsAsync("{Count} errors: {Ids}");
        var mockEmail = new Mock<IEmailSender>();

        var sut = new DailyStatusReport(mockService.Object, mockEmail.Object, Microsoft.Extensions.Logging.Abstractions.NullLogger<DailyStatusReport>.Instance, Config("ops@example.com"), mockStore.Object, FakeLdClient("v2"));

        // Act 

        await sut.Run(null!);

        mockEmail.Verify(e => e.SendAsync("ops@example.com", "Number of errors 2", $"2 errors: {a.id},{b.id}"), Times.Once);

    }

    [Fact]
    public async Task Run_Throws_WhenRecipientIsNotConfigured()
    {
        var mockService = new Mock<IFieldDayService>();
        var sut = new DailyStatusReport(
            mockService.Object,
            Mock.Of<IEmailSender>(),
            NullLogger<DailyStatusReport>.Instance,
            Config(null),
            Mock.Of<ITemplateStore>(),
            FakeLdClient("v1")
        );

        await Assert.ThrowsAsync<InvalidOperationException>(() => sut.Run(null!));

        mockService.Verify(s => s.GetByStatusAsync(It.IsAny<FieldDayStatus>()), Times.Never);
    }
}