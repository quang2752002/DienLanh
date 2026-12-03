using System;
using System.Threading;
using System.Threading.Tasks;

namespace Dms.Application.Interfaces
{
    public interface IBackgroundTaskQueue
    {
        ValueTask EnqueueAsync(Func<IServiceProvider, CancellationToken, Task> workItem, CancellationToken cancellationToken = default);
        ValueTask<Func<IServiceProvider, CancellationToken, Task>> DequeueAsync(CancellationToken cancellationToken);
    }
}
