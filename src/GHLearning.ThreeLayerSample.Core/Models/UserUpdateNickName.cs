namespace GHLearning.ThreeLayerSample.Core.Models;

public record UserUpdateNickName(
	string Id,
	string NickName,
	DateTimeOffset CreatedAt);
