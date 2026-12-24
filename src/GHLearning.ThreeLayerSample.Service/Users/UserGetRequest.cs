using MediatR;

namespace GHLearning.ThreeLayerSample.Service.Users;

public record UserGetRequest(
	string Account) : IRequest<UserGetResponse?>;
