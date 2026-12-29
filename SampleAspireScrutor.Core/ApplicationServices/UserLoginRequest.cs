using MediatR;

namespace SampleAspireScrutor.Core.ApplicationServices;
public record UserLoginRequest(
	string Username,
	string Password) : IRequest<bool>;
