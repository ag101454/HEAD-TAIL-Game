namespace HEAD_TAIL_1._0
{
    partial class Toss
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Toss));
            this.labeltosswinner = new System.Windows.Forms.Label();
            this.comboteam1 = new System.Windows.Forms.ComboBox();
            this.comboteam2 = new System.Windows.Forms.ComboBox();
            this.labelteam2 = new System.Windows.Forms.Label();
            this.btntoss = new System.Windows.Forms.Button();
            this.gbheadtail = new System.Windows.Forms.GroupBox();
            this.radioTail = new System.Windows.Forms.RadioButton();
            this.radioHead = new System.Windows.Forms.RadioButton();
            this.gbBatBowl = new System.Windows.Forms.GroupBox();
            this.radioBowl = new System.Windows.Forms.RadioButton();
            this.radioBat = new System.Windows.Forms.RadioButton();
            this.btnteams = new System.Windows.Forms.Button();
            this.btnbatbowl = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.labelteam1 = new System.Windows.Forms.Label();
            this.gbheadtail.SuspendLayout();
            this.gbBatBowl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // labeltosswinner
            // 
            this.labeltosswinner.AutoSize = true;
            this.labeltosswinner.BackColor = System.Drawing.Color.Black;
            this.labeltosswinner.Enabled = false;
            this.labeltosswinner.Font = new System.Drawing.Font("Arial Narrow", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labeltosswinner.ForeColor = System.Drawing.Color.White;
            this.labeltosswinner.Location = new System.Drawing.Point(6, 0);
            this.labeltosswinner.Name = "labeltosswinner";
            this.labeltosswinner.Size = new System.Drawing.Size(97, 30);
            this.labeltosswinner.TabIndex = 0;
            this.labeltosswinner.Text = "RESULT";
            this.labeltosswinner.Click += new System.EventHandler(this.labeltosswinner_Click);
            // 
            // comboteam1
            // 
            this.comboteam1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboteam1.FormattingEnabled = true;
            this.comboteam1.Items.AddRange(new object[] {
            "Pakistan",
            "India",
            "South Africa",
            "England",
            "Australia",
            "New Zealand"});
            this.comboteam1.Location = new System.Drawing.Point(286, 157);
            this.comboteam1.Name = "comboteam1";
            this.comboteam1.Size = new System.Drawing.Size(149, 37);
            this.comboteam1.TabIndex = 1;
            this.comboteam1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // comboteam2
            // 
            this.comboteam2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboteam2.FormattingEnabled = true;
            this.comboteam2.Items.AddRange(new object[] {
            "Pakistan",
            "India",
            "South Africa",
            "England",
            "Australia",
            "New Zealand"});
            this.comboteam2.Location = new System.Drawing.Point(495, 157);
            this.comboteam2.Name = "comboteam2";
            this.comboteam2.Size = new System.Drawing.Size(138, 37);
            this.comboteam2.TabIndex = 2;
            this.comboteam2.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
            // 
            // labelteam2
            // 
            this.labelteam2.AutoSize = true;
            this.labelteam2.BackColor = System.Drawing.Color.Red;
            this.labelteam2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelteam2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.labelteam2.Location = new System.Drawing.Point(519, 129);
            this.labelteam2.Name = "labelteam2";
            this.labelteam2.Size = new System.Drawing.Size(91, 25);
            this.labelteam2.TabIndex = 3;
            this.labelteam2.Text = "Player 2";
            // 
            // btntoss
            // 
            this.btntoss.BackColor = System.Drawing.Color.Yellow;
            this.btntoss.Enabled = false;
            this.btntoss.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btntoss.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btntoss.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btntoss.Location = new System.Drawing.Point(323, 312);
            this.btntoss.Name = "btntoss";
            this.btntoss.Size = new System.Drawing.Size(76, 31);
            this.btntoss.TabIndex = 5;
            this.btntoss.Text = "TOSS";
            this.btntoss.UseVisualStyleBackColor = false;
            this.btntoss.Click += new System.EventHandler(this.button1_Click);
            // 
            // gbheadtail
            // 
            this.gbheadtail.BackColor = System.Drawing.Color.Transparent;
            this.gbheadtail.Controls.Add(this.radioTail);
            this.gbheadtail.Controls.Add(this.radioHead);
            this.gbheadtail.Controls.Add(this.labeltosswinner);
            this.gbheadtail.Enabled = false;
            this.gbheadtail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.gbheadtail.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbheadtail.ForeColor = System.Drawing.SystemColors.ControlText;
            this.gbheadtail.Location = new System.Drawing.Point(340, 1);
            this.gbheadtail.Name = "gbheadtail";
            this.gbheadtail.Size = new System.Drawing.Size(259, 125);
            this.gbheadtail.TabIndex = 10;
            this.gbheadtail.TabStop = false;
            this.gbheadtail.Text = "Team";
            this.gbheadtail.Paint += new System.Windows.Forms.PaintEventHandler(this.gbheadtail_Paint);
            this.gbheadtail.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // radioTail
            // 
            this.radioTail.AutoSize = true;
            this.radioTail.BackColor = System.Drawing.Color.Black;
            this.radioTail.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioTail.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.radioTail.Location = new System.Drawing.Point(117, 75);
            this.radioTail.Name = "radioTail";
            this.radioTail.Size = new System.Drawing.Size(69, 29);
            this.radioTail.TabIndex = 1;
            this.radioTail.Text = "Tail";
            this.radioTail.UseVisualStyleBackColor = false;
            this.radioTail.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // radioHead
            // 
            this.radioHead.AutoSize = true;
            this.radioHead.BackColor = System.Drawing.Color.Black;
            this.radioHead.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioHead.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.radioHead.Location = new System.Drawing.Point(18, 75);
            this.radioHead.Name = "radioHead";
            this.radioHead.Size = new System.Drawing.Size(84, 29);
            this.radioHead.TabIndex = 0;
            this.radioHead.Text = "Head";
            this.radioHead.UseVisualStyleBackColor = false;
            // 
            // gbBatBowl
            // 
            this.gbBatBowl.BackColor = System.Drawing.Color.Transparent;
            this.gbBatBowl.Controls.Add(this.radioBowl);
            this.gbBatBowl.Controls.Add(this.radioBat);
            this.gbBatBowl.Enabled = false;
            this.gbBatBowl.Font = new System.Drawing.Font("Arial Narrow", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbBatBowl.ForeColor = System.Drawing.Color.Black;
            this.gbBatBowl.Location = new System.Drawing.Point(340, 1);
            this.gbBatBowl.Name = "gbBatBowl";
            this.gbBatBowl.Size = new System.Drawing.Size(259, 119);
            this.gbBatBowl.TabIndex = 13;
            this.gbBatBowl.TabStop = false;
            this.gbBatBowl.Text = "Choose";
            // 
            // radioBowl
            // 
            this.radioBowl.AutoSize = true;
            this.radioBowl.BackColor = System.Drawing.Color.Black;
            this.radioBowl.Font = new System.Drawing.Font("Arial Narrow", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioBowl.ForeColor = System.Drawing.Color.White;
            this.radioBowl.Location = new System.Drawing.Point(124, 82);
            this.radioBowl.Name = "radioBowl";
            this.radioBowl.Size = new System.Drawing.Size(105, 34);
            this.radioBowl.TabIndex = 1;
            this.radioBowl.Text = "Ball ⚾";
            this.radioBowl.UseVisualStyleBackColor = false;
            // 
            // radioBat
            // 
            this.radioBat.AutoSize = true;
            this.radioBat.BackColor = System.Drawing.Color.Black;
            this.radioBat.Font = new System.Drawing.Font("Arial Narrow", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioBat.ForeColor = System.Drawing.Color.Transparent;
            this.radioBat.Location = new System.Drawing.Point(7, 82);
            this.radioBat.Name = "radioBat";
            this.radioBat.Size = new System.Drawing.Size(102, 34);
            this.radioBat.TabIndex = 0;
            this.radioBat.Text = "Bat 🏏";
            this.radioBat.UseVisualStyleBackColor = false;
            // 
            // btnteams
            // 
            this.btnteams.BackColor = System.Drawing.Color.Yellow;
            this.btnteams.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnteams.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnteams.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnteams.Location = new System.Drawing.Point(427, 200);
            this.btnteams.Name = "btnteams";
            this.btnteams.Size = new System.Drawing.Size(76, 28);
            this.btnteams.TabIndex = 11;
            this.btnteams.Text = "START";
            this.btnteams.UseVisualStyleBackColor = false;
            this.btnteams.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnbatbowl
            // 
            this.btnbatbowl.BackColor = System.Drawing.Color.Yellow;
            this.btnbatbowl.Enabled = false;
            this.btnbatbowl.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnbatbowl.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnbatbowl.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnbatbowl.Location = new System.Drawing.Point(524, 312);
            this.btnbatbowl.Name = "btnbatbowl";
            this.btnbatbowl.Size = new System.Drawing.Size(76, 31);
            this.btnbatbowl.TabIndex = 12;
            this.btnbatbowl.Text = "FINISH";
            this.btnbatbowl.UseVisualStyleBackColor = false;
            this.btnbatbowl.Click += new System.EventHandler(this.button3_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Location = new System.Drawing.Point(509, 218);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(111, 83);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 15;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Location = new System.Drawing.Point(310, 218);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(111, 83);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 14;
            this.pictureBox1.TabStop = false;
            // 
            // labelteam1
            // 
            this.labelteam1.AutoSize = true;
            this.labelteam1.BackColor = System.Drawing.Color.Blue;
            this.labelteam1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelteam1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.labelteam1.Location = new System.Drawing.Point(318, 129);
            this.labelteam1.Name = "labelteam1";
            this.labelteam1.Size = new System.Drawing.Size(91, 25);
            this.labelteam1.TabIndex = 4;
            this.labelteam1.Text = "Player 1";
            // 
            // Toss
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(655, 355);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.comboteam1);
            this.Controls.Add(this.gbheadtail);
            this.Controls.Add(this.gbBatBowl);
            this.Controls.Add(this.btnbatbowl);
            this.Controls.Add(this.btnteams);
            this.Controls.Add(this.btntoss);
            this.Controls.Add(this.labelteam1);
            this.Controls.Add(this.labelteam2);
            this.Controls.Add(this.comboteam2);
            this.Name = "Toss";
            this.Text = "TOSS";
            this.Load += new System.EventHandler(this.Form3_Load);
            this.gbheadtail.ResumeLayout(false);
            this.gbheadtail.PerformLayout();
            this.gbBatBowl.ResumeLayout(false);
            this.gbBatBowl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labeltosswinner;
        private System.Windows.Forms.ComboBox comboteam1;
        private System.Windows.Forms.ComboBox comboteam2;
        private System.Windows.Forms.Label labelteam2;
        private System.Windows.Forms.Button btntoss;
        private System.Windows.Forms.GroupBox gbheadtail;
        private System.Windows.Forms.RadioButton radioTail;
        private System.Windows.Forms.RadioButton radioHead;
        private System.Windows.Forms.Button btnteams;
        private System.Windows.Forms.Button btnbatbowl;
        private System.Windows.Forms.GroupBox gbBatBowl;
        private System.Windows.Forms.RadioButton radioBowl;
        private System.Windows.Forms.RadioButton radioBat;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label labelteam1;
    }
}