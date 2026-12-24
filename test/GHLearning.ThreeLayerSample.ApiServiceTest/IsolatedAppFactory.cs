using GHLearning.ThreeLayerSample.ApiService.Controllers;
using GHLearning.ThreeLayerSample.Repository.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GHLearning.ThreeLayerSample.ApiServiceTest;

/// <summary>
/// Hosts the real startup pipeline in memory. MySQL is replaced by a database that only exists inside this process.
/// </summary>
public sealed class IsolatedAppFactory(string environment = "Development", string seedUserPassword = "seed-password") : WebApplicationFactory<UsersController>
{
	private readonly string _databaseName = Guid.NewGuid().ToString();

	protected override void ConfigureWebHost(IWebHostBuilder builder)
		=> builder
			.UseEnvironment(environment)
			.UseSetting("SeedUserPassword", seedUserPassword)
			.UseSetting("ConnectionStrings:MySql", "Server=mysql.invalid;Database=sample;")
			.ConfigureTestServices(services =>
			{
				// Drops the MySQL setup, which would open a connection to detect the server version.
				services.RemoveAll<IDbContextOptionsConfiguration<SampleContext>>();
				services.ConfigureDbContext<SampleContext>(
					options => options
						.UseInMemoryDatabase(_databaseName)
						.ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning)),
					ServiceLifetime.Singleton);
			});
}
