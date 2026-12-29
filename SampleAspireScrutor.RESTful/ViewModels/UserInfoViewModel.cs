using SampleAspireScrutor.Core.Enums;

namespace SampleAspireScrutor.RESTful.ViewModels;

public record UserInfoViewModel(
	string Id,
	string Username,
	UserState State,
	DateTimeOffset CreatedAt,
	DateTimeOffset UpdateAt);
