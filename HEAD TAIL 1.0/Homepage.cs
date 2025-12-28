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
    public partial class Homepage : Form
    {
        public Homepage()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Toss form2 = new Toss(); //1 for multiplayer
            form2.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            TossSingleplayer form4 = new TossSingleplayer(); //2 for singleplayer
            form4.ShowDialog();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                this.Close(); 
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            GameRules gr=new GameRules();
            gr.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Records r=new Records();
            r.ShowDialog();
        }
    }
}
