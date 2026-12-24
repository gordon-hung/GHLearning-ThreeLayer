using GHLearning.ThreeLayerSample.Core.Enums;

namespace GHLearning.ThreeLayerSample.Service.Users;

public record UserGetResponse(
string Account,
UserStatus Status,
string NickName);
