using SampleAspireScrutor.Core;

using Microsoft.Extensions.DependencyInjection;

using MongoDB.Driver;

using NSubstitute;

using StackExchange.Redis;

namespace SampleAspireScrutor.Repositories.UnitTest;

public class ServiceCollectionExtensionsUnitTest
{
	[Fact]
	public void AddSampleAspireScrutorRepository_DecoratesMongoRepositoryWithRedisCaches()
	{
		var mongoClient = Substitute.For<IMongoClient>();
		var database = Substitute.For<IDatabase>();
		using var provider = new ServiceCollection()
			.AddLogging()
			.AddSampleAspireScrutorRepository(_ => mongoClient, _ => database)
			.BuildServiceProvider();

		var repository = provider.GetRequiredService<IUserRepository>();

		// Outermost decorator is registered last: GetId cache -> Get cache -> MongoDB repository.
		Assert.IsType<UserRedisCacheGetIdRepository>(repository);
		Assert.IsType<PasswordHasher>(provider.GetRequiredService<IPasswordHasher>());
		Assert.IsType<UserIdGenerator>(provider.GetRequiredService<IUserIdGenerator>());
		Assert.Same(TimeProvider.System, provider.GetRequiredService<TimeProvider>());
	}
}
