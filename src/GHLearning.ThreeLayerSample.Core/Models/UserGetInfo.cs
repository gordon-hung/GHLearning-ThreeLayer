using GHLearning.ThreeLayerSample.Core.Enums;

namespace GHLearning.ThreeLayerSample.Core.Models;

public record UserGetInfo(
	string Id,
	string Account,
	string Password,
	UserStatus Status,
	string NickName);
