using System;

namespace Shared.Core.Services
{
    public interface IUpdateDispatcher : IDisposable
    {
        void Add(ITickable tickable);
    }
}
