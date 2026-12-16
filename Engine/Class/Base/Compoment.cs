using System.Collections.Generic;

namespace MonoEngine.Class
{
    /// <summary>
    /// Base class for anything attached to a GameObject, providing enable/disable state and component access helpers.
    /// </summary>
    public class Component : MonoObject
    {
        /// <summary>
        /// The GameObject this component is attached to.
        /// </summary>
        public GameObject GO;

        private bool enabled = true;

        /// <summary>
        /// Gets or sets whether this component is active. Toggling raises OnEnable or OnDisable.
        /// </summary>
        public bool Enabled
        {
            get => enabled;
            set
            {
                if (enabled == value)
                {
                    return;
                }

                if (value)
                {
                    OnEnable();
                }
                else
                {
                    OnDisable();
                }

                enabled = value;
            }
        }

        /// <summary>
        /// Called by the engine when the component is initialized.
        /// </summary>
        public virtual void Awake() { }

        /// <summary>
        /// Called by the engine when the component transitions from enabled to disabled.
        /// </summary>
        public virtual void OnDisable() { }

        /// <summary>
        /// Called by the engine when the component transitions from disabled to enabled.
        /// </summary>
        public virtual void OnEnable() { }

        /// <summary>
        /// Adds a new component of the specified type to the attached GameObject.
        /// </summary>
        public T AddComponent<T>() where T : Component, new()
        {
            return GO?.AddComponent<T>();
        }

        /// <summary>
        /// Gets a component of the specified type, or adds one if none exists.
        /// </summary>
        public T GetOrAddComponent<T>() where T : Component, new()
        {
            return GO?.GetOrAddComponent<T>();
        }

        /// <summary>
        /// Gets the first component of the specified type on the attached GameObject.
        /// </summary>
        public T GetComponent<T>() where T : Component
        {
            return GO?.GetComponent<T>();
        }

        /// <summary>
        /// Gets all components of the specified type on the attached GameObject.
        /// </summary>
        public List<T> GetComponents<T>() where T : Component
        {
            return GO?.GetComponents<T>();
        }

        /// <summary>
        /// Searches child GameObjects for the first component of the specified type.
        /// </summary>
        public bool GetComponentInChildren<T>(out T component) where T : Component
        {
            component = null;
            return GO?.GetComponentInChildren(out component) ?? false;
        }

        /// <summary>
        /// Finds a child GameObject by path, relative to the attached GameObject.
        /// </summary>
        public GameObject FindChild(string path)
        {
            return GO?.FindChild(path);
        }
    }
}