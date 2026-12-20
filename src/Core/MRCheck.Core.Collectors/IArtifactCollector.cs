namespace MRCheck.Core.Collectors;

public interface IArtifactCollector
{
	string TaskId { get; }

	object Collect(CollectionContext context);
}
