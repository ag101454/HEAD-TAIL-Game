using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HEAD_TAIL_1._0.Classes
{
    public class Player
    {
        public int PlayerId { get; set; }          // PK
        public string TeamName { get; set; }

        // Navigation
        public ICollection<Batsman> BatsmanStats { get; set; }
        public ICollection<Bowler> BowlerStats { get; set; }
    }
}
