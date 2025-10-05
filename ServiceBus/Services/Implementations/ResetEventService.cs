using ServiceBus.Services.Abstractions;
using System.Collections.Concurrent;

namespace ServiceBus.Services.Implementations
{
    public static class ResetEventService
    {
        private volatile static ConcurrentDictionary<Guid, ManualResetEvent> resetEvents = new ConcurrentDictionary<Guid, ManualResetEvent>();

        public static void Dispose(Guid id)
        {
            resetEvents.TryRemove(id, out _);
        }

        public static ManualResetEvent GetResetEvent(Guid id)
        {
            if(resetEvents.TryGetValue(id, out var result)) { return result; }
            return null;
        }

        public static void Init(Guid id)
        {
            ManualResetEvent resetEvent = new ManualResetEvent(initialState: true);
            resetEvents.TryAdd(id, resetEvent);
        }
    }
}
