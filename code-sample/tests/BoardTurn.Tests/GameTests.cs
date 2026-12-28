using System;
using System.Collections.Generic;
using System.Linq;
using BoardTurn.Board;
using BoardTurn.Simulation;
using NUnit.Framework;

namespace BoardTurn.Tests
{
    public class GameTests
    {
        private static readonly TimeSpan Frame = TimeSpan.FromSeconds(1) / 50;

        [Test]
        public void Nobody_can_roll_during_a_turn()
        {
            var table = new SimulatedTable(seed: 1);
            var game = new Game(new Ring(squares: 12), table);

            Assert.That(game.Roll(), Is.True);
            Assert.That(game.Roll(), Is.False);

            Finish(game, table);
            Assert.That(game.Roll(), Is.True);
        }

        [Test]
        public void Three_hundred_games_ask_every_question_exactly_once()
        {
            for (int seed = 0; seed < 300; seed++)
            {
                var questions = new List<string>();
                var table = new SimulatedTable(seed);
                table.Happened += text =>
                {
                    if (text.StartsWith("The question", StringComparison.Ordinal))
                    {
                        questions.Add(text);
                    }
                };
                var ring = new Ring(squares: 12);
                var game = new Game(ring, table);

                while (game.Roll())
                {
                    Finish(game, table);
                }

                Assert.That(ring.IsComplete, Is.True, $"Game {seed}");
                Assert.That(game.Turns, Is.EqualTo(12), $"Game {seed}");
                Assert.That(questions.Distinct().Count(), Is.EqualTo(12), $"Game {seed}");
            }
        }

        [Test]
        public void A_die_that_leans_is_thrown_again_in_the_same_turn()
        {
            var table = new SimulatedTable(seed: 0);
            int leaning = 0;
            table.Happened += text => leaning += text.Contains("leans", StringComparison.Ordinal) ? 1 : 0;
            var game = new Game(new Ring(squares: 200), table);

            while (game.Roll())
            {
                Finish(game, table);
            }

            Assert.That(leaning, Is.GreaterThan(0));
            Assert.That(table.Throws, Is.EqualTo(game.Turns + leaning));
        }

        private static void Finish(Game game, SimulatedTable table)
        {
            while (game.IsTurnRunning)
            {
                table.Step();
                game.Tick(Frame);
            }
        }
    }
}
