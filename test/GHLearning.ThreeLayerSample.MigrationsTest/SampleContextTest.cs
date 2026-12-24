using GHLearning.ThreeLayerSample.Migrations.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GHLearning.ThreeLayerSample.MigrationsTest;

/// <summary>
/// Works on the model and the generated SQL only; the server version is fixed so no connection is ever opened.
/// </summary>
public sealed class SampleContextTest
{
	private static SampleContext CreateContext()
		=> new(new DbContextOptionsBuilder<SampleContext>()
			.UseMySql("Server=mysql.invalid;Database=sample;", ServerVersion.Parse("8.0.36-mysql"))
			.Options);

	[Fact]
	public void Migrations_Create_Every_Table()
	{
		using var context = CreateContext();

		var script = context.GetService<IMigrator>().GenerateScript();

		foreach (var table in new[] { "users", "user_infos", "user_logs", "user_statuses", "user_vip_levels" })
		{
			Assert.Contains($"CREATE TABLE `{table}`", script);
		}
	}

	[Fact]
	public void Migrations_Can_Be_Rolled_Back()
	{
		using var context = CreateContext();

		var script = context.GetService<IMigrator>().GenerateScript(context.Database.GetMigrations().Last(), Migration.InitialDatabase);

		Assert.Contains("DROP TABLE `users`", script);
	}

	[Fact]
	public void Model_Has_No_Changes_Missing_From_Migrations()
	{
		using var context = CreateContext();

		Assert.False(context.Database.HasPendingModelChanges());
	}

	[Fact]
	public void Related_Entities_Are_Linked_To_User()
	{
		using var context = CreateContext();
		var user = new User { Id = "id", Account = "account", Password = "hash", CreatedAt = DateTime.UnixEpoch, UpdatedAt = DateTime.UnixEpoch };
		context.Users.Add(user);

		context.UserInfos.Add(new UserInfo { UserId = "id", NickName = "nick" });
		context.UserStatuses.Add(new UserStatus { UserId = "id", Status = 1 });
		context.UserVipLevels.Add(new UserVipLevel { UserId = "id", VipLevel = 2 });
		context.UserLogs.Add(new UserLog { Id = Guid.NewGuid(), UserId = "id", Event = "Created", Description = "log", CreatedAt = DateTime.UnixEpoch });

		Assert.Equal("nick", user.UserInfo?.NickName);
		Assert.Equal((byte)1, user.UserStatus!.Status);
		Assert.Equal((byte)2, user.UserVipLevel!.VipLevel);
		Assert.Same(user, Assert.Single(user.UserLogs).User);
	}
}
