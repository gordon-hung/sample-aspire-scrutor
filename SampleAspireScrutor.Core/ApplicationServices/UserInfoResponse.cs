using SampleAspireScrutor.Core.Enums;

namespace SampleAspireScrutor.Core.ApplicationServices;
public record UserInfoResponse(
	string Id,
	string Username,
	UserState State,
	DateTimeOffset CreatedAt,
	DateTimeOffset UpdateAt);
