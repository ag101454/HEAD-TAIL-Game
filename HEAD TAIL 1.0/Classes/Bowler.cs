using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HEAD_TAIL_1._0.Classes
{
    public class Bowler
    {
        public int BowlerId { get; set; }            // PK

        public int PlayerId { get; set; }            // FK → Player
        public int MatchId { get; set; }             // FK → Match

        public int Balls { get; set; }
        public int Wickets { get; set; }

        // Navigation
        public Player Player { get; set; }
    }
}
