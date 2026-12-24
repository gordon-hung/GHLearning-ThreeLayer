using System.Net;

namespace GHLearning.ThreeLayerSample.ApiServiceTest;

public sealed class PipelineTest
{
	[Theory]
	[InlineData("/live")]
	[InlineData("/healthz")]
	[InlineData("/api/info")]
	[InlineData("/openapi/v1.json")]
	public async Task Endpoint_Responds(string path)
	{
		using var factory = new IsolatedAppFactory();
		using var client = factory.CreateClient();

		using var response = await client.GetAsync(path);

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
	}

	[Fact]
	public async Task OpenApi_Is_Hidden_Outside_Development()
	{
		using var factory = new IsolatedAppFactory("Production");
		using var client = factory.CreateClient();

		using var response = await client.GetAsync("/openapi/v1.json");

		Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
	}

	[Fact]
	public async Task Info_Does_Not_Expose_Connection_Strings()
	{
		using var factory = new IsolatedAppFactory();
		using var client = factory.CreateClient();

		var info = await client.GetStringAsync("/api/info");

		Assert.DoesNotContain("connectionStrings", info, StringComparison.OrdinalIgnoreCase);
	}
}
