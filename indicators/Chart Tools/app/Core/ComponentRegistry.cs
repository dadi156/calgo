using System;
using System.Collections.Generic;

namespace cAlgo.Ct.Core
{
    // Add() order = Initialize/Calculate order; Dispose runs in reverse.
    public sealed class ComponentRegistry : IDisposable
    {
        private readonly List<IComponent> _components = new List<IComponent>();
        private readonly Action<string> _log;

        public ComponentRegistry(Action<string> log = null)
        {
            _log = log;
        }

        public void Add(IComponent component)
        {
            _components.Add(component);
        }

        public void Initialize()
        {
            for (int i = 0; i < _components.Count; i++)
                _components[i].Initialize();
        }

        public void Calculate(int index)
        {
            for (int i = 0; i < _components.Count; i++)
                _components[i].Calculate(index);
        }

        public void Dispose()
        {
            for (int i = _components.Count - 1; i >= 0; i--)
            {
                try { _components[i].Dispose(); }
                catch (Exception ex)
                {
                    _log?.Invoke($"[{_components[i].GetType().Name}] Dispose error: {ex.Message}");
                }
            }
            _components.Clear();
        }
    }
}