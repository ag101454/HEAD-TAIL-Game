using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HEAD_TAIL_1._0.Classes
{
    public class SingleplayerMatch
    {
        public int MatchId { get; set; }            // PK
        public DateTime MatchDate { get; set; }
        public int Target { get; set; }

        public int PlayerId { get; set; }           // FK → Player
        public int? WinnerPlayerId { get; set; }    // FK → Player

        // Navigation
        public Player Player { get; set; }
        public Player Winner { get; set; }

        public SingleplayerScore Score { get; set; }
        public MOM ManOfMatch { get; set; }
    }
}
