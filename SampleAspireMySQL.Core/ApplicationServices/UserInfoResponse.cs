using SampleAspireMySQL.Core.Enums;

namespace SampleAspireMySQL.Core.ApplicationServices;
public record UserInfoResponse(
	string Id,
	string Username,
	UserState State,
	DateTimeOffset CreatedAt,
	DateTimeOffset UpdateAt);
