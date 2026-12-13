using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace jobTracker.worker;

public class Worker(ILogger<Worker> logger, IConfiguration config) : BackgroundService
{
    private const string Queue = "candidatures.creees";

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory { HostName = config["RABBITMQ_HOST"] ?? "localhost" };
        await using var connection = await factory.CreateConnectionAsync(stoppingToken);
        await using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);

        // Même déclaration que côté Java : file durable
        await channel.QueueDeclareAsync(Queue, durable: true, exclusive: false,
            autoDelete: false, cancellationToken: stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += async (_, ea) =>
        {
             var json = Encoding.UTF8.GetString(ea.Body.ToArray());
            var message = CandidatureMessages.Parse(json);
            logger.LogInformation("Nouvelle candidature : {Resume}", CandidatureMessages.Resume(message));
            await channel.BasicAckAsync(ea.DeliveryTag, multiple: false);

        };

        await channel.BasicConsumeAsync(Queue, autoAck: false, consumer: consumer,
            cancellationToken: stoppingToken);

        logger.LogInformation("En écoute sur la file {Queue}", Queue);
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}