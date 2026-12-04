using TrainingPipeline.Models;

namespace TrainingPipeline.Stages;

public interface IPipelineStage
{
    string Name { get; }
    Task ExecuteAsync(PipelineContext context, CancellationToken cancellationToken);
}
