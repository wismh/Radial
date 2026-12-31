using Project.Generated;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Project.Bootstrap
{
    public sealed class Bootstrap : MonoBehaviour
    {
        // Phones default to 30 frames per second, too few for a finger that drags. Fast screens get all they can show.
        private const int LowestFrameRate = 60;

        private void Start()
        {
            int refreshRate = Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value);
            Application.targetFrameRate = Mathf.Max(LowestFrameRate, refreshRate);
            SceneManager.LoadScene(SceneInBuild.MainScene);
        }
    }
}
