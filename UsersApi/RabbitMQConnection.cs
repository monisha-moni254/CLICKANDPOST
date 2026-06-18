
using RabbitMQ.Client;


namespace UsersApi
{
    
        public class RabbitMqConnection : IRabbitMqConnection
    {
        private readonly ConnectionFactory _factory;
        private IConnection? _connection;
        private readonly SemaphoreSlim _connectionLock = new(1, 1);

        public RabbitMqConnection(IConfiguration config)
        {
            _factory = new ConnectionFactory
            {
                HostName = "localhost",
                UserName = "guest",
                Password = "guest"
            };
        }

        public async Task<IConnection> GetConnectionAsync()
        {
            if (_connection != null && _connection.IsOpen) return _connection;

            await _connectionLock.WaitAsync();
            try
            {
                if (_connection == null || !_connection.IsOpen)
                {
                    _connection = await _factory.CreateConnectionAsync();
                }
                return _connection;
            }
            finally
            {
                _connectionLock.Release();
            }
        }

        public void Dispose() => _connection?.Dispose();
    }

}
