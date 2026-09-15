using System.Collections.Generic;
using UnityEngine;

namespace TowerPop
{
    /// Malzemeler Resources'taki Standard asset'inden klonlanır (Shader.Find build'de
    /// shader'ı bulamayabilir). Aynı renge aynı malzeme: batching bozulmaz.
    public static class Mats
    {
        static Material baseMat;
        static readonly Dictionary<long, Material> Cache = new Dictionary<long, Material>();

        public static Material Base
        {
            get
            {
                if (baseMat == null) baseMat = Resources.Load<Material>("Materials/Base");
                return baseMat;
            }
        }

        static Material blobShadowMat;
        public static Material BlobShadow
        {
            get
            {
                if (blobShadowMat == null)
                {
                    blobShadowMat = Resources.Load<Material>("Materials/BlobShadow");
                    if (blobShadowMat == null)
                    {
                        blobShadowMat = new Material(Shader.Find("Sprites/Default"));
                        blobShadowMat.name = "BlobShadow";
                    }
                }
                return blobShadowMat;
            }
        }

        public static Material Solid(Color c, float gloss = 0.55f)
        {
            Color32 k = c;
            long key = ((long)k.r << 32) | ((long)k.g << 24) | ((long)k.b << 16) | ((long)k.a << 8) | (long)(gloss * 100f);
            Material m;
            if (Cache.TryGetValue(key, out m) && m != null) return m;
            m = new Material(Base);
            m.color = c;
            m.SetColor("_BaseColor", c);
            m.SetFloat("_Glossiness", gloss);
            m.SetFloat("_Smoothness", gloss);
            Cache[key] = m;
            return m;
        }

        static Material emissiveMat;

        /// Task 1'deki BaseEmissive.mat'ten klonlanır (_EMISSION varyantı build'de kalsın).
        public static Material Emissive(Color c, Color emission)
        {
            if (emissiveMat == null) emissiveMat = Resources.Load<Material>("Materials/BaseEmissive");
            var m = new Material(emissiveMat);
            m.color = c;
            m.SetColor("_BaseColor", c);
            m.SetColor("_EmissionColor", emission);
            return m;
        }
    }
}
