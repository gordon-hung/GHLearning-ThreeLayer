using GHLearning.ThreeLayerSample.Core.Enums;

namespace GHLearning.ThreeLayerSample.Core.Models;

public record UserLogAdd(
	string UserId,
	UserLogEvent Event,
	string Description,
	DateTimeOffset CreatedAt);
