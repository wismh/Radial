using Project.Generated;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Project.Bootstrap
{
    public sealed class Bootstrap : MonoBehaviour
    {
        // Phones default to 30 frames per second, too few for a finger that drags.
        private const int FrameRate = 60;

        private void Start()
        {
            Application.targetFrameRate = FrameRate;
            SceneManager.LoadScene(SceneInBuild.MainScene);
        }
    }
}
