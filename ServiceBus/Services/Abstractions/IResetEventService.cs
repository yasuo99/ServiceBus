namespace ServiceBus.Services.Abstractions
{
    public interface IResetEventService
    {
        public ManualResetEvent GetResetEvent(Guid id);
        public void Init(Guid id);
        public void Dispose(Guid id);
    }
}
