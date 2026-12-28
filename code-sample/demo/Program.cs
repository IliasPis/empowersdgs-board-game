using System;
using System.Globalization;
using BoardTurn;
using BoardTurn.Board;
using BoardTurn.Simulation;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

TimeSpan frame = TimeSpan.FromSeconds(1) / 50;
TimeSpan time = TimeSpan.Zero;

Console.WriteLine("The first two turns on a board with twelve squares");
var table = new SimulatedTable(seed: 95);
table.Happened += text => Console.WriteLine($"{time.TotalSeconds,6:F1} s  {text}");
var game = new Game(new Ring(squares: 12), table);

for (int turn = 1; turn <= 2; turn++)
{
    Console.WriteLine($"  Turn {turn}");
    game.Roll();
    Finish(game, table);
}

Console.WriteLine();
int games = 1000;
int turns = 0;
int throws = 0;

for (int seed = 0; seed < games; seed++)
{
    var nextTable = new SimulatedTable(seed);
    var nextGame = new Game(new Ring(squares: 12), nextTable);

    while (nextGame.Roll())
    {
        Finish(nextGame, nextTable);
    }

    turns += nextGame.Turns;
    throws += nextTable.Throws;
}

Console.WriteLine($"{games:N0} complete games: {(double)turns / games:F0} turns each, one for every square.");
Console.WriteLine($"{throws - turns:N0} of {throws:N0} throws ended with a leaning die and were repeated.");

void Finish(Game running, SimulatedTable simulation)
{
    while (running.IsTurnRunning)
    {
        time += frame;
        simulation.Step();
        running.Tick(frame);
    }
}
