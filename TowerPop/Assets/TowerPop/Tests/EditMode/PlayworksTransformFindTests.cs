using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace TowerPop.Tests
{
    public class PlayworksTransformFindTests
    {
        // Playworks'te Transform.Find düz bir Transform döndürüyor; (RectTransform) cast'i
        // "Unable to cast type UnityEngine.Transform to type UnityEngine.RectTransform" ile
        // patlıyor (end card). Unity bunu yeniden üretmediği için desenin kendisi yasak:
        // referansları kurulumda sakla.
        [Test]
        public void RuntimeCodeDoesNotUseTransformFind()
        {
            var root = Path.Combine(Application.dataPath, "TowerPop/Runtime");
            var offenders = new List<string>();
            foreach (var file in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
            {
                var lines = File.ReadAllLines(file);
                for (int i = 0; i < lines.Length; i++)
                    if (lines[i].Contains("transform.Find("))
                        offenders.Add(Path.GetFileName(file) + ":" + (i + 1));
            }
            Assert.IsEmpty(offenders);
        }
    }
}
