namespace GHLearning.ThreeLayerSample.Core;

internal class SequentialGuidGenerator : ISequentialGuidGenerator
{
	public Task<Guid> NewIdAsync(CancellationToken cancellationToken = default) => Task.FromResult(SequentialGuid.GuidV7.NewGuid());
}
