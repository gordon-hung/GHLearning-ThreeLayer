namespace GHLearning.ThreeLayerSample.Core;

public interface ISequentialGuidGenerator
{
	Task<Guid> NewIdAsync(CancellationToken cancellationToken = default);
}
