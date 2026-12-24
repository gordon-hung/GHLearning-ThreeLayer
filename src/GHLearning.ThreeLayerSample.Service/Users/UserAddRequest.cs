using MediatR;

namespace GHLearning.ThreeLayerSample.Service.Users;

public record UserAddRequest(
	string Account,
	string Password,
	string NickName) : IRequest;
