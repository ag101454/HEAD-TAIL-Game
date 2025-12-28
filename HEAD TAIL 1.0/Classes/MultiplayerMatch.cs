using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HEAD_TAIL_1._0.Classes
{
    public class MultiplayerMatch
    {
        public int MatchId { get; set; }            // PK
        public DateTime MatchDate { get; set; }
        public int Target { get; set; }

        public int Player1Id { get; set; }          // FK → Player
        public int Player2Id { get; set; }          // FK → Player
        public int? WinnerPlayerId { get; set; }    // FK → Player

        // Navigation
        public Player Player1 { get; set; }
        public Player Player2 { get; set; }
        public Player Winner { get; set; }

        public MultiplayerScore Score { get; set; }
        public MOM ManOfMatch { get; set; }
    }
}
