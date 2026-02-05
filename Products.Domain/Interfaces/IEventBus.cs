using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
namespace Products.Domain.Interfaces
{
    public interface IEventBus
    {
        Task Publish<T>(T message, CancellationToken cancellationToken = default) where T : class;
    }
}