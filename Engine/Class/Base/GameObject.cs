using System.Collections.Generic;

namespace MonoEngine.Class
{
    /// <summary>
    /// A scene graph node that owns components and a transform hierarchy, with global path-based lookup.
    /// </summary>
    public sealed class GameObject : MonoObject
    {
        private static readonly Dictionary<string, GameObject> pathToGameObject = new Dictionary<string, GameObject>();
        private static int nextId = 0;

        private GameObject parent;
        private readonly List<Component> components = new List<Component>();
        private readonly List<GameObject> children = new List<GameObject>(32);
        private string name;
        private string path;

        /// <summary>
        /// The unique instance identifier assigned at construction.
        /// </summary>
        public readonly int InstanceId;

        /// <summary>
        /// Gets or sets the parent of this object in the hierarchy. Re-parenting updates the path and uniqueness of the name.
        /// </summary>
        public GameObject Parent
        {
            get => parent;
            set
            {
                if (parent == value || value == this)
                {
                    return;
                }

                if (value != null && value.IsChildOf(this))
                {
                    return;
                }

                if (parent != null)
                {
                    parent.children.Remove(this);
                    UnregisterSubtree();
                }

                parent = value;
                value?.children.Add(this);

                string parentPath = PathOf(parent);
                string uniqueName = MakeUniqueName(parentPath, name);

                if (uniqueName != name)
                {
                    name = uniqueName;
                }

                RegisterSubtree(parentPath);
            }
        }

        /// <summary>
        /// A read-only view of the direct children of this object.
        /// </summary>
        public IReadOnlyList<GameObject> Childrens => children;

        /// <summary>
        /// Gets or sets the local name. The actual stored name may be suffixed to remain unique under the parent.
        /// </summary>
        public string Name
        {
            get => name;
            set
            {
                string newName = value ?? $"GameObject{InstanceId}";

                if (newName == name)
                {
                    return;
                }

                UnregisterSubtree();
                string uniqueName = MakeUniqueName(PathOf(parent), newName);
                name = uniqueName;
                RegisterSubtree(PathOf(parent));
            }
        }

        /// <summary>
        /// The full hierarchical path of this object, used as the key for global lookup.
        /// </summary>
        public string Path => path;

        public GameObject() : this(null) { }

        public GameObject(string objectName)
        {
            InstanceId = nextId++;
            name = MakeUniqueName(null, objectName);
            RegisterSubtree(null);
        }

        /// <summary>
        /// Finds a GameObject by its full hierarchical path.
        /// </summary>
        public static GameObject Find(string fullPath)
        {
            if (string.IsNullOrWhiteSpace(fullPath))
            {
                return null;
            }

            pathToGameObject.TryGetValue(fullPath, out var go);
            return go;
        }

        /// <summary>
        /// Finds a descendant by a path relative to this object. An empty path returns this object.
        /// </summary>
        public GameObject FindChild(string childName)
        {
            if (string.IsNullOrWhiteSpace(childName))
            {
                return this;
            }

            string target = path == null ? childName : path + "/" + childName;
            pathToGameObject.TryGetValue(target, out var go);
            return go;
        }

        /// <summary>
        /// Returns whether this object is a descendant of the specified object.
        /// </summary>
        public bool IsChildOf(GameObject other)
        {
            if (other == null || parent == null)
            {
                return false;
            }

            for (GameObject p = parent; p != null; p = p.parent)
            {
                if (p == other)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Searches this object and its descendants for the first component of the specified type.
        /// </summary>
        public bool GetComponentInChildren<T>(out T component) where T : Component
        {
            component = GetComponent<T>();

            if (component)
            {
                return true;
            }

            foreach (var child in children)
            {
                if (child.GetComponentInChildren(out component))
                {
                    return true;
                }
            }

            component = null;
            return false;
        }

        /// <summary>
        /// Creates and attaches a new component of the specified type.
        /// </summary>
        public T AddComponent<T>() where T : Component, new()
        {
            T component = new T();
            component.GO = this;
            components.Add(component);
            component.Awake();

            if (component is Transform t)
            {
                t.RecalculateCaches();
                t.PropagateToChildren();
            }

            return component;
        }

        /// <summary>
        /// Gets an existing component of the specified type, or adds a new one if none exists.
        /// </summary>
        public T GetOrAddComponent<T>() where T : Component, new()
        {
            T component = GetComponent<T>();

            if (!component)
            {
                component = AddComponent<T>();
            }

            return component;
        }

        /// <summary>
        /// Gets the first component of the specified type on this object.
        /// </summary>
        public T GetComponent<T>() where T : Component
        {
            foreach (var comp in components)
            {
                if (comp is T t && comp)
                {
                    return t;
                }
            }

            return null;
        }

        /// <summary>
        /// Gets all components of the specified type on this object.
        /// </summary>
        public List<T> GetComponents<T>() where T : Component
        {
            var result = new List<T>();

            foreach (var comp in components)
            {
                if (comp is T t && comp)
                {
                    result.Add(t);
                }
            }

            return result;
        }

        private static string PathOf(GameObject go) => go?.path;

        private static string MakeUniqueName(string parentPath, string desired)
        {
            desired = string.IsNullOrWhiteSpace(desired) ? $"GameObject{nextId}" : desired;

            if (!HasNameInParent(parentPath, desired))
            {
                return desired;
            }

            string candidate = desired + InstanceIdOfScope(nextId);

            if (!HasNameInParent(parentPath, candidate))
            {
                return candidate;
            }

            int n = 1;

            while (HasNameInParent(parentPath, desired + InstanceIdOfScope(nextId) + n))
            {
                n++;
            }

            return desired + InstanceIdOfScope(nextId) + n;
        }

        private static int InstanceIdOfScope(int seed) => seed;

        private static bool HasNameInParent(string parentPath, string childName)
        {
            string key = parentPath == null ? childName : parentPath + "/" + childName;
            return pathToGameObject.ContainsKey(key);
        }

        private void RegisterSubtree(string parentPath)
        {
            path = parentPath == null ? name : parentPath + "/" + name;
            pathToGameObject[path] = this;

            foreach (var child in children)
            {
                child.RegisterSubtree(path);
            }
        }

        private void UnregisterSubtree()
        {
            if (path == null)
            {
                return;
            }

            pathToGameObject.Remove(path);

            foreach (var child in children)
            {
                child.UnregisterSubtree();
            }
        }

        protected override void OnDestroy()
        {
            UnregisterSubtree();

            for (int i = children.Count - 1; i >= 0; i--)
            {
                GameObject child = children[i];
                child.parent = null;
                Transform ct = child.GetComponent<Transform>();

                if (ct)
                {
                    ct.RecalculateCaches();
                    ct.PropagateToChildren();
                }
            }

            children.Clear();

            if (parent)
            {
                parent.children.Remove(this);
                parent = null;
            }

            foreach (var comp in components)
            {
                if (comp)
                {
                    if (comp.Enabled) comp.OnDisable();
                    comp.Destroy();
                }
            }

            components.Clear();
        }
    }
}