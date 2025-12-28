using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HEAD_TAIL_1._0.Classes
{
    public class MOM
    {
        public int MOMId { get; set; }                // PK

        public int MatchId { get; set; }              // FK → Match
        public int PlayerId { get; set; }             // FK → Player

        public string Reason { get; set; }

        // Navigation
        public Player Player { get; set; }
    }
}
