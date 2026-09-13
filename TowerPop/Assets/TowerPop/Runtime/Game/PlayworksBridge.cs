using System;
using UnityEngine;

namespace TowerPop
{
    /// Unity Playworks API'si (namespace hâlâ Luna.Unity). Editörde çağrılar etkisiz.
    public static class PlayworksBridge
    {
        public static event Action Paused;
        public static event Action Resumed;
        static bool hooked;

        public static void Hook()
        {
            if (hooked) return;
            hooked = true;
            try
            {
                Luna.Unity.LifeCycle.OnPause += HandlePause;
                Luna.Unity.LifeCycle.OnResume += HandleResume;
            }
            catch (Exception e)
            {
                Debug.LogWarning("[TowerPop] Playworks yaşam döngüsü bağlanamadı: " + e.Message);
            }
        }

        static void HandlePause() { if (Paused != null) Paused(); }
        static void HandleResume() { if (Resumed != null) Resumed(); }

        public static void InstallFullGame()
        {
            try { Luna.Unity.Playable.InstallFullGame(); }
            catch (Exception e) { Debug.LogWarning("[TowerPop] InstallFullGame: " + e.Message); }
        }

        public static void GameEnded()
        {
            try { Luna.Unity.LifeCycle.GameEnded(); }
            catch (Exception e) { Debug.LogWarning("[TowerPop] GameEnded: " + e.Message); }
        }
    }
}
