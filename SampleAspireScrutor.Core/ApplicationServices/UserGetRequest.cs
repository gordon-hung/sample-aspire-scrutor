using MediatR;

namespace SampleAspireScrutor.Core.ApplicationServices;
public record UserGetRequest(
	string Id) : IRequest<UserInfoResponse?>;
