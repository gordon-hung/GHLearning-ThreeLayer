using System.ComponentModel.DataAnnotations;

namespace GHLearning.ThreeLayerSample.ApiService.ViewModels;

public record UserUpdateNickNameViewModel
{
	[Required]
	public string NickName { get; init; } = default!;
}
