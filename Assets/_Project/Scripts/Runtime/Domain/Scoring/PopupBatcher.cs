namespace _Project.Scoring
{
    /// <summary>
    /// Turns hundreds of "+1" per second into a few readable numbers. Points are never dropped: when the screen is
    /// full they wait for the next popup, so popups always add up to the score.
    /// </summary>
    public sealed class PopupBatcher
    {
        public const float Interval = 0.1f;
        public const int MaxVisible = 24;

        private int _pending;
        private float _sinceLast = Interval;

        public void Add(int points) => _pending += points;

        public void Reset()
        {
            _pending = 0;
            _sinceLast = Interval;
        }

        public bool TryTake(float dt, int visible, out int points)
        {
            _sinceLast += dt;
            bool ready = _pending > 0 && _sinceLast >= Interval && visible < MaxVisible;
            points = ready ? _pending : 0;

            if (ready)
            {
                _pending = 0;
                _sinceLast = 0f;
            }

            return ready;
        }
    }
}
