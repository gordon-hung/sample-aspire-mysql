using MediatR;
using SampleAspireMySQL.Core.ApplicationServices;

namespace SampleAspireMySQL.Core.ApplicationServices;
public record UserGetRequest(
	string Id) : IRequest<UserInfoResponse?>;
