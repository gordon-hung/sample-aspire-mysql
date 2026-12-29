using SampleAspireMySQL.Core.Enums;

namespace SampleAspireMySQL.Core.Models;
public record UserInfo(
	string Id,
	string Username,
	string Password,
	UserState State,
	DateTimeOffset CreatedAt,
	DateTimeOffset UpdateAt);
