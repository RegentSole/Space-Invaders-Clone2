using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceInvaders
{
    public interface IServiceLocator
    {
        T Get<T>();
        void Register<T>(T service);
    }

    public class ServiceLocator : IServiceLocator
    {
        private static ServiceLocator _instance;
        public static ServiceLocator Instance => _instance ??= new ServiceLocator();

        private readonly System.Collections.Generic.Dictionary<System.Type, object> _services = new();

        public T Get<T>()
        {
            if (_services.TryGetValue(typeof(T), out var service))
                return (T)service;

            throw new System.Exception($"Service of type {typeof(T)} not registered");
        }

        public void Register<T>(T service)
        {
            _services[typeof(T)] = service;
        }
    }
}