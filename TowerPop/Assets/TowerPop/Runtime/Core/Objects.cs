using System;
using UnityEngine;

namespace TowerPop
{
    /// Runtime'da GameObject oluşturmanın tek yolu.
    /// Playworks'te `new GameObject` ile oluşan düğümün layerMask'i 0 kalıyor (yalnızca layer
    /// setter'ı dolduruyor). Gölge vereni seçen kod `light.cullingMask & layerMask`'e baktığı için
    /// bu nesneler gerçek zamanlı gölge vermiyordu. layer'ı açıkça atamak layerMask'i doldurur.
    public static class Objects
    {
        public static GameObject Create(string name)
        {
            var go = new GameObject(name);
            go.layer = 0;
            return go;
        }

        public static GameObject Create(string name, params Type[] components)
        {
            var go = new GameObject(name, components);
            go.layer = 0;
            return go;
        }
    }
}
