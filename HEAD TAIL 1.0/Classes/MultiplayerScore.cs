using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HEAD_TAIL_1._0.Classes
{
    public class MultiplayerScore
    {
        public int ScoreId { get; set; }              // PK
        public int MatchId { get; set; }              // FK → MultiplayerMatch

        public int Player1Runs { get; set; }
        public int Player1Wickets { get; set; }
        public int Player1Balls { get; set; }

        public int Player2Runs { get; set; }
        public int Player2Wickets { get; set; }
        public int Player2Balls { get; set; }

        // Navigation
        public MultiplayerMatch Match { get; set; }
    }
}
