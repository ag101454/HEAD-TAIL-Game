using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace HEAD_TAIL_1._0
{
    public partial class Singleplayer : Form
    {
        // Match constants
        int wicketsLimit = 2;

        // First innings (Human)
        int p1_runs = 0;
        int p1_wickets = 0;
        int p1_balls = 0;

        // Second innings (Computer)
        int p2_runs = 0;
        int p2_wickets = 0;
        int p2_balls = 0;

        int target = 0;
        bool secondInnings = false; // false = first innings, true = second innings

        string batsman1;
        string bowler1;

        string batsman2;
        string bowler2;

        string team1;
        string team2;

        int player1Id;
        int player2Id;

        public bool playerBatsFirst = true; // default


        Random random = new Random(); // For computer's random number generation

        string constring = "Data Source=DESKTOP-KUM52JP\\SQLEXPRESS;Initial Catalog=HeadTail;Integrated Security=True;TrustServerCertificate=True";

        public Singleplayer()
        {
            InitializeComponent();
            team1 = "India";
            team2 = "Pakistan";
            label1.Text = team1;
            label2.Text = team2;
            InitializeTeams();
            InsertPlayersToDB();
        }

        public Singleplayer(string battingTeam, string bowlingTeam)
        {
            InitializeComponent();
            team1 = battingTeam;  // Team batting first
            team2 = bowlingTeam;  // Team bowling first
            playerBatsFirst = team1 == bowlingTeam || team1 == battingTeam; // Adjust based on your player team logic
            label1.Text = team1;
            label2.Text = team2;
            InitializeTeams();
            InsertPlayersToDB();
        }

        private void InitializeTeams()
        {
            // Human Team
            if (team1 == "Pakistan") { batsman1 = "Babar"; bowler2 = "Amir"; if (pBteam1 != null) pBteam1.Image = Properties.Resources.pak; }
            else if (team1 == "India") { batsman1 = "Virat"; bowler2 = "Bumrah"; if (pBteam1 != null) pBteam1.Image = Properties.Resources.ind; }
            else if (team1 == "Australia") { batsman1 = "Maxwell"; bowler2 = "Starc"; if (pBteam1 != null) pBteam1.Image = Properties.Resources.aus; }
            else if (team1 == "England") { batsman1 = "Stokes"; bowler2 = "Archer"; if (pBteam1 != null) pBteam1.Image = Properties.Resources.eng; }
            else if (team1 == "New Zealand") { batsman1 = "Guptill"; bowler2 = "Boult"; if (pBteam1 != null) pBteam1.Image = Properties.Resources.nz; }
            else if (team1 == "South Africa") { batsman1 = "Miller"; bowler2 = "Steyn"; if (pBteam1 != null) pBteam1.Image = Properties.Resources.sa; }

            // Computer Team
            if (team2 == "Pakistan") { batsman2 = "Babar"; bowler1 = "Amir"; if (picBox2 != null) picBox2.Image = Properties.Resources.pak; }
            else if (team2 == "India") { batsman2 = "Virat"; bowler1 = "Bumrah"; if (picBox2 != null) picBox2.Image = Properties.Resources.ind; }
            else if (team2 == "Australia") { batsman2 = "Maxwell"; bowler1 = "Starc"; if (picBox2 != null) picBox2.Image = Properties.Resources.aus; }
            else if (team2 == "England") { batsman2 = "Stokes"; bowler1 = "Archer"; if (picBox2 != null) picBox2.Image = Properties.Resources.eng; }
            else if (team2 == "New Zealand") { batsman2 = "Guptill"; bowler1 = "Boult"; if (picBox2 != null) picBox2.Image = Properties.Resources.nz; }
            else if (team2 == "South Africa") { batsman2 = "Miller"; bowler1 = "Steyn"; if (picBox2 != null) picBox2.Image = Properties.Resources.sa; }
        }

        private void InsertPlayersToDB()
        {
            player1Id = GetOrCreatePlayerId(batsman1, team1);
            player2Id = GetOrCreatePlayerId(batsman2, team2);
        }

        public int GetOrCreatePlayerId(string playerName, string teamName)
        {
            int id = -1;
            using (SqlConnection conn = new SqlConnection(constring))
            {
                conn.Open();
                string query = "SELECT PlayerId FROM Player WHERE PlayerName = @PlayerName";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PlayerName", playerName);
                    object result = cmd.ExecuteScalar();
                    if (result != null && int.TryParse(result.ToString(), out id))
                    {
                        return id;
                    }
                    else
                    {
                        string insertQuery = "INSERT INTO Player (PlayerName, TeamName) VALUES (@PlayerName, @TeamName); SELECT SCOPE_IDENTITY();";
                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                        {
                            insertCmd.Parameters.AddWithValue("@PlayerName", playerName);
                            insertCmd.Parameters.AddWithValue("@TeamName", teamName);
                            object newId = insertCmd.ExecuteScalar();
                            if (newId != null && int.TryParse(newId.ToString(), out id))
                                return id;
                            else
                                throw new Exception("Failed to insert player " + playerName);
                        }
                    }
                }
            }
        }

        private void HandleFirstInnings(ref int runs, ref int wickets, ref int balls, string batsman, string bowler, int batNum, int bowlNum)
        {
            balls++;
            if (batNum == bowlNum)
            {
                wickets++;
                label3.Text = batsman + " OUT!";
                label10.Text = $"{wickets}";
                if (wickets == wicketsLimit) { EndFirstInnings(); return; }
            }
            else
            {
                runs += batNum;
                label3.Text = batNum + " Runs!";
            }

            label5.Text = $"{runs}";
            label7.Text = $"{batsman} {runs}({balls})*";
            label8.Text = $"{bowler} {wickets} ({balls})";
            label6.Text = $"{balls}";
        }

        private void HandleSecondInnings(ref int runs, ref int wickets, ref int balls, string batsman, string bowler, int batNum, int bowlNum)
        {
            balls++;
            if (batNum == bowlNum)
            {
                wickets++;
                label3.Text = batsman + " OUT!";
                label10.Text = $"{wickets}";
                if (wickets == wicketsLimit) { FinishMatch(); return; }
            }
            else
            {
                runs += batNum;
                label3.Text = batNum + " Runs!";
            }

            label5.Text = $"{runs}";
            label7.Text = $"{batsman} {runs}({balls})*";
            label8.Text = $"{bowler} {wickets} ({balls})";
            label6.Text = $"{balls}";
            label4.Text = $"Balls:";

            if (runs >= target) FinishMatch();
        }

        private int GetHumanInput()
        {
            try
            {
                int num = int.Parse(textBox1.Text);
                if (num < 1 || num > 6) throw new Exception();
                return num;
            }
            catch
            {
                MessageBox.Show("Enter valid numbers 1–6!");
                return -1;
            }
        }

        private int GetComputerInput()
        {
            return random.Next(1, 7);
        }

        private TextBox HumanInputBox =>
        (!secondInnings && playerBatsFirst) || (secondInnings && !playerBatsFirst)
        ? textBox1
        : textBox2;

        private TextBox ComputerInputBox =>
        HumanInputBox == textBox1 ? textBox2 : textBox1;

        private void button3_Click(object sender, EventArgs e) // Play/Shoot button
        {
            int humanNum, computerNum;

            // Get human input
            try
            {
                humanNum = int.Parse(HumanInputBox.Text);
                if (humanNum < 1 || humanNum > 6) { MessageBox.Show("Only numbers 1–6 allowed!"); return; }
            }
            catch { MessageBox.Show("Enter valid numbers!"); return; }

            // Generate computer number
            computerNum = random.Next(1, 7);
            ComputerInputBox.Text = computerNum.ToString();

            // Update runs/wickets depending on who bats
            if (!secondInnings) // First innings
            {
                if (playerBatsFirst)
                    HandleFirstInnings(ref p1_runs, ref p1_wickets, ref p1_balls, batsman1, bowler1, humanNum, computerNum);
                else
                    HandleFirstInnings(ref p1_runs, ref p1_wickets, ref p1_balls, batsman2, bowler2, computerNum, humanNum);
            }
            else // Second innings
            {
                if (playerBatsFirst)
                    HandleSecondInnings(ref p2_runs, ref p2_wickets, ref p2_balls, batsman2, bowler2, computerNum, humanNum);
                else
                    HandleSecondInnings(ref p2_runs, ref p2_wickets, ref p2_balls, batsman1, bowler1, humanNum, computerNum);
            }

            HumanInputBox.Clear();
            HumanInputBox.Focus();
        }


        private void EndFirstInnings()
        {
            target = p1_runs + 1;
            secondInnings = true;
            MessageBox.Show($"🕢 Innings Over!\nTarget = {target}");

            textBox1.Clear();
            textBox2.Clear();
            label3.Text = $"Target: {target}";
            label5.Text = "0/";
            label10.Text = "0";

            // Swap labels for teams and players
            if (playerBatsFirst)
            {
                label7.Text = $"{batsman2} 0(0)*";
                label8.Text = $"{bowler2} 0 (0)";
                label1.Text = team2;
                label2.Text = team1;
            }
            else
            {
                label7.Text = $"{batsman1} 0(0)*";
                label8.Text = $"{bowler1} 0 (0)";
                label1.Text = team1;
                label2.Text = team2;
            }

            // Swap images
            if (pBteam1 != null && picBox2 != null)
            {
                Image temp = pBteam1.Image;
                pBteam1.Image = picBox2.Image;
                picBox2.Image = temp;
            }

            HumanInputBox.Focus(); // always focus on human input box
        }


        private void FinishMatch()
        {
            string winner = p2_runs >= target ? team2 : team1;
            string mom = winner == team2 ? batsman2 : batsman1;

            MessageBox.Show($"🏆 {winner} WON!");

            if (player1Id <= 0 || player2Id <= 0)
            {
                MessageBox.Show("Player IDs not valid. Cannot save match!");
                return;
            }
            int matchId;
            using (SqlConnection conn = new SqlConnection(constring))
            {
                conn.Open();

                // Insert SingleplayerMatch
                string queryMatch = @"INSERT INTO SingleplayerMatch
(MatchDate, Target, PlayerId, WinnerPlayerId)
VALUES
(@MatchDate, @Target, @PlayerId, @WinnerPlayerId);
SELECT SCOPE_IDENTITY();";
                using (SqlCommand cmd = new SqlCommand(queryMatch, conn))
                {
                    cmd.Parameters.AddWithValue("@MatchDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@Target", target);
                    cmd.Parameters.AddWithValue("@PlayerId", player1Id);
                    cmd.Parameters.AddWithValue("@WinnerPlayerId", winner == team1 ? player1Id : player2Id);
                    matchId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // Insert Batsman
                string queryBatsman = @"INSERT INTO Batsman (PlayerId, MatchId, Runs, Balls)
VALUES (@PlayerId, @MatchId, @Runs, @Balls)";
                using (SqlCommand cmd = new SqlCommand(queryBatsman, conn))
                {
                    cmd.Parameters.AddWithValue("@PlayerId", player1Id);
                    cmd.Parameters.AddWithValue("@MatchId", matchId);
                    cmd.Parameters.AddWithValue("@Runs", p1_runs);
                    cmd.Parameters.AddWithValue("@Balls", p1_balls);
                    cmd.ExecuteNonQuery();

                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@PlayerId", player2Id);
                    cmd.Parameters.AddWithValue("@MatchId", matchId);
                    cmd.Parameters.AddWithValue("@Runs", p2_runs);
                    cmd.Parameters.AddWithValue("@Balls", p2_balls);
                    cmd.ExecuteNonQuery();
                }

                // Insert Bowler
                string queryBowler = @"INSERT INTO Bowler (PlayerId, MatchId, Balls, Wickets)
VALUES (@PlayerId, @MatchId, @Balls, @Wickets)";
                using (SqlCommand cmd = new SqlCommand(queryBowler, conn))
                {
                    cmd.Parameters.AddWithValue("@PlayerId", player1Id);
                    cmd.Parameters.AddWithValue("@MatchId", matchId);
                    cmd.Parameters.AddWithValue("@Balls", p1_balls);
                    cmd.Parameters.AddWithValue("@Wickets", p1_wickets);
                    cmd.ExecuteNonQuery();

                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@PlayerId", player2Id);
                    cmd.Parameters.AddWithValue("@MatchId", matchId);
                    cmd.Parameters.AddWithValue("@Balls", p2_balls);
                    cmd.Parameters.AddWithValue("@Wickets", p2_wickets);
                    cmd.ExecuteNonQuery();
                }

                // Insert MOM
                string queryMOM = @"INSERT INTO MOM (MatchId, PlayerId, Reason)
VALUES (@MatchId, @PlayerId, @Reason)";
                using (SqlCommand cmd = new SqlCommand(queryMOM, conn))
                {
                    cmd.Parameters.AddWithValue("@MatchId", matchId);
                    cmd.Parameters.AddWithValue("@PlayerId", winner == team1 ? player1Id : player2Id);
                    cmd.Parameters.AddWithValue("@Reason", mom);
                    cmd.ExecuteNonQuery();
                }

                // Insert SingleplayerScore
                string queryScore = @"INSERT INTO SingleplayerScore
(MatchId, PlayerRuns, PlayerWickets, PlayerBalls,
ComputerRuns, ComputerWickets, ComputerBalls)
VALUES
(@MatchId, @PRuns, @PWickets, @PBalls, @CRuns, @CWickets, @CBalls)";
                using (SqlCommand cmd = new SqlCommand(queryScore, conn))
                {
                    cmd.Parameters.AddWithValue("@MatchId", matchId);
                    cmd.Parameters.AddWithValue("@PRuns", p1_runs);
                    cmd.Parameters.AddWithValue("@PWickets", p1_wickets);
                    cmd.Parameters.AddWithValue("@PBalls", p1_balls);
                    cmd.Parameters.AddWithValue("@CRuns", p2_runs);
                    cmd.Parameters.AddWithValue("@CWickets", p2_wickets);
                    cmd.Parameters.AddWithValue("@CBalls", p2_balls);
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

        private void DisableGame() { button3.Enabled = false; }

        private void button2_Click(object sender, EventArgs e) // Reset
        {
            p1_runs = p1_wickets = p1_balls = 0;
            p2_runs = p2_wickets = p2_balls = 0;
            target = 0;
            secondInnings = false;

            label3.Text = " "; label5.Text = "0/"; label10.Text = "0";
            label8.Text = $"Bowler"; label7.Text = $"Batsman";
            label1.Text = team1; label2.Text = team2;
            label6.Text = $"Balls";

            textBox1.Clear(); textBox2.Clear();
            button3.Enabled = true;
            textBox1.Focus();

            InitializeTeams();
        }

        private void Form4_Load(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { Toss fr3 = new Toss(); fr3.ShowDialog(); }
        private void label3_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void pictureBox2_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void pBteam1_Click(object sender, EventArgs e) { }
        private void pictureBox3_Click(object sender, EventArgs e) { }
    }
}