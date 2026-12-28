namespace BoardTurn.Dice
{
    /// <summary>
    /// Decides when a rolling die has stopped. For a moment, a die is also almost still at the highest point of a
    /// bounce, so it has to stay slow for several steps of the physics in a row.
    /// </summary>
    public sealed class RestDetector
    {
        private readonly float _slowest;
        private readonly int _stepsNeeded;
        private int _slowSteps;

        /// <param name="slowest">Below this speed and this spin the die counts as slow.</param>
        /// <param name="stepsNeeded">The number of slow steps in a row.</param>
        public RestDetector(float slowest = 0.05f, int stepsNeeded = 10)
        {
            _slowest = slowest;
            _stepsNeeded = stepsNeeded;
        }

        public bool IsAtRest => _slowSteps >= _stepsNeeded;

        /// <summary>Is called once in every step of the physics.</summary>
        public void Observe(float speed, float spin)
        {
            _slowSteps = speed < _slowest && spin < _slowest ? _slowSteps + 1 : 0;
        }

        public void Reset()
        {
            _slowSteps = 0;
        }
    }
}
