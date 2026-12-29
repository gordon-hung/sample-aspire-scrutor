using MediatR;

namespace SampleAspireScrutor.Core.ApplicationServices;
public record UserGetByUsernameRequest(
	string Username) : IRequest<UserInfoResponse?>;
