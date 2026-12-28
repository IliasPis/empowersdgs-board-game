using System;
using System.Collections.Generic;
using System.Numerics;
using BoardTurn.Dice;
using BoardTurn.Sequencing;

namespace BoardTurn.Simulation
{
    /// <summary>
    /// A table without graphics. The die bounces, loses speed and ends on a random face, sometimes leaning against the
    /// edge of the board. The same random seed always leads to the same game.
    /// </summary>
    public sealed class SimulatedTable : ITable
    {
        private const double ShareOfLeaningThrows = 0.1;

        private readonly Random _random;
        private readonly RestDetector _detector = new RestDetector();
        private double _energy;
        private int _step;

        public SimulatedTable(int seed)
        {
            _random = new Random(seed);
        }

        /// <summary>Raised for everything that a player would see.</summary>
        public event Action<string>? Happened;

        public bool IsDieAtRest => _detector.IsAtRest;

        public Quaternion DieRotation { get; private set; } = Quaternion.Identity;

        public int Throws { get; private set; }

        public void ThrowDie()
        {
            Throws++;
            _energy = 6;
            _step = 0;
            _detector.Reset();

            bool leans = _random.NextDouble() < ShareOfLeaningThrows;
            DieRotation = RandomRotation(leans ? Radians(30) : Radians(2));
            Happened?.Invoke(leans ? "The die rolls and leans against the edge" : "The die rolls and lies flat");
        }

        /// <summary>One step of the physics: the speed falls to zero at the top of every bounce.</summary>
        public void Step()
        {
            _energy *= 0.95;
            _step++;
            double speed = _energy * Math.Abs(Math.Sin(_step * 0.4));
            _detector.Observe((float)speed, (float)speed);
        }

        public IEnumerable<Wait> TurnCamera(int side)
        {
            yield return Wait.For(TimeSpan.FromSeconds(0.8));
            Happened?.Invoke($"The camera shows side {side + 1}");
        }

        public IEnumerable<Wait> MovePawn(int square)
        {
            yield return Wait.For(TimeSpan.FromSeconds(0.3));
            Happened?.Invoke($"The pawn is on square {square}");
        }

        public IEnumerable<Wait> AskQuestion(int square)
        {
            Happened?.Invoke($"The question of square {square} opens");
            yield return Wait.For(TimeSpan.FromSeconds(3 + (5 * _random.NextDouble())));
            Happened?.Invoke("The player has answered");
        }

        private static float Radians(float degrees)
        {
            return degrees * MathF.PI / 180;
        }

        private Quaternion RandomRotation(float lean)
        {
            // Every face has the same chance to be on top, at any angle around the vertical axis.
            Quaternion face = _random.Next(6) switch
            {
                0 => Quaternion.Identity,
                1 => Quaternion.CreateFromAxisAngle(Vector3.UnitX, MathF.PI),
                2 => Quaternion.CreateFromAxisAngle(Vector3.UnitX, MathF.PI / 2),
                3 => Quaternion.CreateFromAxisAngle(Vector3.UnitX, -MathF.PI / 2),
                4 => Quaternion.CreateFromAxisAngle(Vector3.UnitZ, MathF.PI / 2),
                _ => Quaternion.CreateFromAxisAngle(Vector3.UnitZ, -MathF.PI / 2),
            };
            var heading = Quaternion.CreateFromAxisAngle(Vector3.UnitY, (float)_random.NextDouble() * 2 * MathF.PI);
            var leaning = Quaternion.CreateFromAxisAngle(Vector3.UnitX, lean);
            return Quaternion.Concatenate(Quaternion.Concatenate(face, heading), leaning);
        }
    }
}
