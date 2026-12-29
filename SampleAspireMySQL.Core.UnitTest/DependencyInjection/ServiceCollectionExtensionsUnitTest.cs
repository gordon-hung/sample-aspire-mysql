using SampleAspireMySQL.Core.ApplicationServices;

using MediatR;

using Microsoft.Extensions.DependencyInjection;

namespace SampleAspireMySQL.Core.UnitTest.DependencyInjection;

public class ServiceCollectionExtensionsUnitTest
{
	[Fact]
	public void AddSampleAspireMySQLCore_RegistersMediatorAndHandlers()
	{
		var services = new ServiceCollection().AddSampleAspireMySQLCore();

		Assert.Contains(services, d => d.ServiceType == typeof(IMediator));
		Assert.Contains(services, d => d.ServiceType == typeof(IRequestHandler<UserAddRequest, string>));
		Assert.Contains(services, d => d.ServiceType == typeof(IRequestHandler<UserGetRequest, UserInfoResponse?>));
		Assert.Contains(services, d => d.ServiceType == typeof(IRequestHandler<UserGetByUsernameRequest, UserInfoResponse?>));
	}
}
