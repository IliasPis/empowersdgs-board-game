using System;
using System.Collections.Generic;

namespace BoardTurn.Sequencing
{
    /// <summary>
    /// Runs steps that have to wait for each other. It follows the idea of the coroutines of Unity, but it needs no
    /// scene and no frames: a test hands over the time, and a turn of a minute passes in an instant.
    /// </summary>
    public sealed class Sequence
    {
        private readonly IEnumerator<Wait> _steps;
        private Wait? _current;

        public Sequence(IEnumerable<Wait> steps)
        {
            _steps = steps.GetEnumerator();
        }

        public bool IsFinished { get; private set; }

        /// <summary>Is called once per frame with the time that has passed.</summary>
        public void Tick(TimeSpan elapsed)
        {
            Advance(elapsed);
        }

        /// <summary>
        /// A step may end in the middle of a frame. The rest of the time then belongs to the next step, so the length
        /// of a sequence does not depend on the number of frames per second.
        /// </summary>
        internal TimeSpan? Advance(TimeSpan time)
        {
            while (!IsFinished)
            {
                if (_current is not null)
                {
                    TimeSpan? rest = _current.Advance(time);

                    if (rest is null)
                    {
                        return null;
                    }

                    time = rest.Value;
                }

                if (_steps.MoveNext())
                {
                    _current = _steps.Current;
                }
                else
                {
                    IsFinished = true;
                    _steps.Dispose();
                }
            }

            return time;
        }
    }
}
