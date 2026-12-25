using UnityEngine;

namespace UtilSNR.Common
{
    public class TSingletonBehaviour<T> : MonoBehaviour where T : MonoBehaviour
    {
        private static T instance = null;

        /// <summary>
        /// Get the existing instance if it exists, but do not create a new one. (May be null)
        /// </summary>
        protected static T ExistingInstance => instance;

        /// <summary>
        /// Get the singleton instance, automatically finding or creating a new GameObject if it doesn't exist
        /// </summary>
        public static T Instance => GetInstance();

        private static T GetInstance()
        {
            if (ApplicationState.IsQuitting)
                return null;

            if (instance == null)
            {
                instance = FindAnyObjectByType<T>();
                if (instance == null)
                {
                    var obj = new GameObject(typeof(T).Name);
                    instance = obj.AddComponent<T>();
                }
            }
            return instance;
        }

        protected virtual void Awake()
        {
            if (instance == null)
            {
                instance = this as T;
                DontDestroyOnLoad(transform.root.gameObject);
            }
            else if (instance != this)
            {
                Destroy(this.gameObject);
            }
        }

        protected virtual void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }

        /// <summary>
        /// Does nothing; quitting is tracked by ApplicationState. Kept so existing overrides still compile.
        /// </summary>
        protected virtual void OnApplicationQuit() { }
    }
}