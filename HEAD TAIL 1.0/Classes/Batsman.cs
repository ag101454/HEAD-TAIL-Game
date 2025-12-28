using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HEAD_TAIL_1._0.Classes
{
    public class Batsman
    {
        public int BatsmanId { get; set; }           // PK

        public int PlayerId { get; set; }            // FK → Player
        public int MatchId { get; set; }             // FK → Match

        public int Runs { get; set; }
        public int Balls { get; set; }

        // Navigation
        public Player Player { get; set; }
    }
}
