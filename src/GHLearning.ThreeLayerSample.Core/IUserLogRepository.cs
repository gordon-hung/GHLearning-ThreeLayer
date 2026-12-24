using GHLearning.ThreeLayerSample.Core.Models;

namespace GHLearning.ThreeLayerSample.Core;

public interface IUserLogRepository
{
	Task AddAsync(UserLogAdd source, CancellationToken cancellationToken = default);
}
