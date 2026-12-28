using System.Collections.Generic;
using System.Numerics;
using BoardTurn.Sequencing;

namespace BoardTurn
{
    /// <summary>
    /// What a turn needs from the game around it. In an engine this is the scene with its camera, its physics and its
    /// interface. In a test it is a few lines of code.
    /// </summary>
    public interface ITable
    {
        bool IsDieAtRest { get; }

        Quaternion DieRotation { get; }

        void ThrowDie();

        IEnumerable<Wait> TurnCamera(int side);

        IEnumerable<Wait> MovePawn(int square);

        /// <summary>Ends when the player has answered.</summary>
        IEnumerable<Wait> AskQuestion(int square);
    }
}
