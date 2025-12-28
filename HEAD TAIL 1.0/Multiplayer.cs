using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HEAD_TAIL_1._0
{
    public partial class Multiplayer : Form
    {
      




        // Match constants
        int wicketsLimit = 2;

        // First innings
        int p1_runs = 0;
        int p1_wickets = 0;
        int p1_balls = 0;

        // Second innings
        int p2_runs = 0;
        int p2_wickets = 0;
        int p2_balls = 0;

        int target = 0;
        bool secondInnings = false;     // false = first innings, true = second innings
            
        string batsman1;
        string bowler1;

        string batsman2;
        string bowler2;

       public string team1;
       public string team2;
        int player1Id;
        int player2Id;
        public Multiplayer(string p1, string p2)
        {
            InitializeComponent();
            
            string constring = "Server=DESKTOP-KUM52JP\\SQLEXPRESS;Initial Catalog=HeadTail;Integrated Security=True;TrustServerCertificate=True";

            team1 = p1;
            team2 = p2;
            label1.Text = team1;
            label2.Text = team2;

            if(team1 == "Pakistan")
            {
                batsman1 = "Babar"; bowler2 = "Amir";
                pBteam1.Image = Properties.Resources.pak;
            }
            else if (team1 == "India")
            {
                batsman1 = "Virat"; bowler2 = "Bumrah";
                pBteam1.Image = Properties.Resources.ind;
            }
            else if (team1 == "Australia")
            {
                batsman1 = "Maxwell"; bowler2 = "Starc";
                pBteam1.Image = Properties.Resources.aus;
            }
            else if (team1 == "England")
            {
                batsman1 = "Stokes"; bowler2 = "Archer";
                pBteam1.Image = Properties.Resources.eng;
            }
            else if (team1 == "New Zealand")
            {
                batsman1 = "Guptill"; bowler2 = "Boult";
                pBteam1.Image = Properties.Resources.nz;
            }
            else if (team1 == "South Africa")
            {
                batsman1 = "Miller"; bowler2 = "Steyn";
                pBteam1.Image = Properties.Resources.sa;
            }

            using (SqlConnection conn = new SqlConnection(constring))
            {
                conn.Open();

                string query = "INSERT INTO Player (PlayerName, TeamName) VALUES (@PlayerName, @TeamName)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PlayerName", batsman1); // string
                    cmd.Parameters.AddWithValue("@TeamName", team1);     // string
                    cmd.ExecuteNonQuery();
                }
            }
            
            if (team2 == "Pakistan")
            {
                batsman2 = "Babar"; bowler1 = "Amir";
                pBTeam2.Image = Properties.Resources.pak;
            }
            else if (team2 == "India")
            {
                batsman2 = "Virat"; bowler1 = "Bumrah";
                pBTeam2.Image = Properties.Resources.ind;
            }
            else if (team2 == "Australia")
            {
                batsman2 = "Maxwell"; bowler1 = "Starc";
                pBTeam2.Image = Properties.Resources.aus;
            }
            else if (team2 == "England")
            {
                batsman2 = "Stokes"; bowler1 = "Archer";
                pBTeam2.Image = Properties.Resources.eng;
            }
            else if (team2 == "New Zealand")
            {
                batsman2 = "Guptill"; bowler1 = "Boult";
                pBTeam2.Image = Properties.Resources.nz;
            }
            else if (team2 == "South Africa")
            {
                batsman2 = "Miller"; bowler1 = "Steyn";
                pBTeam2.Image = Properties.Resources.sa;
            }

            using (SqlConnection conn = new SqlConnection(constring))
            {
                conn.Open();

                string query = "INSERT INTO Player (PlayerName, TeamName) VALUES (@PlayerName, @TeamName)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PlayerName", batsman2); // string
                    cmd.Parameters.AddWithValue("@TeamName", team2);     // string
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            int batNum, bowlNum;

           

            // SAFE INPUT READING
            try
            {
                batNum = int.Parse(textBox1.Text);
                bowlNum = int.Parse(textBox2.Text);

                if (batNum < 1 || batNum > 6 || bowlNum < 1 || bowlNum > 6)
                {
                    MessageBox.Show("Only numbers 1–6 allowed!");
                    return;
                }
            }
            catch
            {
                MessageBox.Show("Enter valid numbers!");
                return;
            }

            // -----------------------------
            //          FIRST INNINGS
            // -----------------------------
            if (!secondInnings)
            {
                p1_balls++;

                // OUT
                if (batNum == bowlNum)
                {
                    p1_wickets++;
                    label3.Text = batsman1 + " OUT!";
                    label6.Text = $"{p1_wickets}";

                    if (p1_wickets == wicketsLimit)
                    {
                        EndFirstInnings();
                        return;
                    }
                }
                else
                {
                    p1_runs += batNum;
                    label3.Text = batNum + " Runs!";
                }

                // Update score
                label4.Text = $"{p1_runs}/";
                label5.Text = $"{batsman1} {p1_runs}({p1_balls})*";
                label10.Text = $"{bowler1} {p1_wickets} ({p1_balls})";
                label7.Text = $"{p1_balls}";
            }

            // -----------------------------
            //          SECOND INNINGS
            // -----------------------------
            else
            {
                p2_balls++;

                // OUT
                if (batNum == bowlNum)
                {
                    p2_wickets++;
                    label3.Text = batsman2+" OUT!";
                    label6.Text = $"{p2_wickets}";

                    if (p2_wickets == wicketsLimit)
                    {
                        FinishMatch();
                        return;
                    }
                }
                else
                {
                    p2_runs += batNum;
                }

                // Scoreboard update
                label4.Text = $"{p2_runs}/";
                label5.Text = $"{batsman2} {p2_runs}({p2_balls})*";
                label10.Text =$"{bowler2} {p2_wickets} ({p2_balls})";
                label7.Text = $"{p2_balls}";
                label3.Text = batNum + " Runs!";

                // Chase complete early
                if (p2_runs >= target)
                {
                        MessageBox.Show($"🏆 {team2} WON!");
                    FinishMatch();
                    return;
                }
            }

        }
        // -----------------------------
        // END OF FIRST INNINGS
        // -----------------------------
        private void EndFirstInnings()
        {
            target = p1_runs + 1;
            secondInnings = true;

            MessageBox.Show($"🕢 Innings Over!\nTarget = {target}");

            // Reset UI for 2nd innings
            textBox1.Clear();
            textBox2.Clear();

            label3.Text = $"0\nTarget: {target}";
            label4.Text = "0/";
            label6.Text = "0";
            label5.Text = $"{batsman2} 0(0)*";
            label10.Text = $"{bowler2} 0(0)";
            label1.Text = team2;
            label2.Text = team1;
            Image temp = pBteam1.Image;
            pBteam1.Image = pBTeam2.Image;
            pBTeam2.Image = temp;
        }

        // -----------------------------
        // END OF MATCH
        // -----------------------------
        private void FinishMatch()
        {
            string winner;
            bool team2Won;

            if (p2_runs >= target)
            {
                winner = team2;
                team2Won = true;
            }
            else
            {
                winner = team1;
                team2Won = false;
            }

            string mom;

            if (team2Won)
            {
                mom = (p2_runs >= target || p2_runs > p1_runs) ? batsman2 : bowler2;
            }
            else
            {
                mom = (p1_runs >= p2_runs) ? batsman1 : bowler1;
            }

            MessageBox.Show($"🏆 {winner} WON!");

            string constring = "Data Source=DESKTOP-KUM52JP\\SQLEXPRESS;Initial Catalog=HeadTail;Integrated Security=True;TrustServerCertificate=True";

            player1Id = GetOrCreatePlayerId(batsman1,team1);
            player2Id= GetOrCreatePlayerId(batsman2,team2);

            // 1. Insert MultiplayerMatch and get the MatchId
            int matchId;
            using (SqlConnection conn = new SqlConnection(constring))
            {
                conn.Open();

                string queryMatch = @"INSERT INTO MultiplayerMatch (MatchDate, Target, Player1Id, Player2Id, WinnerPlayerId)
                          VALUES (@MatchDate, @Target, @Player1Id, @Player2Id, @WinnerPlayerId);
                          SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(queryMatch, conn))
                {
                    cmd.Parameters.AddWithValue("@MatchDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@Target", target);
                    cmd.Parameters.AddWithValue("@Player1Id", player1Id);
                    cmd.Parameters.AddWithValue("@Player2Id", player2Id);
                    cmd.Parameters.AddWithValue("@WinnerPlayerId", winner == team1 ? player1Id : player2Id);

                    matchId = Convert.ToInt32(cmd.ExecuteScalar()); // gets the inserted MatchId
                }

                // 2. Insert Batsman data
                string queryBatsman = @"INSERT INTO Batsman (PlayerId, MatchId, Runs, Balls)
                            VALUES (@PlayerId, @MatchId, @Runs, @Balls)";

                using (SqlCommand cmd = new SqlCommand(queryBatsman, conn))
                {
                    // Player 1
                    cmd.Parameters.AddWithValue("@PlayerId", player1Id);
                    cmd.Parameters.AddWithValue("@MatchId", matchId);
                    cmd.Parameters.AddWithValue("@Runs", p1_runs);
                    cmd.Parameters.AddWithValue("@Balls", p1_balls);
                    cmd.ExecuteNonQuery();

                    // Reset parameters and insert Player 2
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@PlayerId", player2Id);
                    cmd.Parameters.AddWithValue("@MatchId", matchId);
                    cmd.Parameters.AddWithValue("@Runs", p2_runs);
                    cmd.Parameters.AddWithValue("@Balls", p2_balls);
                    cmd.ExecuteNonQuery();
                }

                // 3. Insert Bowler data
                string queryBowler = @"INSERT INTO Bowler (PlayerId, MatchId, Balls, Wickets)
                           VALUES (@PlayerId, @MatchId, @Balls, @Wickets)";

                using (SqlCommand cmd = new SqlCommand(queryBowler, conn))
                {
                    // Player 1 as bowler
                    cmd.Parameters.AddWithValue("@PlayerId", player1Id);
                    cmd.Parameters.AddWithValue("@MatchId", matchId);
                    cmd.Parameters.AddWithValue("@Balls", p1_balls);
                    cmd.Parameters.AddWithValue("@Wickets", p1_wickets);
                    cmd.ExecuteNonQuery();

                    // Reset parameters and insert Player 2 as bowler
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@PlayerId", player2Id);
                    cmd.Parameters.AddWithValue("@MatchId", matchId);
                    cmd.Parameters.AddWithValue("@Balls", p2_balls);
                    cmd.Parameters.AddWithValue("@Wickets", p2_wickets);
                    cmd.ExecuteNonQuery();
                }

                // 4. Insert MOM (Man of the Match)
                string queryMOM = @"INSERT INTO MOM (MatchId, PlayerId, Reason)
                        VALUES (@MatchId, @PlayerId, @Reason)";

                using (SqlCommand cmd = new SqlCommand(queryMOM, conn))
                {
                    cmd.Parameters.AddWithValue("@MatchId", matchId);
                    cmd.Parameters.AddWithValue("@PlayerId", winner == team1 ? player1Id : player2Id);
                    cmd.Parameters.AddWithValue("@Reason", mom); // can be batsman name, bowler name, or description
                    cmd.ExecuteNonQuery();
                }
            }


            using (SqlConnection conn = new SqlConnection(constring))
            {
                conn.Open();

                string query = @"INSERT INTO MultiplayerScore
                     (MatchId, Player1Runs, Player1Wickets, Player1Balls, 
                      Player2Runs, Player2Wickets, Player2Balls)
                     VALUES
                     (@MatchId, @P1Runs, @P1Wickets, @P1Balls, 
                      @P2Runs, @P2Wickets, @P2Balls)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MatchId", matchId);
                    cmd.Parameters.AddWithValue("@P1Runs", p1_runs);
                    cmd.Parameters.AddWithValue("@P1Wickets", p1_wickets);
                    cmd.Parameters.AddWithValue("@P1Balls", p1_balls);
                    cmd.Parameters.AddWithValue("@P2Runs", p2_runs);
                    cmd.Parameters.AddWithValue("@P2Wickets", p2_wickets);
                    cmd.Parameters.AddWithValue("@P2Balls", p2_balls);

                    cmd.ExecuteNonQuery();
                }
            }


            // Show Match Summary
            MatchSummary summary = new MatchSummary(
                   team1, p1_runs, p1_wickets, p1_balls, batsman1, p1_runs, p1_balls, bowler1, p1_wickets, p1_balls,
                   team2, p2_runs, p2_wickets, p2_balls, batsman2, p2_runs, p2_balls, bowler2, p2_wickets, p2_balls,
                   winner, mom
               );
            summary.ShowDialog();
            DisableGame();
        }

        // Get PlayerId if exists, else insert and return new ID
        public int GetOrCreatePlayerId(string playerName, string teamName)
        {
            string constring = "Data Source=DESKTOP-KUM52JP\\SQLEXPRESS;Initial Catalog=HeadTail;Integrated Security=True;TrustServerCertificate=True";

            int id = -1;
            using (SqlConnection conn = new SqlConnection(constring))
            {
                conn.Open();
                // Check if player exists
                string query = "SELECT PlayerId FROM Player WHERE PlayerName = @PlayerName";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PlayerName", playerName);
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        id = Convert.ToInt32(result);
                    }
                    else
                    {
                        // Insert player
                        string insertQuery = "INSERT INTO Player (PlayerName, TeamName) VALUES (@PlayerName, @TeamName); SELECT SCOPE_IDENTITY();";
                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                        {
                            insertCmd.Parameters.AddWithValue("@PlayerName", playerName);
                            insertCmd.Parameters.AddWithValue("@TeamName", teamName);
                            id = Convert.ToInt32(insertCmd.ExecuteScalar());
                        }
                    }
                }
            }
            return id;
        }

        private void DisableGame()
        {
            button2.Enabled = false;
        }

      
        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        // -----------------------------
        // RESET BUTTON
        // -----------------------------

        private void button3_Click(object sender, EventArgs e)
        {
            // Reset everything
            p1_runs = 0; p1_wickets = 0; p1_balls = 0;
            p2_runs = 0; p2_wickets = 0; p2_balls = 0;
            target = 0;
            secondInnings = false;

            // UI reset
            label1.Text = team1;
            label2.Text = team2;
            label3.Text = " ";
            label4.Text = "0/";
            label6.Text = "0";
            label5.Text = "Batsman";
            label10.Text = "Bowler";
            label7.Text = "-";
            label8.Text = "Balls";

            textBox1.Clear();
            textBox2.Clear();
            Image temp = pBteam1.Image;
            pBteam1.Image = pBTeam2.Image;
            pBTeam2.Image = temp;

            button2.Enabled = true;

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void pBTeam2_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void pBteam1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click_1(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }
    }
    }

