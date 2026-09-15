// Mixamo rigli robot (glb_models/*.fbx) → Animator'lı prefab (Resources/Models/RobotRigged.prefab).
//   unity run TowerPop -- -executeMethod TowerPop.EditorTools.TpRobotAnimSetup.Setup -logFile Logs/robot-anim.log
// Her FBX aynı iskelet, tek "mixamo.com" klibi. Klipler durum adlarıyla yeniden adlandırılır ve döngüye alınır;
// RobotRig ruh hâline göre CrossFade eder. Doku FBX'te yok: GLB'den çıkarılan Robot.mat kullanılır.
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Rendering;

namespace TowerPop.EditorTools
{
    public static class TpRobotAnimSetup
    {
        const string Dir = "Assets/glb_models/";
        const string MainFbx = Dir + "Happy Idle_Robot.fbx";
        const string ControllerPath = "Assets/TowerPop/Art/Robot/RobotController.controller";
        public const string PrefabPath = "Assets/TowerPop/Resources/Models/RobotRigged.prefab";
        const string MaterialPath = "Assets/TowerPop/Resources/Materials/Robot.mat";

        /// Durum adı → kaynak FBX. Durum adları RobotRig ile aynı.
        public static readonly string[,] Clips =
        {
            { "idle", "Happy Idle_Robot.fbx" },
            { "worried", "Happy Idle_Robot_alternative.fbx" },
            { "panic", "Terrified_Robot.fbx" },
            { "celebrate", "Rallying_Robot.fbx" },
        };

        [MenuItem("Tower Pop/Rigli robotu kur")]
        public static void Setup()
        {
            var clips = new Dictionary<string, AnimationClip>();
            for (int i = 0; i < Clips.GetLength(0); i++)
            {
                string state = Clips[i, 0], path = Dir + Clips[i, 1];
                var importer = (ModelImporter)AssetImporter.GetAtPath(path);
                importer.animationType = ModelImporterAnimationType.Generic;
                importer.materialImportMode = ModelImporterMaterialImportMode.None;
                var source = importer.clipAnimations.Length > 0 ? importer.clipAnimations : importer.defaultClipAnimations;
                foreach (var c in source) { c.name = state; c.loopTime = true; }
                importer.clipAnimations = source;
                importer.SaveAndReimport();
                foreach (var o in AssetDatabase.LoadAllAssetsAtPath(path))
                {
                    var clip = o as AnimationClip;
                    if (clip != null && clip.name == state) clips[state] = clip;
                }
                if (!clips.ContainsKey(state)) throw new System.Exception("klip bulunamadı: " + path);
            }

            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(ControllerPath));
            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath) != null) AssetDatabase.DeleteAsset(ControllerPath);
            var controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            var machine = controller.layers[0].stateMachine;
            for (int i = 0; i < Clips.GetLength(0); i++)
            {
                var st = machine.AddState(Clips[i, 0]);
                st.motion = clips[Clips[i, 0]];
                if (i == 0) machine.defaultState = st;
            }

            var model = AssetDatabase.LoadAssetAtPath<GameObject>(MainFbx);
            Avatar avatar = null;
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(MainFbx)) if (o is Avatar) avatar = (Avatar)o;
            var mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);

            var root = new GameObject("RobotRigged");
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(model);
            PrefabUtility.UnpackPrefabInstance(inst, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            inst.name = "model";
            inst.transform.SetParent(root.transform, false);

            var animator = inst.GetComponent<Animator>();
            if (animator == null) animator = inst.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            animator.avatar = avatar;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

            var renderers = inst.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            foreach (var smr in renderers)
            {
                var mats = smr.sharedMaterials;
                for (int m = 0; m < mats.Length; m++) mats[m] = mat;
                smr.sharedMaterials = mats;
                smr.shadowCastingMode = ShadowCastingMode.On;
                smr.receiveShadows = true;
                smr.updateWhenOffscreen = true;
            }

            // Boyu idle pozunda ölç; ayak tabanı 0'da ve toplam yükseklik Placeholders.RobotHeight olsun.
            clips["idle"].SampleAnimation(inst, 0f);
            float minY = float.MaxValue, maxY = float.MinValue;
            foreach (var smr in renderers)
            {
                var baked = new Mesh();
                smr.BakeMesh(baked, true);
                foreach (var v in baked.vertices)
                {
                    float y = (smr.transform.position + smr.transform.rotation * v).y;
                    minY = Mathf.Min(minY, y); maxY = Mathf.Max(maxY, y);
                }
                Object.DestroyImmediate(baked);
            }
            float height = maxY - minY, scale = Placeholders.RobotHeight / height;
            inst.transform.localScale = inst.transform.localScale * scale;
            inst.transform.localRotation = Quaternion.Euler(0f, 180f, 0f); // Mixamo +Z'ye bakar; kamera -Z'de.
            inst.transform.localPosition = new Vector3(0f, -minY * scale, 0f);

            int bones = renderers.Length > 0 ? renderers[0].bones.Length : 0; // root yok edilmeden önce
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(PrefabPath));
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            Object.DestroyImmediate(root);
            AssetDatabase.SaveAssets();

            Debug.Log(string.Format(CultureInfo.InvariantCulture,
                "[TowerPop] rigli robot: ölçülen boy {0:0.####} → ölçek {1:0.####}, kemik {2}, klipler idle {3:0.##}s worried {4:0.##}s panic {5:0.##}s celebrate {6:0.##}s",
                height, scale, bones,
                clips["idle"].length, clips["worried"].length, clips["panic"].length, clips["celebrate"].length));
        }
    }
}
