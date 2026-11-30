using System;

namespace cAlgo.Ct.Core
{
    public interface IComponent : IDisposable
    {
        void Initialize();
        void Calculate(int index);
    }
}