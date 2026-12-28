using System;
using System.Collections.Generic;
using BoardTurn.Board;
using BoardTurn.Dice;
using BoardTurn.Sequencing;

namespace BoardTurn
{
    /// <summary>
    /// The course of the game. A turn is written from top to bottom, in the order in which it happens, although it is
    /// spread over many frames.
    /// </summary>
    public sealed class Game
    {
        private readonly Ring _ring;
        private readonly ITable _table;
        private Sequence? _turn;

        public Game(Ring ring, ITable table)
        {
            _ring = ring;
            _table = table;
        }

        public int Square { get; private set; }

        public int Turns { get; private set; }

        public bool IsTurnRunning => _turn is not null && !_turn.IsFinished;

        /// <returns>False while a turn is running and after the end of the game, so two turns never overlap.</returns>
        public bool Roll()
        {
            if (IsTurnRunning || _ring.IsComplete)
            {
                return false;
            }

            Turns++;
            _turn = new Sequence(PlayTurn());
            return true;
        }

        /// <summary>Is called once per frame.</summary>
        public void Tick(TimeSpan elapsed)
        {
            _turn?.Tick(elapsed);
        }

        private IEnumerable<Wait> PlayTurn()
        {
            int number;

            do
            {
                _table.ThrowDie();
                yield return Wait.Until(() => _table.IsDieAtRest);
            }
            while (!Die.TryRead(_table.DieRotation, out number));

            int side = _ring.SideOf(Square);

            foreach (int square in _ring.PathFrom(Square, number))
            {
                yield return Wait.For(_table.MovePawn(square));
                Square = square;

                if (_ring.SideOf(square) != side)
                {
                    side = _ring.SideOf(square);
                    yield return Wait.For(_table.TurnCamera(side));
                }
            }

            yield return Wait.For(_table.AskQuestion(Square));
            _ring.Close(Square);
        }
    }
}
