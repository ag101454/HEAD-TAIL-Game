using System;
using System.Windows.Forms;
using System.Drawing;

namespace HEAD_TAIL_1._0
{
    public partial class Toss : Form
    {
        public string player1;
        public string player2;
        public string decider;
        public string tosswinner;
        public string tossloser;
        public string chose;
        public Toss()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            gbheadtail.Visible = false;
            gbBatBowl.Visible = false;
            labeltosswinner.Visible = false;
            btnbatbowl.Visible = false;
            btntoss.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Random toss
            Random random = new Random();
            int tossResult = random.Next(0, 2);

            string tosscall = tossResult == 0 ? "HEAD" : "TAIL";

            string playercall;
            if (radioHead.Checked)
                playercall = "HEAD";
            else if (radioTail.Checked)
                playercall = "TAIL";

            else
            {
                MessageBox.Show("Please choose Head or Tail!");
                return;
            }

            tosswinner = (playercall == tosscall) ? decider : tossloser;

            gbBatBowl.Visible = true;
            gbBatBowl.Text= $"Coin shows: {tosscall}\n{tosswinner} won the toss!";
            gbBatBowl.Enabled = true;
            labeltosswinner.Visible = true;
            labeltosswinner.Enabled = true;
            labeltosswinner.Text = $"Coin shows: {tosscall}\n{tosswinner} won the toss!";

            btnbatbowl.Visible = true;
            btnbatbowl.Enabled = true;
            gbheadtail.Visible = false;
            btntoss.Visible = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            player1 = comboteam1.Text;
            player2 = comboteam2.Text;
            labelteam1.Visible = false;
            labelteam2.Visible = false;

            if (string.IsNullOrEmpty(player1) || string.IsNullOrEmpty(player2))
            {
                MessageBox.Show("Please select both teams first!");
                return;
            }

            if (player1 == player2)
            {
                MessageBox.Show("Please select two different teams!");
                return;
            }

            // Lock team selection
            comboteam1.Visible = false;
            comboteam2.Visible = false;
            btnteams.Visible = false;

            // UI control
            gbheadtail.Visible = true;
            gbheadtail.Enabled = true;
            btntoss.Enabled = true;
            btntoss.Visible = true;

            // Decide who calls the toss
            Random random = new Random();
            int tosscaller = random.Next(0, 2);

            if (tosscaller == 0)
            {
                decider = player1;
                tossloser = player2;
            }
            else
            {
                decider = player2;
                tossloser = player1;
            }

            gbheadtail.Text = decider + " will call the toss";
        }

        

        private void button3_Click(object sender, EventArgs e)
        {
            if (!radioBat.Checked && !radioBowl.Checked)
            {
                MessageBox.Show("Please choose Bat or Bowl!");
                return;
            }

            string battingTeam;
            string bowlingTeam;

            if (radioBat.Checked)
            {
                battingTeam = tosswinner;
                bowlingTeam = (tosswinner == player1) ? player2 : player1;
            }
            else
            {
                bowlingTeam = tosswinner;
                battingTeam = (tosswinner == player1) ? player2 : player1;
            }

            Multiplayer m = new Multiplayer(battingTeam, bowlingTeam);
            m.ShowDialog();

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateTeamImage(comboteam1.Text, pictureBox1);
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateTeamImage(comboteam2.Text, pictureBox2);
        }

        private void UpdateTeamImage(string selectedTeam, PictureBox pictureBox)
        {
            switch (selectedTeam)
            {
                case "Pakistan":
                    pictureBox.Image = Properties.Resources.pak;
                    break;
                case "India":
                    pictureBox.Image = Properties.Resources.ind;
                    break;
                case "Australia":
                    pictureBox.Image = Properties.Resources.aus;
                    break;
                case "England":
                    pictureBox.Image = Properties.Resources.eng;
                    break;
                case "New Zealand":
                    pictureBox.Image = Properties.Resources.nz;
                    break;
                case "South Africa":
                    pictureBox.Image = Properties.Resources.sa;
                    break;
                default:
                    pictureBox.Image = null;
                    break;
            }
        }

        // Empty event handlers
        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void radioButton2_CheckedChanged(object sender, EventArgs e) { }
        private void slideTImer_Tick_1(object sender, EventArgs e) { }
        private void gbheadtail_Paint(object sender, PaintEventArgs e) { }

        private void labeltosswinner_Click(object sender, EventArgs e)
        {

        }
    }
}