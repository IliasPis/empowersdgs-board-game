using System.Collections.Generic;
using System.Numerics;

namespace BoardTurn.Dice
{
    /// <summary>
    /// Reads the number on a die from its rotation alone. Each face has a direction that belongs to the body of the
    /// die. After the roll, the face whose direction points most clearly upwards is the result.
    /// </summary>
    public static class Die
    {
        /// <summary>
        /// A die that lies flat has a face with an alignment of 1. Below this value, which is about 11 degrees, it
        /// leans against something and nobody at a table would accept the roll.
        /// </summary>
        public const float SmallestAlignment = 0.98f;

        // Opposite faces of a real die add up to seven.
        private static readonly IReadOnlyList<(int Number, Vector3 Direction)> Faces = new[]
        {
            (1, Vector3.UnitY),
            (6, -Vector3.UnitY),
            (2, Vector3.UnitX),
            (5, -Vector3.UnitX),
            (3, Vector3.UnitZ),
            (4, -Vector3.UnitZ),
        };

        /// <returns>False when the die leans and has to be rolled again.</returns>
        public static bool TryRead(Quaternion rotation, out int number)
        {
            float best = float.MinValue;
            number = 0;

            foreach ((int candidate, Vector3 direction) in Faces)
            {
                float alignment = Vector3.Dot(Vector3.Transform(direction, rotation), Vector3.UnitY);

                if (alignment > best)
                {
                    best = alignment;
                    number = candidate;
                }
            }

            return best >= SmallestAlignment;
        }
    }
}
