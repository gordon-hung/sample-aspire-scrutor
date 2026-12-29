using SampleAspireScrutor.Core.ApplicationServices;

using MediatR;

using Microsoft.Extensions.DependencyInjection;

namespace SampleAspireScrutor.Core.UnitTest.DependencyInjection;

public class ServiceCollectionExtensionsUnitTest
{
	[Fact]
	public void AddSampleAspireScrutorCore_RegistersMediatorAndHandlers()
	{
		var services = new ServiceCollection().AddSampleAspireScrutorCore();

		Assert.Contains(services, d => d.ServiceType == typeof(IMediator));
		Assert.Contains(services, d => d.ServiceType == typeof(IRequestHandler<UserAddRequest, string>));
		Assert.Contains(services, d => d.ServiceType == typeof(IRequestHandler<UserGetRequest, UserInfoResponse?>));
		Assert.Contains(services, d => d.ServiceType == typeof(IRequestHandler<UserGetByUsernameRequest, UserInfoResponse?>));
		Assert.Contains(services, d => d.ServiceType == typeof(IRequestHandler<UserLoginRequest, bool>));
		Assert.Contains(services, d => d.ServiceType == typeof(IRequestHandler<UserUpdatePasswordRequest>));
	}
}
