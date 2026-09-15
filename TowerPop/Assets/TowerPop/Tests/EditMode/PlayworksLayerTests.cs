using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace TowerPop.Tests
{
    public class PlayworksLayerTests
    {
        // Playworks'te `new GameObject` ile oluşan düğümün layerMask'i 0 kalıyor ve nesne gölge
        // haritasına yazılmıyor (gölge yok, hata yok). Unity bunu yeniden üretmediği için desen
        // yasak: runtime nesneleri Objects.Create ile oluşturulur (layer'ı açıkça atar).
        [Test]
        public void RuntimeCodeCreatesGameObjectsThroughObjects()
        {
            var root = Path.Combine(Application.dataPath, "TowerPop/Runtime");
            var offenders = new List<string>();
            foreach (var file in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
            {
                if (Path.GetFileName(file) == "Objects.cs") continue;
                var lines = File.ReadAllLines(file);
                for (int i = 0; i < lines.Length; i++)
                    if (lines[i].Contains("new GameObject(") || lines[i].Contains("GameObject.CreatePrimitive("))
                        offenders.Add(Path.GetFileName(file) + ":" + (i + 1));
            }
            Assert.IsEmpty(offenders);
        }
    }
}
