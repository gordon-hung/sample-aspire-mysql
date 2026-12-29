using SampleAspireMySQL.Core.Enums;

namespace SampleAspireMySQL.AppRESTful.ViewModels;

public record UserInfoViewModel(
	string Id,
	string Username,
	UserState State,
	DateTimeOffset CreatedAt,
	DateTimeOffset UpdateAt);
