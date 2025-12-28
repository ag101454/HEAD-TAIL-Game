using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HEAD_TAIL_1._0
{
    public partial class MatchSummary : Form
    {
        public MatchSummary(string team1, int team1Runs, int team1Wickets, int team1Balls,
            string batsman1, int batsman1Runs, int batsman1Balls,
            string bowler1, int bowler1Wickets, int bowler1Balls,
            string team2, int team2Runs, int team2Wickets, int team2Balls,
            string batsman2, int batsman2Runs, int batsman2Balls,
            string bowler2, int bowler2Wickets, int bowler2Balls,
            string winner, string mom)
        {
            InitializeComponent();

            lblInnings1Header.Text = $"Innings 1: {team1}";
            lblInnings1Score.Text = $"{team1Runs}/{team1Wickets} ({team1Balls / 6}.{team1Balls % 6} Overs)";
            lblInnings1Batsman.Text = $"{batsman1} {batsman1Runs}({batsman1Balls})";
            lblInnings1Bowler.Text = $"{bowler1} {bowler1Wickets}/{team1Runs} ({bowler1Balls / 6}.{bowler1Balls % 6})";

            // Innings 2
            lblInnings2Header.Text = $"Innings 2: {team2}";
            lblInnings2Score.Text = $"{team2Runs}/{team2Wickets} ({team2Balls / 6}.{team2Balls % 6} Overs)";
            lblInnings2Batsman.Text = $"{batsman2} {batsman2Runs}({batsman2Balls})";
            lblInnings2Bowler.Text = $"{bowler2} {bowler2Wickets}/{team2Runs} ({bowler2Balls / 6}.{bowler2Balls % 6})";

            // Result
            lblResult.Text = $"Result: {winner} won";
            lblMom.Text = $"🏆 Man of the Match: {mom}";
        }

        private void MatchSummary_Load(object sender, EventArgs e)
        {

        }

        private void lblMOM_Click(object sender, EventArgs e)
        {

        }

        private void lblInnings2Bowler_Click(object sender, EventArgs e)
        {

        }
    }
}
