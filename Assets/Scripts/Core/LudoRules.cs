using System;
using System.Collections.Generic;

namespace LudoCombat.Core
{
    public enum TurnPhase { Roll, SelectPawn, Resolving, Won }
    public enum Weapon { Sword, Dagger, Blaster, Hammer }

    [Serializable]
    public sealed class Pawn
    {
        public int Player;
        public int Index;
        public int Progress = -1;
        public bool IsHome { get { return Progress == LudoRules.Finish; } }
        public Pawn(int player, int index) { Player = player; Index = index; }
    }

    public sealed class MoveResult
    {
        public Pawn Pawn;
        public int From;
        public int To;
        public readonly List<Pawn> Captured = new List<Pawn>();
        public bool ReachedHome;
        public bool ExtraTurn;
    }

    /// <summary>Engine-independent rules. The view never decides a legal move or capture.</summary>
    public sealed class LudoRules
    {
        public const int Finish = 56;
        public static readonly int[] SafeCells = { 0, 8, 13, 21, 26, 34, 39, 47 };
        public readonly Pawn[] Pawns = new Pawn[16];
        public int CurrentPlayer { get; private set; }
        public int Dice { get; private set; }
        public int ConsecutiveSixes { get; private set; }
        public int Winner { get; private set; } = -1;
        public TurnPhase Phase { get; private set; }
        public int TurnNumber { get; private set; } = 1;
        public string Notice { get; private set; } = "Roll a six to deploy a pawn.";
        private MoveResult pending;

        public LudoRules()
        {
            for (int p = 0; p < 4; p++)
                for (int i = 0; i < 4; i++) Pawns[p * 4 + i] = new Pawn(p, i);
        }

        public static int TrackCell(int player, int progress)
        {
            return progress < 0 || progress > 50 ? -1 : (player * 13 + progress) % 52;
        }

        public static bool IsSafe(int cell) { return Array.IndexOf(SafeCells, cell) >= 0; }

        public bool Roll(int value)
        {
            if (Phase != TurnPhase.Roll) return false;
            if (value < 1 || value > 6) throw new ArgumentOutOfRangeException("value");
            Dice = value;
            ConsecutiveSixes = value == 6 ? ConsecutiveSixes + 1 : 0;
            if (ConsecutiveSixes == 3)
            {
                Notice = "Three sixes! The third roll forfeits the turn.";
                NextPlayer();
                return true;
            }
            Phase = TurnPhase.SelectPawn;
            if (LegalMoves().Count == 0)
            {
                Notice = "No legal move. Turn passed.";
                NextPlayer();
            }
            else Notice = "Choose a highlighted pawn.";
            return true;
        }

        public List<Pawn> LegalMoves()
        {
            var moves = new List<Pawn>();
            if (Phase != TurnPhase.SelectPawn) return moves;
            foreach (var pawn in Pawns) if (CanMove(pawn)) moves.Add(pawn);
            return moves;
        }

        public bool CanMove(Pawn pawn)
        {
            if (pawn == null || Array.IndexOf(Pawns, pawn) < 0 || Phase != TurnPhase.SelectPawn || pawn.Player != CurrentPlayer || pawn.IsHome) return false;
            if (pawn.Progress < 0) return Dice == 6;
            if (pawn.Progress + Dice > Finish) return false;
            // A pair of enemies on an unprotected cell forms a blockade.
            for (int step = pawn.Progress + 1; step <= pawn.Progress + Dice; step++)
            {
                int cell = TrackCell(pawn.Player, step);
                if (cell < 0 || IsSafe(cell)) continue;
                for (int other = 0; other < 4; other++)
                {
                    if (other == pawn.Player) continue;
                    int count = 0;
                    foreach (var enemy in Pawns)
                        if (enemy.Player == other && TrackCell(other, enemy.Progress) == cell) count++;
                    if (count >= 2) return false;
                }
            }
            return true;
        }

        public List<Pawn> CaptureTargets(Pawn pawn)
        {
            var targets = new List<Pawn>();
            if (!CanMove(pawn)) return targets;
            int to = pawn.Progress < 0 ? 0 : pawn.Progress + Dice;
            int cell = TrackCell(pawn.Player, to);
            if (cell < 0 || IsSafe(cell)) return targets;
            foreach (var enemy in Pawns)
                if (enemy.Player != pawn.Player && TrackCell(enemy.Player, enemy.Progress) == cell) targets.Add(enemy);
            return targets;
        }

        public MoveResult BeginMove(Pawn pawn)
        {
            if (!CanMove(pawn)) throw new InvalidOperationException("Illegal move.");
            var result = new MoveResult { Pawn = pawn, From = pawn.Progress, To = pawn.Progress < 0 ? 0 : pawn.Progress + Dice };
            result.Captured.AddRange(CaptureTargets(pawn));
            result.ReachedHome = result.To == Finish;
            result.ExtraTurn = Dice == 6 || result.ReachedHome || result.Captured.Count > 0;
            pawn.Progress = result.To;
            foreach (var target in result.Captured) target.Progress = -1;
            pending = result;
            Phase = TurnPhase.Resolving;
            return result;
        }

        public void CompleteMove()
        {
            if (Phase != TurnPhase.Resolving || pending == null) throw new InvalidOperationException("No move is resolving.");
            int home = 0;
            foreach (var pawn in Pawns) if (pawn.Player == CurrentPlayer && pawn.IsHome) home++;
            if (home == 4)
            {
                Winner = CurrentPlayer;
                Phase = TurnPhase.Won;
                Notice = "All four pawns home. Victory!";
            }
            else if (pending.ExtraTurn)
            {
                Phase = TurnPhase.Roll;
                Notice = pending.Captured.Count > 0 ? "Capture! Roll again." : pending.ReachedHome ? "Pawn home! Roll again." : "Six! Roll again.";
            }
            else { Notice = "Next player. Roll the dice."; NextPlayer(); }
            pending = null;
        }

        private void NextPlayer()
        {
            CurrentPlayer = (CurrentPlayer + 1) % 4;
            ConsecutiveSixes = 0;
            Phase = TurnPhase.Roll;
            TurnNumber++;
        }

        public int HomeCount(int player)
        {
            int total = 0;
            foreach (var pawn in Pawns) if (pawn.Player == player && pawn.IsHome) total++;
            return total;
        }

        public Pawn ChooseBotMove(Random random)
        {
            var legal = LegalMoves();
            Pawn best = null;
            double bestScore = double.NegativeInfinity;
            foreach (var pawn in legal)
            {
                int to = pawn.Progress < 0 ? 0 : pawn.Progress + Dice;
                double score = random.NextDouble() * 3 + to * 0.1;
                if (to == Finish) score += 100;
                score += CaptureTargets(pawn).Count * 70;
                if (pawn.Progress < 0) score += 16;
                int cell = TrackCell(pawn.Player, to);
                if (IsSafe(cell)) score += 10;
                if (cell >= 0 && !IsSafe(cell))
                    foreach (var enemy in Pawns)
                    {
                        int enemyCell = TrackCell(enemy.Player, enemy.Progress);
                        if (enemy.Player == pawn.Player || enemyCell < 0) continue;
                        int distance = (cell - enemyCell + 52) % 52;
                        if (distance >= 1 && distance <= 6 && enemy.Progress + distance <= 50) score -= 9;
                    }
                if (score > bestScore) { best = pawn; bestScore = score; }
            }
            return best;
        }
    }
}
