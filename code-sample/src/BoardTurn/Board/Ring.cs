using System;
using System.Collections.Generic;
using System.Linq;

namespace BoardTurn.Board
{
    /// <summary>
    /// A board whose squares form a ring. A square closes after its question has been answered, and a pawn that would
    /// stop on a closed square walks on to the next open one, so no roll is wasted.
    /// </summary>
    public sealed class Ring
    {
        private readonly bool[] _closed;
        private readonly int _sides;

        /// <param name="squares">The number of squares, which has to be a multiple of the number of sides.</param>
        /// <param name="sides">The corner squares begin a new side, and the pawn turns there.</param>
        public Ring(int squares, int sides = 4)
        {
            if (sides < 1 || squares < sides || squares % sides != 0)
            {
                throw new ArgumentException("Every side of the board needs the same number of squares.");
            }

            _closed = new bool[squares];
            _sides = sides;
        }

        public int Count => _closed.Length;

        public bool IsComplete => _closed.All(closed => closed);

        public bool IsOpen(int square)
        {
            return !_closed[square];
        }

        public void Close(int square)
        {
            _closed[square] = true;
        }

        public int SideOf(int square)
        {
            return square / (Count / _sides);
        }

        /// <summary>
        /// The squares that the pawn touches, one after the other. The last one is open. The path is longer than the
        /// roll when the pawn has to walk on, but never by more than one round.
        /// </summary>
        public IReadOnlyList<int> PathFrom(int start, int roll)
        {
            if (roll < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(roll));
            }

            if (IsComplete)
            {
                throw new InvalidOperationException("The game is over, because every square is closed.");
            }

            var path = new List<int>();

            for (int square = Next(start); path.Count < roll || _closed[path[^1]]; square = Next(square))
            {
                path.Add(square);
            }

            return path;
        }

        private int Next(int square)
        {
            return (square + 1) % Count;
        }
    }
}
