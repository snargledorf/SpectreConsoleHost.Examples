using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Spectre.Console.Cli;
using Spectre.Console.Builder;

SpectreConsoleHostBuilder builder = SpectreConsoleHost.CreateBuilder(args);

builder.Configurator.AddCommand<CommandThatWaitsForCancellation>("waitforcancellation");

await builder.Build().RunAsync();

public class CommandThatWaitsForCancellation(ILogger<CommandThatWaitsForCancellation> logger) : AsyncCommand
{
    private readonly SemaphoreSlim _semaphore = new(0, 1);
    
    protected override async Task<int> ExecuteAsync(CommandContext context, CancellationToken cancellationToken)
    {
        try
        {
            logger.LogInformation("Waiting for application stop request");
            await _semaphore.WaitAsync(cancellationToken);
        }
        catch (OperationCanceledException ex)
        {
            logger.LogInformation(ex, "Cancellation received!");
        }

        logger.LogInformation("Returning exit code 0");
        return 0;
    }
}