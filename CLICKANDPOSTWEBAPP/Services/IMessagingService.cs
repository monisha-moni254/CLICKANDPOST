namespace CLICKANDPOSTWEBAPP.Services
{
    public interface IMessagingService
    {

        public Task SendMessage<T>(T message);
    }
}
