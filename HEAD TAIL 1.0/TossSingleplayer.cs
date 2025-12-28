using System;
using System.Drawing;
using System.Windows.Forms;

namespace HEAD_TAIL_1._0
{
    public partial class TossSingleplayer : Form
    {
        public string player;
        public string computer = "Computer";
        public string tosswinner;
        private Random rand = new Random(); // Single instance [web:11][web:14]

        public TossSingleplayer()
        {
            InitializeComponent();
        }

        private void TossSingleplayer_Load(object sender, EventArgs e)
        {
            gbheadtail.Visible = false;
            gbBatBowl.Visible = false;
            labeltosswinner.Visible = false;
            btntoss.Visible = false;
            btntoss.Enabled = false;
            btnbatbowl.Visible = false;
            btnbatbowl.Enabled = false;
            if (pictureBox1 != null) pictureBox1.Visible = true; 
            if (pictureBox2 != null) pictureBox2.Visible = true;
            gbheadtail.Size=gbBatBowl.Size = new Size(300, 120);  // Width=300, Height=120 [web:31]
            gbheadtail.Font = gbBatBowl.Font = new Font("Arial", 20, FontStyle.Bold);  // Font size 12, bold [web:30]

        }

        private void btnteams_Click(object sender, EventArgs e)
        {
            player = comboteam1.Text;
            computer = comboteam2.Text;

            if (string.IsNullOrEmpty(player) || string.IsNullOrEmpty(computer))
            {
                MessageBox.Show("Please select both teams first!");
                return;
            }

            if (player == computer)
            {
                MessageBox.Show("Please select two different teams!");
                return;
            }

            // Hide team selection controls
            comboteam1.Visible = false;
            comboteam2.Visible = false;
            btnteams.Visible = false;

            // Safe team picture assignment [web:25]
            SetTeamImageSafe(pictureBox1, player);
            SetTeamImageSafe(pictureBox2, computer);

            // Decide who calls the toss
            bool computerCalls = rand.Next(0, 2) == 1; // Reuse single Random [web:24]

            gbheadtail.Visible = true;
            gbheadtail.Enabled = true;

            if (computerCalls)
            {
                PerformComputerToss(); // Separate method for clean flow
            }
            else
            {
                gbheadtail.Text = "Player will call the toss! Choose:";
                btntoss.Visible = true;
                btntoss.Enabled = true;
            }
        }

        private void SetTeamImageSafe(PictureBox pb, string team)
        {
            if (pb == null) return;
            switch (team)
            {
                case "Pakistan": pb.Image = Properties.Resources.pak; break;
                case "India": pb.Image = Properties.Resources.ind; break;
                case "Australia": pb.Image = Properties.Resources.aus; break;
                case "England": pb.Image = Properties.Resources.eng; break;
                case "New Zealand": pb.Image = Properties.Resources.nz; break;
                case "South Africa": pb.Image = Properties.Resources.sa; break;
                default: pb.Image = null; break;
            }
        }

        private void PerformComputerToss()
        {
            gbheadtail.Text = "Computer will make the call!";
            string computerCall = rand.Next(0, 2) == 0 ? "HEAD" : "TAIL";
            string coin = rand.Next(0, 2) == 0 ? "HEAD" : "TAIL";

            MessageBox.Show($"Computer calls {computerCall}!\nCoin shows: {coin}");

            tosswinner = (computerCall == coin) ? computer : player;
            MessageBox.Show($"{tosswinner} won the toss!");

            if (tosswinner == computer)
            {
                bool computerBats = rand.Next(0, 2) == 0;
                MessageBox.Show($"Computer chooses to {(computerBats ? "Bat" : "Bowl")} first.");
                LaunchSingleplayer(computerBats ? computer : player, computerBats ? player : computer);
            }
            else
            {
                // Player won toss, show bat/bowl choice
                ShowPlayerBatBowlChoice(coin);
            }
        }

        private void ShowPlayerBatBowlChoice(string coin)
        {
            gbBatBowl.Visible = true;
            gbBatBowl.Enabled = true;
            gbBatBowl.Text = $"Coin shows: {coin}\n{player} won toss!";
            btnbatbowl.Visible = true;
            btnbatbowl.Enabled = true;
            labeltosswinner.Text = $"{player} won the toss!";
            labeltosswinner.Visible = true;
            gbheadtail.Visible=false; 
            gbheadtail.Enabled = false;
        }

        private void btntoss_Click(object sender, EventArgs e)
        {
            string playerCall = radioHead.Checked ? "HEAD" : radioTail.Checked ? "TAIL" : "";
            if (string.IsNullOrEmpty(playerCall))
            {
                MessageBox.Show("Please select Head or Tail!");
                return;
            }

            string coin = rand.Next(0, 2) == 0 ? "HEAD" : "TAIL";
            tosswinner = (playerCall == coin) ? player : computer;

            gbheadtail.Visible = false;
            btntoss.Visible = false;

            if (tosswinner == player)
            {
                ShowPlayerBatBowlChoice(coin);
            }
            else
            {
                bool computerBats = rand.Next(0, 2) == 0;
                MessageBox.Show($"Computer chooses to {(computerBats ? "Bat" : "Bowl")} first.");
                LaunchSingleplayer(computerBats ? computer : player, computerBats ? player : computer);
                this.Close();
            }
        }

        private void btnbatbowl_Click(object sender, EventArgs e)
        {
            bool playerBats = radioBat.Checked;
            LaunchSingleplayer(playerBats ? player : computer, playerBats ? computer : player);
            this.Close();
        }

        private void LaunchSingleplayer(string battingFirst, string bowlingFirst)
        {
            Singleplayer game = new Singleplayer(battingFirst, bowlingFirst);
            game.ShowDialog();
        }

        // Empty event handlers remain unchanged
        private void comboteam1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void comboteam2_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}
