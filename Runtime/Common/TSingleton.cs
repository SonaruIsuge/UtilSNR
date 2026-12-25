using System;

namespace UtilSNR.Common
{
    /// <summary>
    /// Generic thread-safe lazy-initialized pure C# singleton.
    /// The instance is recreated on every play, even when Domain Reload is disabled.
    /// T must have a public or private parameterless constructor.
    /// </summary>
    public abstract class TSingleton<T> where T : class, new()
    {
        private static volatile Lazy<T> lazyInstance = CreateLazy();

        static TSingleton()
        {
            ApplicationState.RegisterReset(() => lazyInstance = CreateLazy());
        }

        /// <summary>
        /// Gets the singleton instance, creating it on first access.
        /// </summary>
        public static T Instance => lazyInstance.Value;

        private static Lazy<T> CreateLazy() => new Lazy<T>(() => new T());
    }
}