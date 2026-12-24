using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using GHLearning.ThreeLayerSample.Core;
using GHLearning.ThreeLayerSample.Repository.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GHLearning.ThreeLayerSample.ApiServiceTest;

public sealed class UsersControllerTest : IDisposable
{
	private readonly IsolatedAppFactory _factory = new();
	private readonly HttpClient _client;

	public UsersControllerTest() => _client = _factory.CreateClient();

	public void Dispose()
	{
		_client.Dispose();
		_factory.Dispose();
	}

	[Theory]
	[InlineData("gordon", "Gordon Hung")]
	[InlineData("andy", "Andy Lin")]
	public async Task Startup_Seeds_Default_Users(string account, string nickName)
	{
		var user = await _client.GetFromJsonAsync<JsonElement>($"/api/users/{account}");

		Assert.Equal(account, user.GetProperty("account").GetString());
		Assert.Equal(nickName, user.GetProperty("nickName").GetString());
		Assert.Equal("Activity", user.GetProperty("status").GetString());
	}

	[Fact]
	public async Task Startup_Does_Not_Seed_Users_Without_Password()
	{
		using var factory = new IsolatedAppFactory(seedUserPassword: string.Empty);
		using var client = factory.CreateClient();

		using var context = factory.Services.GetRequiredService<IDbContextFactory<SampleContext>>().CreateDbContext();

		Assert.Equal(0, await context.Users.CountAsync());
	}

	[Fact]
	public async Task Add_Stores_User_With_Hashed_Password_And_Log()
	{
		using var response = await _client.PostAsJsonAsync("/api/users", new { Account = "Tester", Password = "plain-text", NickName = "Test User" });

		response.EnsureSuccessStatusCode();
		using var context = CreateContext();
		var user = await context.Users.SingleAsync(x => x.Account == "tester");
		Assert.NotEqual("plain-text", user.Password);
		Assert.True(_factory.Services.GetRequiredService<IPasswordHasher>().VerifyPassword("plain-text", user.Password));
		Assert.Equal("Created", (await context.UserLogs.SingleAsync(x => x.UserId == user.Id)).Event);
	}

	[Theory]
	[InlineData(null, "password", "nick")]
	[InlineData("account", null, "nick")]
	[InlineData("account", "password", null)]
	public async Task Add_Rejects_Missing_Fields(string? account, string? password, string? nickName)
	{
		using var response = await _client.PostAsJsonAsync("/api/users", new { Account = account, Password = password, NickName = nickName });

		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
	}

	[Fact]
	public async Task Get_Unknown_Account_Returns_No_User()
	{
		using var response = await _client.GetAsync("/api/users/nobody");

		Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
	}

	[Fact]
	public async Task Update_NickName_Changes_User_And_Writes_Log()
	{
		using var response = await _client.PatchAsJsonAsync("/api/users/gordon/nickname", new { NickName = "New Name" });

		response.EnsureSuccessStatusCode();
		var user = await _client.GetFromJsonAsync<JsonElement>("/api/users/gordon");
		Assert.Equal("New Name", user.GetProperty("nickName").GetString());
		using var context = CreateContext();
		Assert.Equal(1, await context.UserLogs.CountAsync(x => x.Event == "UpdateNickName"));
	}

	private SampleContext CreateContext()
		=> _factory.Services.GetRequiredService<IDbContextFactory<SampleContext>>().CreateDbContext();
}
