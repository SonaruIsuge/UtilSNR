using System;
using System.Collections.Generic;
using UnityEngine;

namespace UtilSNR.Common
{
    /// <summary>
    /// Static state shared by all singletons.
    /// RuntimeInitializeOnLoadMethod does not work inside generic classes, so the generic singletons
    /// rely on this class to reset their state on every play, even when Domain Reload is disabled.
    /// </summary>
    internal static class ApplicationState
    {
        private static readonly List<Action> resetActions = new List<Action>();

        /// <summary>
        /// True from the moment the application starts quitting (or the Editor exits Play Mode).
        /// </summary>
        public static bool IsQuitting { get; private set; }

        /// <summary>
        /// Registers an action that is invoked every time the Editor enters Play Mode.
        /// </summary>
        public static void RegisterReset(Action reset)
        {
            lock (resetActions)
            {
                resetActions.Add(reset);
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay()
        {
            IsQuitting = false;

            // The subscription may survive from the previous play, so remove it first.
            Application.quitting -= OnQuitting;
            Application.quitting += OnQuitting;

#if UNITY_EDITOR
            // A player always starts with fresh statics; only the Editor can keep old ones.
            lock (resetActions)
            {
                foreach (var reset in resetActions)
                    reset();
            }
#endif
        }

        private static void OnQuitting() => IsQuitting = true;
    }
}
