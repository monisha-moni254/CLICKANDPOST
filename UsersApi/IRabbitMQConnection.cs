using RabbitMQ.Client;

namespace UsersApi
{
    public interface IRabbitMqConnection : IDisposable
    {
        Task<IConnection> GetConnectionAsync();
    }
}
