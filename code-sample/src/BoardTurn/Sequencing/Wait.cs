using System;
using System.Collections.Generic;

namespace BoardTurn.Sequencing
{
    /// <summary>What a sequence waits for before it continues.</summary>
    public abstract class Wait
    {
        public static Wait For(TimeSpan time)
        {
            return new WaitForTime(time);
        }

        public static Wait Until(Func<bool> condition)
        {
            return new WaitForCondition(condition);
        }

        /// <summary>Runs another sequence to its end first.</summary>
        public static Wait For(IEnumerable<Wait> sequence)
        {
            return new WaitForSequence(new Sequence(sequence));
        }

        /// <summary>
        /// Uses the time of this frame. What is left over is returned, or null when the wait is not finished yet.
        /// </summary>
        internal abstract TimeSpan? Advance(TimeSpan time);

        private sealed class WaitForTime : Wait
        {
            private TimeSpan _left;

            public WaitForTime(TimeSpan time)
            {
                _left = time;
            }

            internal override TimeSpan? Advance(TimeSpan time)
            {
                _left -= time;
                return _left > TimeSpan.Zero ? null : -_left;
            }
        }

        private sealed class WaitForCondition : Wait
        {
            private readonly Func<bool> _condition;

            public WaitForCondition(Func<bool> condition)
            {
                _condition = condition;
            }

            internal override TimeSpan? Advance(TimeSpan time)
            {
                return _condition() ? time : null;
            }
        }

        private sealed class WaitForSequence : Wait
        {
            private readonly Sequence _sequence;

            public WaitForSequence(Sequence sequence)
            {
                _sequence = sequence;
            }

            internal override TimeSpan? Advance(TimeSpan time)
            {
                return _sequence.Advance(time);
            }
        }
    }
}
