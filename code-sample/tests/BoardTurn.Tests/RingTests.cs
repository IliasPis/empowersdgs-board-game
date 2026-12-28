using System.Collections.Generic;
using System.Linq;
using BoardTurn.Board;
using NUnit.Framework;

namespace BoardTurn.Tests
{
    public class RingTests
    {
        [Test]
        public void The_pawn_walks_as_far_as_the_die_says_and_passes_the_start()
        {
            var ring = new Ring(squares: 12);

            Assert.That(ring.PathFrom(2, roll: 3), Is.EqualTo(new[] { 3, 4, 5 }));
            Assert.That(ring.PathFrom(10, roll: 4), Is.EqualTo(new[] { 11, 0, 1, 2 }));
        }

        [Test]
        public void On_a_closed_square_the_pawn_walks_on_to_the_next_open_one()
        {
            var ring = new Ring(squares: 12);
            ring.Close(5);
            ring.Close(6);

            Assert.That(ring.PathFrom(2, roll: 3), Is.EqualTo(new[] { 3, 4, 5, 6, 7 }));
            Assert.That(ring.PathFrom(2, roll: 5), Is.EqualTo(new[] { 3, 4, 5, 6, 7 }));
        }

        [Test]
        public void The_last_open_square_is_reached_from_everywhere_with_every_roll()
        {
            var ring = new Ring(squares: 12);

            foreach (int square in Enumerable.Range(0, 12).Where(square => square != 7))
            {
                ring.Close(square);
            }

            foreach (int start in Enumerable.Range(0, 12))
            {
                foreach (int roll in Enumerable.Range(1, 6))
                {
                    IReadOnlyList<int> path = ring.PathFrom(start, roll);

                    Assert.That(path[^1], Is.EqualTo(7));
                    Assert.That(path, Has.Count.LessThan(roll + 12));
                }
            }
        }

        [Test]
        public void The_corners_begin_a_new_side()
        {
            var ring = new Ring(squares: 12, sides: 4);

            Assert.That(
                Enumerable.Range(0, 12).Select(ring.SideOf),
                Is.EqualTo(new[] { 0, 0, 0, 1, 1, 1, 2, 2, 2, 3, 3, 3 }));
        }

        [Test]
        public void Impossible_requests_are_refused()
        {
            var ring = new Ring(squares: 4);
            Assert.That(() => ring.PathFrom(0, roll: 0), Throws.InstanceOf<System.ArgumentException>());

            for (int square = 0; square < ring.Count; square++)
            {
                ring.Close(square);
            }

            Assert.That(ring.IsComplete, Is.True);
            Assert.That(() => ring.PathFrom(0, roll: 1), Throws.InvalidOperationException);
            Assert.That(() => new Ring(squares: 10, sides: 4), Throws.ArgumentException);
        }
    }
}
