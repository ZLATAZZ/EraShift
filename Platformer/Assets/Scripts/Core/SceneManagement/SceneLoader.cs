using UnityEngine;
using UnityEngine.SceneManagement;

namespace VVK.Core.SceneManagement
{
    public sealed class SceneLoader : ISceneLoader
    {
        public void LoadScene(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                Debug.LogError("Cannot load scene because scene name is empty.");
                return;
            }

            SceneManager.LoadScene(sceneName);
        }
    }
}