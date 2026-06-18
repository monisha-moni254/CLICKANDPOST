using RabbitMQ.Client;
using System.Text;

namespace CLICKANDPOSTWEBAPP.Services
{
    public class MessagingService:IMessagingService
    {
        public MessagingService() { }

        public async Task SendMessage<T>(T message)
        {
            var factory = new ConnectionFactory()
            {
                HostName = "localhost",
                UserName = "guest",
                Password = "guest",
                VirtualHost = "/"
            };

            using var conn=await factory.CreateConnectionAsync();

            using var channel =await conn.CreateChannelAsync();

            await channel.QueueDeclareAsync(queue: "msgqueue1", durable: true, exclusive: false, autoDelete: false);

            string msgtosend = "vhsvasbfja ";
            var body=Encoding.UTF8.GetBytes(msgtosend);

            await channel.BasicPublishAsync(exchange: string.Empty, routingKey: "msgqueue1", body: body);
        }
    }
}
