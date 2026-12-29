using MediatR;

namespace SampleAspireScrutor.Core.ApplicationServices;

public record UserAddRequest(
	string Username,
	string Password) : IRequest<string>;
