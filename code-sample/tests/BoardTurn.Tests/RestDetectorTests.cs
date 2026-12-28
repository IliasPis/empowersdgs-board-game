using BoardTurn.Dice;
using NUnit.Framework;

namespace BoardTurn.Tests
{
    public class RestDetectorTests
    {
        private RestDetector _detector = null!;

        [SetUp]
        public void Create_a_detector_that_needs_three_slow_steps()
        {
            _detector = new RestDetector(slowest: 0.1f, stepsNeeded: 3);
        }

        [Test]
        public void The_top_of_a_bounce_is_not_the_end_of_the_roll()
        {
            Observe(2f, 1f, 0.02f, 0.03f, 1f, 2f);

            Assert.That(_detector.IsAtRest, Is.False);
        }

        [Test]
        public void After_enough_slow_steps_in_a_row_the_die_is_at_rest()
        {
            Observe(0.5f, 0.05f, 0.02f, 0f);

            Assert.That(_detector.IsAtRest, Is.True);
        }

        [Test]
        public void A_die_that_spins_on_the_spot_is_not_at_rest()
        {
            for (int step = 0; step < 10; step++)
            {
                _detector.Observe(speed: 0f, spin: 4f);
            }

            Assert.That(_detector.IsAtRest, Is.False);
        }

        [Test]
        public void A_new_throw_starts_from_the_beginning()
        {
            Observe(0f, 0f, 0f);
            _detector.Reset();
            Observe(0f, 0f);

            Assert.That(_detector.IsAtRest, Is.False);
        }

        private void Observe(params float[] speeds)
        {
            foreach (float speed in speeds)
            {
                _detector.Observe(speed, spin: 0f);
            }
        }
    }
}
