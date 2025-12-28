using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HEAD_TAIL_1._0
{
    public partial class Records : Form
    {
        public Records()
        {
            InitializeComponent();
        }


        private void displayARecordToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void addPlayeToolStripMenuItem_Click(object sender, EventArgs e)
        {
     
        }

        private void viewPlayersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label1.Visible = false;
            label2.Visible = false;
            buttonDelete.Visible = buttonUpdate.Visible=false;
            textBox2.Visible=textBoxID.Visible=false;

            string constring = "Data Source=DESKTOP-KUM52JP\\SQLEXPRESS;Initial Catalog=HeadTail;Integrated Security=True;TrustServerCertificate=True";
        SqlConnection conn = new SqlConnection(constring);
        conn.Open();
        string query = "SELECT * FROM Player";
        SqlCommand cmd = new SqlCommand(query, conn);
        SqlDataReader reader = cmd.ExecuteReader();
            DataTable dataTable = new DataTable();
            dataTable.Load(reader);
            dataGridView.DataSource = dataTable;
            conn.Close();
             
        }

        private void deletePlayerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label1.Visible = true;
            label2.Visible = false;
            textBoxID.Visible = true;
            textBox2.Visible = false;
            buttonUpdate.Visible = false;
            buttonDelete.Visible = true;
            label1.Text = "Player ID:";
            string constring = "DESKTOP-KUM52JP\\SQLEXPRESS;Initial Catalog=HeadTail;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection conn = new SqlConnection(constring);
            conn.Open();
            string query = "SELECT * FROM Player";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            DataTable dataTable = new DataTable();
            dataTable.Load(reader);
            dataGridView.DataSource = dataTable;
            conn.Close();
        }

        private void updatePlayerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label1.Visible = true;
            label2.Visible = true;
            textBoxID.Visible = true;
            textBox2.Visible = true;
            buttonUpdate.Visible = true;
            buttonDelete.Visible = false;
            label1.Text = "Search Player ID:";
            label2.Text = "Set Player Name:";
            string constring = "Data Source=DESKTOP-KUM52JP\\SQLEXPRESS;Initial Catalog=HeadTail;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection conn = new SqlConnection(constring);
            conn.Open();
            string query = "SELECT * FROM Player";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            DataTable dataTable = new DataTable();
            dataTable.Load(reader);
            dataGridView.DataSource = dataTable;
            conn.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(textBoxID.Text);
            string pn = textBox2.Text;

            string constring = "Data Source=DESKTOP-KUM52JP\\SQLEXPRESS;Initial Catalog=HeadTail;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection conn = new SqlConnection(constring))
            {
                conn.Open();

                string query = "UPDATE Player SET PlayerName = @pn WHERE PlayerId = @id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@pn", pn);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Player Name Updated Successfully!");

                string query2 = "SELECT * FROM Player";
                using (SqlDataAdapter da = new SqlDataAdapter(query2, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView.DataSource = dt;
                }
            }

            label1.Visible = false;
            label2.Visible = false;
            textBoxID.Visible = false;
            textBox2.Visible = false;
            buttonUpdate.Visible = false;
            buttonDelete.Visible = false;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you wanna delete??", "Confirm Delete",
            MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            int id = Convert.ToInt32(textBoxID.Text);

            string constring = "Data Source=DESKTOP-KUM52JP\\SQLEXPRESS;Initial Catalog=HeadTail;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection conn = new SqlConnection(constring))
            {
                conn.Open();

                // 1. Delete SingleplayerScore
                string q1 = @"DELETE FROM SingleplayerScore 
                  WHERE MatchId IN 
                  (SELECT MatchId FROM SingleplayerMatch WHERE PlayerId = @id)";
                using (SqlCommand cmd = new SqlCommand(q1, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                // 2. Delete MOM
                string q2 = "DELETE FROM MOM WHERE PlayerId = @id";
                using (SqlCommand cmd = new SqlCommand(q2, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                // 3. Delete Batsman
                string q3 = "DELETE FROM Batsman WHERE PlayerId = @id";
                using (SqlCommand cmd = new SqlCommand(q3, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                // 4. Delete Bowler
                string q4 = "DELETE FROM Bowler WHERE PlayerId = @id";
                using (SqlCommand cmd = new SqlCommand(q4, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                // 5. Delete SingleplayerMatch
                string q5 = "DELETE FROM SingleplayerMatch WHERE PlayerId = @id";
                using (SqlCommand cmd = new SqlCommand(q5, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                // 6. Delete MultiplayerMatch
                string q6 = @"DELETE FROM MultiplayerMatch 
                  WHERE Player1Id = @id 
                     OR Player2Id = @id 
                     OR WinnerPlayerId = @id";
                using (SqlCommand cmd = new SqlCommand(q6, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                // 7. Finally delete Player
                string q7 = "DELETE FROM Player WHERE PlayerId = @id";
                using (SqlCommand cmd = new SqlCommand(q7, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Player and all related records deleted successfully!");
                string query = "SELECT * FROM Player";
                SqlCommand cmmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmmd.ExecuteReader();
                DataTable dataTable = new DataTable();
                dataTable.Load(reader);
                dataGridView.DataSource = dataTable;

                label1.Visible = label2.Visible= textBoxID.Visible= textBox2.Visible= buttonUpdate.Visible= buttonDelete.Visible = false;
            }

        }

        private void viewMatchesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label1.Visible = label2.Visible = textBoxID.Visible = textBox2.Visible = buttonUpdate.Visible = buttonDelete.Visible = false;

            string constring = "Data Source=DESKTOP-KUM52JP\\SQLEXPRESS;Initial Catalog=HeadTail;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection conn = new SqlConnection(constring);
            conn.Open();
            string query = "SELECT * FROM SingleplayerMatch";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            DataTable dataTable = new DataTable();
            dataTable.Load(reader);
            dataGridView.DataSource = dataTable;
            conn.Close();
        }

        private void updateMatchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label1.Visible = false;
            label2.Visible = false;
            buttonDelete.Visible = buttonUpdate.Visible = false;
            textBox2.Visible = textBoxID.Visible = false;

            string constring = "Data Source=DESKTOP-KUM52JP\\SQLEXPRESS;Initial Catalog=HeadTail;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection conn = new SqlConnection(constring);
            conn.Open();
            string query = @"SELECT 
                        sm.MatchId,
                        p.PlayerName AS Player,
                        sm.Target,
                        wp.PlayerName AS Winner,
                        sm.MatchDate
                     FROM SingleplayerMatch sm
                     JOIN Player p ON sm.PlayerId = p.PlayerId
                     LEFT JOIN Player wp ON sm.WinnerPlayerId = wp.PlayerId";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            DataTable dataTable = new DataTable();
            dataTable.Load(reader);
            dataGridView.DataSource = dataTable;
            conn.Close();
        }

        private void deleteMatchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label1.Visible = false;
            label2.Visible = false;
            buttonDelete.Visible = buttonUpdate.Visible = false;
            textBox2.Visible = textBoxID.Visible = false;

            string constring = "Data Source=DESKTOP-KUM52JP\\SQLEXPRESS;Initial Catalog=HeadTail;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection conn = new SqlConnection(constring);
            conn.Open();
            string query = @"SELECT 
                        sm.MatchId,
                        p.PlayerName AS Player,
                        ss.PlayerRuns,
                        ss.PlayerWickets,
                        ss.PlayerBalls,
                        ss.ComputerRuns,
                        ss.ComputerWickets,
                        ss.ComputerBalls
                     FROM SingleplayerMatch sm
                     JOIN SingleplayerScore ss ON sm.MatchId = ss.MatchId
                     JOIN Player p ON sm.PlayerId = p.PlayerId";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            DataTable dataTable = new DataTable();
            dataTable.Load(reader);
            dataGridView.DataSource = dataTable;
            conn.Close();
        }

        private void viewMatchesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            label1.Visible = label2.Visible = textBoxID.Visible = textBox2.Visible = buttonUpdate.Visible = buttonDelete.Visible = false;

            string constring = "Data Source=DESKTOP-KUM52JP\\SQLEXPRESS;Initial Catalog=HeadTail;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection conn = new SqlConnection(constring);
            conn.Open();
            string query = "SELECT * FROM MultiplayerMatch";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            DataTable dataTable = new DataTable();
            dataTable.Load(reader);
            dataGridView.DataSource = dataTable;
            conn.Close();
        }

        private void updateMatchToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            label1.Visible = false;
            label2.Visible = false;
            buttonDelete.Visible=buttonUpdate.Visible=false;
            textBox2.Visible=textBoxID.Visible=false;

            string constring = "Data Source=DESKTOP-KUM52JP\\SQLEXPRESS;Initial Catalog=HeadTail;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection conn = new SqlConnection(constring);
            conn.Open();
            string query = @"SELECT mm.MatchId,
                     p1.PlayerName AS Player1,
                     p2.PlayerName AS Player2,
                     pm.PlayerName AS ManOfMatch,
                     mm.MatchDate
                     FROM MultiplayerMatch mm
                     JOIN Player p1 ON mm.Player1Id = p1.PlayerId
                     JOIN Player p2 ON mm.Player2Id = p2.PlayerId
                     JOIN MOM m ON mm.MatchId = m.MatchId
                     JOIN Player pm ON m.PlayerId = pm.PlayerId";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            DataTable dataTable = new DataTable();
            dataTable.Load(reader);
            dataGridView.DataSource = dataTable;
            conn.Close();
        }

        private void deleteMatchToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            label1.Visible = false;
            label2.Visible = false;
            buttonDelete.Visible = buttonUpdate.Visible = false;
            textBox2.Visible = textBoxID.Visible = false;

            string constring = "Data Source=DESKTOP-KUM52JP\\SQLEXPRESS;Initial Catalog=HeadTail;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection conn = new SqlConnection(constring);
            conn.Open();
            string query = @"SELECT mm.MatchId,
                     p1.PlayerName AS Player1,
                     ms.Player1Runs,
                     p2.PlayerName AS Player2,
                     ms.Player2Runs,
                     pw.PlayerName AS Winner
                     FROM MultiplayerMatch mm
                     JOIN MultiplayerScore ms ON mm.MatchId = ms.MatchId
                     JOIN Player p1 ON mm.Player1Id = p1.PlayerId
                     JOIN Player p2 ON mm.Player2Id = p2.PlayerId
                     JOIN Player pw ON mm.WinnerPlayerId = pw.PlayerId";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            DataTable dataTable = new DataTable();
            dataTable.Load(reader);
            dataGridView.DataSource = dataTable;
            conn.Close();
        }

        private void batsmanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label1.Visible = false;
            label2.Visible = false;
            buttonDelete.Visible = buttonUpdate.Visible = false;
            textBox2.Visible = textBoxID.Visible = false;

            string constring = "Data Source=DESKTOP-KUM52JP\\SQLEXPRESS;Initial Catalog=HeadTail;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection conn = new SqlConnection(constring);
            conn.Open();
            string query = @"
                SELECT 
                    p.PlayerName,
                    ISNULL(SUM(b.Runs), 0) AS TotalRuns,
                    ISNULL(SUM(b.Balls), 0) AS TotalBallsFaced,
                    CASE 
                        WHEN SUM(b.Balls) = 0 THEN 0
                        ELSE CAST(SUM(b.Runs) * 100.0 / SUM(b.Balls) AS DECIMAL(5,2))
                    END AS StrikeRate
                FROM 
                    Player p
                LEFT JOIN 
                    Batsman b ON p.PlayerId = b.PlayerId
                LEFT JOIN 
                    SingleplayerMatch m ON b.MatchId = m.MatchId
                GROUP BY 
                    p.PlayerName
                ORDER BY 
                    TotalRuns DESC";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            DataTable dataTable = new DataTable();
            dataTable.Load(reader);
            dataGridView.DataSource = dataTable;
            conn.Close();
        }

        private void bowlerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label1.Visible = label2.Visible = textBoxID.Visible = textBox2.Visible = buttonUpdate.Visible = buttonDelete.Visible = false;

            string constring = "Data Source=DESKTOP-KUM52JP\\SQLEXPRESS;Initial Catalog=HeadTail;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection conn = new SqlConnection(constring);
            conn.Open();
            string query = @"
                    SELECT 
                p.PlayerName,
                ISNULL(SUM(bw.Wickets), 0) AS TotalWickets,
                ISNULL(SUM(bw.Balls), 0) AS TotalBallsBowled,
                COUNT(DISTINCT bw.MatchId) AS MatchesPlayed,
                CASE 
                    WHEN COUNT(DISTINCT bw.MatchId) = 0 THEN 0
                    ELSE CAST(SUM(bw.Wickets) * 1.0 / COUNT(DISTINCT bw.MatchId) AS DECIMAL(5,2))
                END AS Average
            FROM Player p
            LEFT JOIN Bowler bw ON p.PlayerId = bw.PlayerId
            LEFT JOIN MultiplayerMatch m ON bw.MatchId = m.MatchId
            GROUP BY p.PlayerName
            ORDER BY TotalWickets DESC";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            DataTable dataTable = new DataTable();
            dataTable.Load(reader);
            dataGridView.DataSource = dataTable;
            conn.Close();
        }

        private void singleplayerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label1.Visible = label2.Visible = textBoxID.Visible = textBox2.Visible = buttonUpdate.Visible = buttonDelete.Visible = false;

            string constring = "Data Source=DESKTOP-KUM52JP\\SQLEXPRESS;Initial Catalog=HeadTail;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection conn = new SqlConnection(constring);
            conn.Open();
            string query = @"SELECT 
                    m.MatchId,
                    m.MatchDate,
                    p.PlayerName AS Player,
                    s.PlayerRuns,
                    s.PlayerWickets,
                    s.PlayerBalls,
                    s.ComputerRuns,
                    s.ComputerWickets,
                    s.ComputerBalls
                FROM 
                    SingleplayerScore s
                INNER JOIN 
                    SingleplayerMatch m ON s.MatchId = m.MatchId
                INNER JOIN 
                    Player p ON m.PlayerId = p.PlayerId
                ORDER BY 
                    m.MatchDate DESC";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            DataTable dataTable = new DataTable();
            dataTable.Load(reader);
            dataGridView.DataSource = dataTable;
            conn.Close();
        }

        private void multiplayerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label1.Visible = label2.Visible = textBoxID.Visible = textBox2.Visible = buttonUpdate.Visible = buttonDelete.Visible = false;

            string constring = "Data Source=DESKTOP-KUM52JP\\SQLEXPRESS;Initial Catalog=HeadTail;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection conn = new SqlConnection(constring);
            conn.Open();
            string query = @"SELECT 
                    m.MatchId,
                    m.MatchDate,
                    p1.PlayerName AS Player1,
                    s.Player1Runs,
                    s.Player1Wickets,
                    s.Player1Balls,
                    p2.PlayerName AS Player2,
                    s.Player2Runs,
                    s.Player2Wickets,
                    s.Player2Balls
                FROM 
                    MultiplayerScore s
                INNER JOIN 
                    MultiplayerMatch m ON s.MatchId = m.MatchId
                INNER JOIN 
                    Player p1 ON m.Player1Id = p1.PlayerId
                INNER JOIN 
                    Player p2 ON m.Player2Id = p2.PlayerId
                ORDER BY 
                    m.MatchDate DESC;
                ";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            DataTable dataTable = new DataTable();
            dataTable.Load(reader);
            dataGridView.DataSource = dataTable;
            conn.Close();
        }

        private void viewMOMsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label1.Visible = label2.Visible = textBoxID.Visible = textBox2.Visible = buttonUpdate.Visible = buttonDelete.Visible = false;
            string constring = "Data Source=DESKTOP-KUM52JP\\SQLEXPRESS;Initial Catalog=HeadTail;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection conn = new SqlConnection(constring);
            conn.Open();
            string query = "SELECT * FROM MOM";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            DataTable dataTable = new DataTable();
            dataTable.Load(reader);
            dataGridView.DataSource = dataTable;
            conn.Close();
        }

        private void playerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label1.Visible = false;
            label2.Visible = false;
        }

        private void singleplayerMatchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label1.Visible = false;
            label2.Visible = false;
        }

        private void multiplayerMatchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label1.Visible = false;
            label2.Visible = false;
        }

        private void scoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label1.Visible = false;
            label2.Visible = false;
        }

        private void manOfMatchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label1.Visible = false;
            label2.Visible = false;
        }

        private void matchWithManOfMatchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label1.Visible = false;
            label2.Visible = false;
            buttonDelete.Visible = buttonUpdate.Visible = false;
            textBox2.Visible = textBoxID.Visible = false;

            string constring = "Data Source=DESKTOP-KUM52JP\\SQLEXPRESS;Initial Catalog=HeadTail;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection conn = new SqlConnection(constring);
            conn.Open();
            string query = @"SELECT mm.MatchId,
                     p1.PlayerName AS Player1,
                     p2.PlayerName AS Player2,
                     pm.PlayerName AS ManOfMatch,
                     mm.MatchDate
                     FROM MultiplayerMatch mm
                     JOIN Player p1 ON mm.Player1Id = p1.PlayerId
                     JOIN Player p2 ON mm.Player2Id = p2.PlayerId
                     JOIN MOM m ON mm.MatchId = m.MatchId
                     JOIN Player pm ON m.PlayerId = pm.PlayerId";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            DataTable dataTable = new DataTable();
            dataTable.Load(reader);
            dataGridView.DataSource = dataTable;
            conn.Close();
        }

        private void matchWithManOfMatchToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            label1.Visible = false;
            label2.Visible = false;
            buttonDelete.Visible = buttonUpdate.Visible = false;
            textBox2.Visible = textBoxID.Visible = false;

            string constring = "Data Source=DESKTOP-KUM52JP\\SQLEXPRESS;Initial Catalog=HeadTail;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection conn = new SqlConnection(constring);
            conn.Open();
            string query = @"SELECT 
                        sm.MatchId,
                        p.PlayerName AS Player,
                        pm.PlayerName AS ManOfMatch,
                        m.Reason,
                        sm.MatchDate
                     FROM SingleplayerMatch sm
                     JOIN Player p ON sm.PlayerId = p.PlayerId
                     JOIN MOM m ON sm.MatchId = m.MatchId
                     JOIN Player pm ON m.PlayerId = pm.PlayerId";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            DataTable dataTable = new DataTable();
            dataTable.Load(reader);
            dataGridView.DataSource = dataTable;
            conn.Close();
        }

        private void singleplayerToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            
        }

        private void multiplayerToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            
        }
    }
}
