namespace GHLearning.ThreeLayerSample.Core;

public interface IUserIdGenerator
{
	Task<string> NewIdAsync(CancellationToken cancellationToken = default);
}
