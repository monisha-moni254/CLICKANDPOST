using RabbitMQ.Client;
using System.Text;

namespace CLICKANDPOSTWEBAPP.Services
{
    public class DeleteService : IDeleteService
    {

        public DeleteService() { }

        public async Task SendUserName(string UserName)
        {
            var factory = new ConnectionFactory()
            {
                HostName = "localhost",
                UserName = "guest",
                Password = "guest",
                VirtualHost = "/"
            };

            using var conn = await factory.CreateConnectionAsync();

            using var channel = await conn.CreateChannelAsync();

            await channel.QueueDeclareAsync(queue: "deleteuser", durable: true, exclusive: false, autoDelete: false);

            string msgtosend = UserName;
            var body = Encoding.UTF8.GetBytes(msgtosend);

            await channel.BasicPublishAsync(exchange: string.Empty, routingKey: "deleteuser", body: body);
        }
    }

}