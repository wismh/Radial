namespace _Project.Feel
{
    /// <summary>Port to the vibration motor.</summary>
    public interface IHapticDevice
    {
        /// <param name="kind">What the pulse means, for devices with ready-made effects and for logs.</param>
        /// <param name="milliseconds">Length of the pulse.</param>
        /// <param name="strength">0..1</param>
        void Vibrate(HapticKind kind, int milliseconds, float strength);
    }
}
