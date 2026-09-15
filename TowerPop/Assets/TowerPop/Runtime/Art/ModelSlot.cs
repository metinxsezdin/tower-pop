using System.Collections.Generic;
using UnityEngine;

namespace TowerPop
{
    /// Değiştirilebilir model kökü. Oyun kodu yalnızca Part(ad) ile konuşur;
    /// gerçek model aynı adlı düğümleri taşıdığı sürece kod değişmez.
    public sealed class ModelSlot : MonoBehaviour
    {
        public Transform Content { get; private set; }
        readonly List<Transform> parts = new List<Transform>(16);

        public static ModelSlot Create(string name, Transform parent)
        {
            var go = Objects.Create(name);
            if (parent != null) go.transform.SetParent(parent, false);
            var slot = go.AddComponent<ModelSlot>();
            slot.Content = Objects.Create("content").transform;
            slot.Content.SetParent(go.transform, false);
            return slot;
        }

        public Transform Part(string partName)
        {
            for (int i = 0; i < parts.Count; i++)
                if (parts[i] != null && parts[i].name == partName) return parts[i];
            var found = Find(Content, partName);
            if (found != null) parts.Add(found);
            return found;
        }

        static Transform Find(Transform t, string partName)
        {
            if (t.name == partName) return t;
            for (int i = 0; i < t.childCount; i++)
            {
                var r = Find(t.GetChild(i), partName);
                if (r != null) return r;
            }
            return null;
        }
    }
}
