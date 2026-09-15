using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace TowerPop.Tests
{
    // Playworks, URP'nin kendi yumuşak gölgesini JS motorunda uyguluyor (_SHADOWS_SOFT);
    // Renderer Feature'ları (ör. Umbra) çalıştırmıyor. Proje bu kurulumda kalmalı.
    public class UrpSetupTests
    {
        const string LitShader = "Universal Render Pipeline/Lit";

        [Test]
        public void UrpAssetIsActiveWithSoftMainLightShadows()
        {
            var urp = GraphicsSettings.defaultRenderPipeline as UniversalRenderPipelineAsset;
            Assert.IsNotNull(urp, "GraphicsSettings'te URP asset'i yok");
            Assert.AreSame(urp, QualitySettings.renderPipeline, "aktif kalite seviyesi başka pipeline kullanıyor");
            Assert.IsTrue(urp.supportsMainLightShadows);
            Assert.IsTrue(urp.supportsSoftShadows);
        }

        [Test]
        public void UrpRendererHasNoRendererFeatures()
        {
            var urp = GraphicsSettings.defaultRenderPipeline as UniversalRenderPipelineAsset;
            Assert.IsNotNull(urp);
            var so = new SerializedObject(urp);
            var list = so.FindProperty("m_RendererDataList");
            Assert.IsNotNull(list);
            for (int i = 0; i < list.arraySize; i++)
            {
                var data = list.GetArrayElementAtIndex(i).objectReferenceValue as ScriptableRendererData;
                if (data == null) continue;
                Assert.IsEmpty(data.rendererFeatures, "Playworks Renderer Feature çalıştırmıyor: " + data.name);
            }
        }

        [TestCase("Materials/Base")]
        [TestCase("Materials/BaseEmissive")]
        [TestCase("Materials/Block")]
        public void ResourceMaterialsUseUrpLit(string path)
        {
            var mat = Resources.Load<Material>(path);
            Assert.IsNotNull(mat, path);
            Assert.AreEqual(LitShader, mat.shader.name, path);
        }
    }
}
