using System;
using System.Collections.Generic;
using System.Numerics;
using BoardTurn.Dice;
using NUnit.Framework;

namespace BoardTurn.Tests
{
    public class DieTests
    {
        private static readonly Dictionary<int, Quaternion> OnTop = new Dictionary<int, Quaternion>
        {
            [1] = Quaternion.Identity,
            [6] = Quaternion.CreateFromAxisAngle(Vector3.UnitX, MathF.PI),
            [2] = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, MathF.PI / 2),
            [5] = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, -MathF.PI / 2),
            [3] = Quaternion.CreateFromAxisAngle(Vector3.UnitX, -MathF.PI / 2),
            [4] = Quaternion.CreateFromAxisAngle(Vector3.UnitX, MathF.PI / 2),
        };

        [Test]
        public void Every_face_is_read_at_any_angle_and_on_an_uneven_board([Range(1, 6)] int number)
        {
            for (float heading = 0; heading < 360; heading += 5)
            {
                for (float slope = -10; slope <= 10; slope += 5)
                {
                    Quaternion rotation = Turned(Turned(OnTop[number], Vector3.UnitY, heading), Vector3.UnitZ, slope);

                    Assert.That(Die.TryRead(rotation, out int read), Is.True, $"{heading} and {slope} degrees");
                    Assert.That(read, Is.EqualTo(number), $"{heading} and {slope} degrees");
                }
            }
        }

        [TestCase(20)]
        [TestCase(45)]
        public void A_die_that_leans_against_something_is_not_read(float slope)
        {
            Assert.That(Die.TryRead(Turned(OnTop[3], Vector3.UnitX, slope), out _), Is.False);
        }

        [Test]
        public void Opposite_faces_add_up_to_seven([Range(1, 6)] int number)
        {
            Die.TryRead(Turned(OnTop[number], Vector3.UnitX, 180), out int opposite);

            Assert.That(opposite, Is.EqualTo(7 - number));
        }

        [Test]
        public void No_face_is_preferred()
        {
            const int Rolls = 60_000;
            var random = new Random(20);
            int[] count = new int[7];

            for (int roll = 0; roll < Rolls; roll++)
            {
                Die.TryRead(Any(random), out int number);
                count[number]++;
            }

            // Six faces have five degrees of freedom. A fair die exceeds 20.5 only once in a thousand tests.
            double chiSquare = 0;

            for (int number = 1; number <= 6; number++)
            {
                chiSquare += Math.Pow(count[number] - (Rolls / 6.0), 2) / (Rolls / 6.0);
            }

            Assert.That(chiSquare, Is.LessThan(20.5));
        }

        private static Quaternion Turned(Quaternion rotation, Vector3 axis, float degrees)
        {
            return Quaternion.Concatenate(rotation, Quaternion.CreateFromAxisAngle(axis, degrees * MathF.PI / 180));
        }

        /// <summary>A rotation without any preferred direction, after the method of Ken Shoemake.</summary>
        private static Quaternion Any(Random random)
        {
            double share = random.NextDouble();
            double first = random.NextDouble() * 2 * Math.PI;
            double second = random.NextDouble() * 2 * Math.PI;

            return new Quaternion(
                (float)(Math.Sqrt(1 - share) * Math.Sin(first)),
                (float)(Math.Sqrt(1 - share) * Math.Cos(first)),
                (float)(Math.Sqrt(share) * Math.Sin(second)),
                (float)(Math.Sqrt(share) * Math.Cos(second)));
        }
    }
}
