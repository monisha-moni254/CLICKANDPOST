using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace UsersApi
{

    public class DeletebackgroundService(ILogger<DeletebackgroundService> logger, IServiceProvider serviceProvider) : BackgroundService
    {


        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {

            logger.LogInformation("Backgorund service  2 started running");

            //var factory = new ConnectionFactory()
            //{

            //    HostName = "localhost",
            //    UserName = "guest",
            //    Password = "guest"
            //};


            using (var scope = serviceProvider.CreateScope())
            {
                var rconnection = scope.ServiceProvider.GetRequiredService<IRabbitMqConnection>();

                using (var connection = await rconnection.GetConnectionAsync())
                {
                    using (var channel = await connection.CreateChannelAsync())
                    {
                        await channel.QueueDeclareAsync(queue: "deleteuser", durable: true, exclusive: false,
                                                 autoDelete: false);

                        var consumer = new AsyncEventingBasicConsumer(channel);
                        //var consumer = new EventingBasicConsumer(channel);
                        consumer.ReceivedAsync += (model, ea) =>
                        {
                            var body = ea.Body.ToArray();
                            var message = Encoding.UTF8.GetString(body);
                            logger.LogInformation("Received UserName {0}", message);


                            return Task.CompletedTask;
                            // await channel.BasicAckAsync(ea.DeliveryTag, false);
                        };
                        await channel.BasicConsumeAsync(queue: "deleteuser",
                                             autoAck: true,
                                             consumer: consumer);



                        try
                        {
                            await Task.Delay(Timeout.Infinite, stoppingToken);
                        }
                        catch (OperationCanceledException)
                        {
                            logger.LogWarning("Background service 2 is stopping via cancellation token.");
                        }
                    }


                    logger.LogInformation("Backgorund service 2 stopped running");
                }



            }

        }

    }
}