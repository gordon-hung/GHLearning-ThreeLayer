using GHLearning.ThreeLayerSample.Core;
using Microsoft.Extensions.DependencyInjection;

namespace GHLearning.ThreeLayerSample.ApiServiceTest;

public sealed class CoreTest
{
	private const string Key = "0123456789abcdef0123456789abcdef";
	private const string Iv = "0123456789abcdef";

	private readonly ServiceProvider _services = new ServiceCollection().AddCore().AddSingleton(TimeProvider.System).BuildServiceProvider();

	[Fact]
	public void Aes_Round_Trips_Text()
	{
		var sut = _services.GetRequiredService<IAesCryptography>();

		var cipherText = sut.Encrypt("明文 plain text", Key, Iv);

		Assert.DoesNotContain("plain", cipherText);
		Assert.Equal("明文 plain text", sut.Decrypt(cipherText, Key, Iv));
	}

	[Fact]
	public void Password_Hash_Only_Matches_Original_Password()
	{
		var sut = _services.GetRequiredService<IPasswordHasher>();

		var hash = sut.HashPassword("first");

		Assert.True(sut.VerifyPassword("first", hash));
		Assert.False(sut.VerifyPassword("second", hash));
	}

	[Fact]
	public async Task Generators_Return_Usable_Ids()
	{
		var guids = _services.GetRequiredService<ISequentialGuidGenerator>();

		Assert.NotEqual(await guids.NewIdAsync(), await guids.NewIdAsync());
		Assert.Matches("^[0-9a-z]{1,15}$", await _services.GetRequiredService<IUserIdGenerator>().NewIdAsync());
	}
}
