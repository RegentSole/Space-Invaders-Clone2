using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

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

        private readonly Dictionary<Type, object> _services = new();

        public T Get<T>()
        {
            Type serviceType = typeof(T);
            if (_services.TryGetValue(serviceType, out var service))
                return (T)service;

            throw new Exception($"Service of type {serviceType} not registered");
        }

        public void Register<T>(T service)
        {
            _services[typeof(T)] = service;
        }
    }
}