using _Project.Simulation;
using UnityEngine;

namespace _Project.Run
{
    /// <summary>Numbers of the game in one place.</summary>
    [CreateAssetMenu(menuName = "Configurations/Run/" + nameof(GameplayConfig), fileName = nameof(GameplayConfig))]
    public sealed class GameplayConfig : ScriptableObject
    {
        [Header("Flight")]
        [Tooltip("Units per second the camera climbs.")]
        [SerializeField] private float climbSpeed = 2.27f;
        [Tooltip("Place of the balloon on the screen, 0 is the bottom.")]
        [SerializeField] [Range(0f, 1f)] private float balloonHeight = 0.25f;
        [Tooltip("The hole moves further than the finger, so it does not stay under it.")]
        [SerializeField] private float dragMultiplier = 1.15f;
        [Header("Warnings")]
        [SerializeField] private float threatDistance = 1.5f;
        [SerializeField] private float exitDistance = 1.5f;
        [Header("Matter")]
        [SerializeField] private HoleSettings hole = HoleSettings.Default;
        [SerializeField] private FragmentSettings fragments = FragmentSettings.Default;
        [SerializeField] private int fragmentCapacity = 8192;
        [SerializeField] private int obstacleCapacity = 384;

        public float ClimbSpeed => climbSpeed;

        public float BalloonHeight => balloonHeight;

        public float DragMultiplier => dragMultiplier;

        public float ThreatDistance => threatDistance;

        public float ExitDistance => exitDistance;

        public HoleSettings Hole => hole;

        public FragmentSettings Fragments => fragments;

        public int FragmentCapacity => fragmentCapacity;

        public int ObstacleCapacity => obstacleCapacity;
    }
}
