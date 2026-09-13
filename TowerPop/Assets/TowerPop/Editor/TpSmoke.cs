// Ana sahneyi açar, GameRoot'u edit mode'da boot eder, 20 sn oynatır ve ölçer.
//   unity run TowerPop -- -executeMethod TowerPop.EditorTools.TpSmoke.Run -logFile Logs/smoke.log
using System.Collections.Generic;
using TowerPop.Logic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TowerPop.EditorTools
{
    public static class TpSmoke
    {
        [MenuItem("Tower Pop/Duman testi")]
        public static void Run()
        {
            EditorSceneManager.OpenScene(TpScene.ScenePath);
            var root = Object.FindFirstObjectByType<GameRoot>();
            var errors = new List<string>();
            if (root == null) { Fail("GameRoot sahnede yok"); return; }

            root.Boot();
            if (root.Flow.State != AdState.Tutorial) errors.Add("başlangıç durumu " + root.Flow.State);
            if (!root.TrySwap(TutorialBoard.MoveCol, TutorialBoard.FromRow, TutorialBoard.MoveCol, TutorialBoard.ToRow))
                errors.Add("tutorial hamlesi reddedildi");

            float t = 0f, next = 0f, minH = float.MaxValue, maxH = 0f;
            int moves = 0;
            while (t < 20f)
            {
                root.Step(1f / 30f);
                t += 1f / 30f;
                minH = Mathf.Min(minH, root.Rise.H);
                maxH = Mathf.Max(maxH, root.Rise.H);
                if (root.Flow.State == AdState.Playing && t >= next && !root.View.Busy)
                {
                    int c1, r1, c2, r2;
                    if (root.Board.FindMove(out c1, out r1, out c2, out r2) && root.TrySwap(c1, r1, c2, r2)) moves++;
                    next = t + 1f;
                }
            }

            int renderers = 0, tris = 0;
            var materials = new HashSet<Material>();
            foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            {
                if (!r.enabled || !r.gameObject.activeInHierarchy) continue;
                renderers++;
                var mf = r.GetComponent<MeshFilter>();
                if (mf != null && mf.sharedMesh != null) tris += mf.sharedMesh.triangles.Length / 3;
                foreach (var m in r.sharedMaterials) materials.Add(m);
            }
            int blocks = root.View.GetComponentsInChildren<BlockView>(false).Length;

            Debug.Log("[TowerPop] smoke: durum=" + root.Flow.State + " hamle=" + moves + " h=" + minH.ToString("0.00") + ".." + maxH.ToString("0.00")
                + " renderer=" + renderers + " üçgen=" + tris + " malzeme=" + materials.Count + " blok=" + blocks);

            if (moves < 10) errors.Add("hamle sayısı düşük: " + moves);
            if (blocks != Board.Cols * Board.Rows && root.Flow.State == AdState.Playing) errors.Add("aktif blok " + blocks);
            if (tris > 120000) errors.Add("üçgen bütçesi aşıldı: " + tris);
            if (materials.Count > 60) errors.Add("malzeme sayısı yüksek: " + materials.Count);

            if (errors.Count > 0) { Fail(string.Join("; ", errors.ToArray())); return; }
            Debug.Log("[TowerPop] smoke OK");
        }

        static void Fail(string message)
        {
            Debug.LogError("[TowerPop] smoke FAIL: " + message);
            if (Application.isBatchMode) EditorApplication.Exit(1);
        }
    }
}
