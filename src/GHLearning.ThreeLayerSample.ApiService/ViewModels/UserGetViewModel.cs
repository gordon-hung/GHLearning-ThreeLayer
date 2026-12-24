using GHLearning.ThreeLayerSample.Core.Enums;

namespace GHLearning.ThreeLayerSample.ApiService.ViewModels;

public record UserGetViewModel(
	string Account,
	UserStatus Status,
	string NickName);
