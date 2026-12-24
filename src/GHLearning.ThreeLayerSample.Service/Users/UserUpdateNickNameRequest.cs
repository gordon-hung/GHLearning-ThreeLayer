using MediatR;

namespace GHLearning.ThreeLayerSample.Service.Users;

public record UserUpdateNickNameRequest(
	string Account,
	string NickName) : IRequest;
