using System;
using System.Collections.Generic;

namespace UtilSNR.Event
{
    public interface IDomainEvent { }
    
    public static class Events
    {
        private static readonly DomainEventHub hub = new();

        public static void Subscribe<TEvent>(DomainEventHub.EventDelegate<TEvent> listener) where TEvent : struct, IDomainEvent
        {
            hub.Subscribe(listener);
        }

        public static void Unsubscribe<TEvent>(DomainEventHub.EventDelegate<TEvent> listener) where TEvent : struct, IDomainEvent
        {
            hub.Unsubscribe(listener);
        }

        public static void Publish<TEvent>(TEvent data) where TEvent : struct, IDomainEvent
        {
            hub.Publish(data);
        }
        
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay() => hub.Clear();
    }

    public class DomainEventHub
    {
        public delegate void EventDelegate<in T>(T args) where T : IDomainEvent;
        
        private readonly Dictionary<Type, Delegate> events = new();
        
        public void Subscribe<TEvent>(EventDelegate<TEvent> listener) where TEvent : struct, IDomainEvent
        {
            if (listener == null)
                return;

#if UNITY_EDITOR
            UnityEngine.Debug.Assert(
                listener.Method.GetCustomAttributes(typeof(System.Runtime.CompilerServices.CompilerGeneratedAttribute),
                    inherit: false).Length == 0,
                "Anonymous delegates are not supported. (cannot be unregistered afterward) ");
#endif
            
            var eventType = typeof(TEvent);
            if (events.TryGetValue(eventType, out var existingDelegate))
            {
                events[eventType] = Delegate.Combine(existingDelegate, listener);
            }
            else
            {
                events.Add(eventType, listener);
            }
        }

        public void Unsubscribe<TEvent>(EventDelegate<TEvent> listener) where TEvent : struct, IDomainEvent
        {
            var eventType = typeof(TEvent);
            if (!events.TryGetValue(eventType, out var existingDelegate)) 
                return;
            
            var newDelegate = Delegate.Remove(existingDelegate, listener);
            if (newDelegate == null)
            {
                events.Remove(eventType);
            }
            else
            {
                events[eventType] = newDelegate;
            }
        }

        public void Publish<TEvent>(TEvent data) where TEvent : struct, IDomainEvent
        {
            var eventType = typeof(TEvent);
            if (!events.TryGetValue(eventType, out var existingDelegate))
                return;
            
            var callback = (EventDelegate<TEvent>)existingDelegate;
            
#if UNITY_EDITOR || DEBUG

            if (callback == null) 
                return;
            
            foreach (var d in callback.GetInvocationList())
            {
                try
                {
                    (d as EventDelegate<TEvent>)?.Invoke(data);
                }
                catch (Exception e)
                {
                    UnityEngine.Debug.LogException(e);
                }
            }
#else
            callback?.Invoke(data);
#endif
            
        }

        public void Clear()
        {
            events.Clear();
        }
    }
}