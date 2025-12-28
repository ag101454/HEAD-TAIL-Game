using System;
using WMPLib;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;

namespace HEAD_TAIL_1._0
{
    public partial class Login : Form
    {
        WindowsMediaPlayer musicPlayer;

        private void PlayMusic()
        {
            musicPlayer = new WindowsMediaPlayer();
            musicPlayer.URL = "BgMusic.mp3";   // MP3 file name
            musicPlayer.settings.setMode("loop", true);
            musicPlayer.settings.volume = 50;      // 0–100
            musicPlayer.controls.play();
        }

        private void StopMusic()
        {
            if (musicPlayer != null)
                musicPlayer.controls.stop();
        }


        public Login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string user=textBoxusername.Text;
            string pass=textBoxpassword.Text;  

            if(user=="aaa" && pass == "111")
            {
                Homepage homepage = new Homepage();
                homepage.ShowDialog();
            }
            else
            {
                MessageBox.Show("Incorrect username or password. Try again!");
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {
            textBoxusername.Focus();
            PlayMusic();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBoxusername_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxusername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                textBoxpassword.Focus();   // Move to password
                e.SuppressKeyPress = true;
            }
        }

        private void textBoxpassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnlogin.PerformClick();
                e.SuppressKeyPress = true;
            }
        }
    }
}
