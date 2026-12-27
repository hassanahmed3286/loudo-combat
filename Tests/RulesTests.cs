using System;
using LudoCombat.Core;

public static class RulesTests
{
    private static int checks;
    private static void Check(bool condition,string message)
    {
        checks++;if(!condition)throw new Exception("FAIL: "+message);
    }
    public static string Run()
    {
        checks=0;
        var rules=new LudoRules();
        Check(rules.Pawns.Length==16,"four pawns per player");
        rules.Roll(4);Check(rules.CurrentPlayer==1&&rules.Phase==TurnPhase.Roll,"no move passes");
        rules.Roll(6);Check(rules.LegalMoves().Count==4,"six deploys");
        var pawn=rules.Pawns[4];rules.BeginMove(pawn);rules.CompleteMove();
        Check(pawn.Progress==0&&rules.CurrentPlayer==1,"deploy and extra turn");
        rules.Roll(6);rules.BeginMove(pawn);rules.CompleteMove();rules.Roll(6);
        Check(rules.CurrentPlayer==2&&pawn.Progress==6,"third six forfeits only third roll");

        rules=new LudoRules();rules.Pawns[0].Progress=8;rules.Pawns[4].Progress=50;rules.Roll(3);
        Check(rules.CaptureTargets(rules.Pawns[0]).Count==1,"capture across track wrap");
        var result=rules.BeginMove(rules.Pawns[0]);
        Check(result.Captured.Count==1&&rules.Pawns[4].Progress==-1,"capture returns victim");
        Check(!rules.Roll(6),"input locked while resolving");
        rules.CompleteMove();Check(rules.CurrentPlayer==0&&rules.Phase==TurnPhase.Roll,"capture bonus");

        rules=new LudoRules();rules.Pawns[0].Progress=5;rules.Pawns[4].Progress=47;rules.Roll(3);
        Check(rules.CaptureTargets(rules.Pawns[0]).Count==0,"star safe from capture");
        rules.BeginMove(rules.Pawns[0]);rules.CompleteMove();Check(rules.Pawns[4].Progress==47,"safe opponent stays");

        rules=new LudoRules();rules.Pawns[0].Progress=8;rules.Pawns[4].Progress=50;rules.Pawns[5].Progress=50;rules.Roll(4);
        Check(rules.CurrentPlayer==1,"cannot pass enemy blockade");
        rules=new LudoRules();rules.Pawns[0].Progress=8;rules.Pawns[4].Progress=50;rules.Pawns[5].Progress=50;rules.Roll(3);
        Check(rules.CurrentPlayer==1,"cannot land on enemy blockade");

        rules=new LudoRules();rules.Pawns[0].Progress=55;rules.Roll(2);
        Check(rules.Pawns[0].Progress==55&&rules.CurrentPlayer==1,"exact roll required");
        rules=new LudoRules();rules.Pawns[0].Progress=55;rules.Roll(1);rules.BeginMove(rules.Pawns[0]);rules.CompleteMove();
        Check(rules.Pawns[0].IsHome&&rules.CurrentPlayer==0,"home bonus");
        rules=new LudoRules();for(int i=0;i<3;i++)rules.Pawns[i].Progress=LudoRules.Finish;
        rules.Pawns[3].Progress=55;rules.Roll(1);rules.BeginMove(rules.Pawns[3]);rules.CompleteMove();
        Check(rules.Winner==0&&rules.Phase==TurnPhase.Won,"all four home wins");
        Check(!rules.Roll(6),"winner cannot roll");

        rules=new LudoRules();rules.Pawns[0].Progress=49;rules.Roll(2);rules.BeginMove(rules.Pawns[0]);rules.CompleteMove();
        Check(rules.Pawns[0].Progress==51&&LudoRules.TrackCell(0,51)==-1,"enter private home lane");
        for(int p=0;p<4;p++)for(int step=0;step<=50;step++)Check(LudoRules.TrackCell(p,step)==(p*13+step)%52,"rotated tracks");
        rules=new LudoRules();rules.Roll(6);
        Check(!rules.CanMove(new Pawn(0,0)),"reject foreign pawn references");
        bool threw=false;try{rules.BeginMove(rules.Pawns[4]);}catch(InvalidOperationException){threw=true;}Check(threw,"reject opponent move");
        rules=new LudoRules();threw=false;try{rules.Roll(7);}catch(ArgumentOutOfRangeException){threw=true;}Check(threw,"reject invalid dice");

        // Seeded complete games exercise legal moves, turn rotation, captures and termination.
        int completed=0,totalTurns=0;
        for(int seed=0;seed<500;seed++)
        {
            rules=new LudoRules();var random=new Random(seed);int actions=0;
            while(rules.Winner<0&&actions++<10000)
            {
                if(rules.Phase==TurnPhase.Roll)rules.Roll(random.Next(1,7));
                else if(rules.Phase==TurnPhase.SelectPawn)
                {
                    var move=rules.ChooseBotMove(random);Check(move!=null&&rules.CanMove(move),"bot chooses legal move");
                    rules.BeginMove(move);rules.CompleteMove();
                }
                foreach(var piece in rules.Pawns)Check(piece.Progress>=-1&&piece.Progress<=LudoRules.Finish,"pawn in bounds");
            }
            Check(rules.Winner>=0,"seed "+seed+" terminates");completed++;totalTurns+=rules.TurnNumber;
            Check(rules.HomeCount(rules.Winner)==4,"winner owns four finished pawns");
        }
        return "PASS: "+checks+" assertions; "+completed+" complete seeded bot matches; "+totalTurns+" turns.";
    }
}
