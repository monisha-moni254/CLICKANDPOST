using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace UsersApi
{
    public class MessageConsumer(ILogger<MessageConsumer> logger ): BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {

            logger.LogInformation("Backgorund service started running");

            var factory = new ConnectionFactory(){
                
                HostName = "localhost", 
                UserName = "guest",
                Password = "guest" 
                 };

            using (var connection = await factory.CreateConnectionAsync())
            {
                using (var channel = await connection.CreateChannelAsync())
                {
                    await channel.QueueDeclareAsync(queue: "msgqueue1",durable: true,exclusive: false,
                                             autoDelete: false);

                    var consumer = new AsyncEventingBasicConsumer(channel);
                    //var consumer = new EventingBasicConsumer(channel);
                    consumer.ReceivedAsync +=  (model, ea) =>
                                {
                                    var body = ea.Body.ToArray();
                                    var message = Encoding.UTF8.GetString(body);
                                    logger.LogInformation("Received message: {message}", message);
                                    return Task.CompletedTask;
                                    // await channel.BasicAckAsync(ea.DeliveryTag, false);
                                };
                    await channel.BasicConsumeAsync(queue: "msgqueue1",
                                         autoAck: true,
                                         consumer: consumer);

                    try
                    {
                        await Task.Delay(Timeout.Infinite, stoppingToken);
                    }
                    catch (OperationCanceledException)
                    {
                        logger.LogWarning("Background service is stopping via cancellation token.");
                    }
                }     
            }
           
            logger.LogInformation("Backgorund service stopped running");
        }

         

    }


}
