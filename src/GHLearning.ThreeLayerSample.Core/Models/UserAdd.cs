using GHLearning.ThreeLayerSample.Core.Enums;

namespace GHLearning.ThreeLayerSample.Core.Models;

public record UserAdd(
	string Account,
	string Password,
	UserStatus Status,
	string NickName,
	DateTimeOffset CreatedAt);
