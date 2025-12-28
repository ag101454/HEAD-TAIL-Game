using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HEAD_TAIL_1._0.Classes
{
    public class SingleplayerScore
    {
        public int ScoreId { get; set; }              // PK
        public int MatchId { get; set; }              // FK → SingleplayerMatch

        public int PlayerRuns { get; set; }
        public int PlayerWickets { get; set; }
        public int PlayerBalls { get; set; }

        public int ComputerRuns { get; set; }
        public int ComputerWickets { get; set; }
        public int ComputerBalls { get; set; }

        // Navigation
        public SingleplayerMatch Match { get; set; }
    }
}
