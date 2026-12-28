using System;
using System.Collections.Generic;
using BoardTurn.Sequencing;
using NUnit.Framework;

namespace BoardTurn.Tests
{
    public class SequenceTests
    {
        private readonly List<string> _log = new List<string>();
        private bool _isDoorOpen;

        [SetUp]
        public void Clear_the_log()
        {
            _log.Clear();
            _isDoorOpen = false;
        }

        [Test]
        public void Every_step_starts_after_the_previous_one()
        {
            var sequence = new Sequence(Visit());

            sequence.Tick(TimeSpan.FromSeconds(0.9));
            Assert.That(_log, Is.EqualTo(new[] { "knock" }));

            sequence.Tick(TimeSpan.FromSeconds(0.2));
            Assert.That(_log, Is.EqualTo(new[] { "knock", "wait at the door" }));

            _isDoorOpen = true;
            sequence.Tick(TimeSpan.Zero);
            Assert.That(_log[^1], Is.EqualTo("take off the coat"));

            sequence.Tick(TimeSpan.FromSeconds(5));
            Assert.That(_log[^1], Is.EqualTo("sit down"));
            Assert.That(sequence.IsFinished, Is.True);
        }

        [TestCase(240)]
        [TestCase(60)]
        [TestCase(24)]
        [TestCase(7)]
        public void The_length_does_not_depend_on_the_frame_rate(int framesPerSecond)
        {
            TimeSpan frame = TimeSpan.FromSeconds(1) / framesPerSecond;
            var sequence = new Sequence(ManyShortWaits());
            TimeSpan time = TimeSpan.Zero;

            while (!sequence.IsFinished)
            {
                sequence.Tick(frame);
                time += frame;
            }

            // One hundred waits of 30 milliseconds last three seconds, and end with the frame that reaches them.
            Assert.That(time, Is.InRange(TimeSpan.FromSeconds(3), TimeSpan.FromSeconds(3) + frame));
        }

        [Test]
        public void An_empty_sequence_is_finished_at_once()
        {
            var sequence = new Sequence(Array.Empty<Wait>());

            sequence.Tick(TimeSpan.Zero);

            Assert.That(sequence.IsFinished, Is.True);
        }

        private static IEnumerable<Wait> ManyShortWaits()
        {
            for (int wait = 0; wait < 100; wait++)
            {
                yield return Wait.For(TimeSpan.FromMilliseconds(30));
            }
        }

        private IEnumerable<Wait> Visit()
        {
            _log.Add("knock");
            yield return Wait.For(TimeSpan.FromSeconds(1));
            _log.Add("wait at the door");
            yield return Wait.Until(() => _isDoorOpen);
            yield return Wait.For(Arrive());
            _log.Add("sit down");
        }

        private IEnumerable<Wait> Arrive()
        {
            _log.Add("take off the coat");
            yield return Wait.For(TimeSpan.FromSeconds(2));
        }
    }
}
