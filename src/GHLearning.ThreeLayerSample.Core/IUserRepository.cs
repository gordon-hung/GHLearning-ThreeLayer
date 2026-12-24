using GHLearning.ThreeLayerSample.Core.Models;

namespace GHLearning.ThreeLayerSample.Core;

public interface IUserRepository
{
	Task<UserGetInfo?> GetUserAsync(string account, CancellationToken cancellationToken = default);

	Task<string> AddAync(UserAdd source, CancellationToken cancellationToken = default);

	Task UpdateNickNameAync(UserUpdateNickName source, CancellationToken cancellationToken = default);
}
