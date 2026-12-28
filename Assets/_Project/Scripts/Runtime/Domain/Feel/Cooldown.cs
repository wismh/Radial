namespace _Project.Feel
{
    /// <summary>Lets a repeating signal through at most once per interval.</summary>
    public sealed class Cooldown
    {
        private readonly float _interval;
        private float _left;

        public Cooldown(float interval) => _interval = interval;

        public void Tick(float dt) => _left -= dt;

        public void Reset() => _left = 0f;

        public bool TryUse()
        {
            if (_left > 0f)
            {
                return false;
            }

            _left = _interval;
            return true;
        }
    }
}
