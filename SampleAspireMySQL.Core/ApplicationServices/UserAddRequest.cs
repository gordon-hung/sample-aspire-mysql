using MediatR;

namespace SampleAspireMySQL.Core.ApplicationServices;
public record UserAddRequest(
	string Username,
	string Password) : IRequest<string>;
