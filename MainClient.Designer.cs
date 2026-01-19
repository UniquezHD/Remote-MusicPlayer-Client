namespace MusicPlayerRemoteClient
{
    partial class MainClient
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainClient));
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.label6 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.roundedToggleButton3 = new MusicPlayer.RoundedToggleButton();
            this.roundedButton8 = new MusicPlayer.RoundedButton();
            this.roundedButton7 = new MusicPlayer.RoundedButton();
            this.roundedButton6 = new MusicPlayer.RoundedButton();
            this.roundedButton5 = new MusicPlayer.RoundedButton();
            this.roundedButton4 = new MusicPlayer.RoundedButton();
            this.customTextBox1 = new MusicPlayer.CustomTextBox();
            this.roundedToggleButton2 = new MusicPlayer.RoundedToggleButton();
            this.roundedToggleButton1 = new MusicPlayer.RoundedToggleButton();
            this.roundedButton3 = new MusicPlayer.RoundedButton();
            this.trackBarCustom1 = new MusicPlayer.TrackBarCustom();
            this.roundedButton2 = new MusicPlayer.RoundedButton();
            this.roundedButton1 = new MusicPlayer.RoundedButton();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarCustom1)).BeginInit();
            this.SuspendLayout();
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label5.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(318, 5);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(26, 26);
            this.label5.TabIndex = 34;
            this.label5.Text = "X";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label1.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(288, 2);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(24, 26);
            this.label1.TabIndex = 35;
            this.label1.Text = "_";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label2.Font = new System.Drawing.Font("Comic Sans MS", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(13, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(153, 20);
            this.label2.TabIndex = 37;
            this.label2.Text = "Music Client Version:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(14, 224);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(33, 13);
            this.label7.TabIndex = 44;
            this.label7.Text = "Binds";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(258, 224);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(26, 13);
            this.label3.TabIndex = 46;
            this.label3.Text = "Top";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(134, 224);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(34, 13);
            this.label4.TabIndex = 75;
            this.label4.Text = "Mood";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // label6
            // 
            this.label6.Location = new System.Drawing.Point(14, 47);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(321, 13);
            this.label6.TabIndex = 76;
            this.label6.Text = "Now Playing: Nothing";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            this.label8.Location = new System.Drawing.Point(144, 69);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(77, 13);
            this.label8.TabIndex = 77;
            this.label8.Text = "00:00/00:00";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // roundedToggleButton3
            // 
            this.roundedToggleButton3.AutoSize = false;
            this.roundedToggleButton3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.roundedToggleButton3.Fill = true;
            this.roundedToggleButton3.Location = new System.Drawing.Point(171, 221);
            this.roundedToggleButton3.MinimumSize = new System.Drawing.Size(10, 5);
            this.roundedToggleButton3.Name = "roundedToggleButton3";
            this.roundedToggleButton3.OffBackColor = System.Drawing.Color.Gray;
            this.roundedToggleButton3.OffToggleColor = System.Drawing.Color.Gainsboro;
            this.roundedToggleButton3.OnBackColor = System.Drawing.Color.MediumSlateBlue;
            this.roundedToggleButton3.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.roundedToggleButton3.Size = new System.Drawing.Size(41, 21);
            this.roundedToggleButton3.TabIndex = 74;
            this.roundedToggleButton3.Text = "roundedToggleButton3";
            this.roundedToggleButton3.UseVisualStyleBackColor = true;
            this.roundedToggleButton3.CheckedChanged += new System.EventHandler(this.roundedToggleButton3_CheckedChanged);
            // 
            // roundedButton8
            // 
            this.roundedButton8.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.roundedButton8.BorderColor = System.Drawing.Color.Black;
            this.roundedButton8.BorderRadius = 5;
            this.roundedButton8.BorderSize = 0;
            this.roundedButton8.FlatAppearance.BorderSize = 0;
            this.roundedButton8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.roundedButton8.ForeColor = System.Drawing.Color.White;
            this.roundedButton8.Location = new System.Drawing.Point(179, 86);
            this.roundedButton8.Name = "roundedButton8";
            this.roundedButton8.Size = new System.Drawing.Size(75, 23);
            this.roundedButton8.TabIndex = 73;
            this.roundedButton8.Text = "Loop";
            this.roundedButton8.UseVisualStyleBackColor = false;
            this.roundedButton8.Click += new System.EventHandler(this.roundedButton8_Click);
            // 
            // roundedButton7
            // 
            this.roundedButton7.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.roundedButton7.BorderColor = System.Drawing.Color.Black;
            this.roundedButton7.BorderRadius = 5;
            this.roundedButton7.BorderSize = 0;
            this.roundedButton7.FlatAppearance.BorderSize = 0;
            this.roundedButton7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.roundedButton7.ForeColor = System.Drawing.Color.White;
            this.roundedButton7.Location = new System.Drawing.Point(98, 115);
            this.roundedButton7.Name = "roundedButton7";
            this.roundedButton7.Size = new System.Drawing.Size(75, 23);
            this.roundedButton7.TabIndex = 72;
            this.roundedButton7.Text = "+ 10 Sec";
            this.roundedButton7.UseVisualStyleBackColor = false;
            this.roundedButton7.Click += new System.EventHandler(this.roundedButton7_Click);
            // 
            // roundedButton6
            // 
            this.roundedButton6.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.roundedButton6.BorderColor = System.Drawing.Color.Black;
            this.roundedButton6.BorderRadius = 5;
            this.roundedButton6.BorderSize = 0;
            this.roundedButton6.FlatAppearance.BorderSize = 0;
            this.roundedButton6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.roundedButton6.ForeColor = System.Drawing.Color.White;
            this.roundedButton6.Location = new System.Drawing.Point(17, 115);
            this.roundedButton6.Name = "roundedButton6";
            this.roundedButton6.Size = new System.Drawing.Size(75, 23);
            this.roundedButton6.TabIndex = 71;
            this.roundedButton6.Text = "- 10 Sec";
            this.roundedButton6.UseVisualStyleBackColor = false;
            this.roundedButton6.Click += new System.EventHandler(this.roundedButton6_Click);
            // 
            // roundedButton5
            // 
            this.roundedButton5.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.roundedButton5.BorderColor = System.Drawing.Color.Black;
            this.roundedButton5.BorderRadius = 5;
            this.roundedButton5.BorderSize = 0;
            this.roundedButton5.FlatAppearance.BorderSize = 0;
            this.roundedButton5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.roundedButton5.ForeColor = System.Drawing.Color.White;
            this.roundedButton5.Location = new System.Drawing.Point(260, 86);
            this.roundedButton5.Name = "roundedButton5";
            this.roundedButton5.Size = new System.Drawing.Size(75, 23);
            this.roundedButton5.TabIndex = 70;
            this.roundedButton5.Text = "Show";
            this.roundedButton5.UseVisualStyleBackColor = false;
            this.roundedButton5.Click += new System.EventHandler(this.roundedButton5_Click);
            // 
            // roundedButton4
            // 
            this.roundedButton4.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.roundedButton4.BorderColor = System.Drawing.Color.Black;
            this.roundedButton4.BorderRadius = 5;
            this.roundedButton4.BorderSize = 0;
            this.roundedButton4.FlatAppearance.BorderSize = 0;
            this.roundedButton4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.roundedButton4.ForeColor = System.Drawing.Color.White;
            this.roundedButton4.Location = new System.Drawing.Point(260, 115);
            this.roundedButton4.Name = "roundedButton4";
            this.roundedButton4.Size = new System.Drawing.Size(75, 23);
            this.roundedButton4.TabIndex = 69;
            this.roundedButton4.Text = "Play";
            this.roundedButton4.UseVisualStyleBackColor = false;
            this.roundedButton4.Click += new System.EventHandler(this.roundedButton4_Click);
            // 
            // customTextBox1
            // 
            this.customTextBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(43)))), ((int)(((byte)(60)))));
            this.customTextBox1.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.customTextBox1.BorderFocusColor = System.Drawing.Color.MediumSlateBlue;
            this.customTextBox1.BorderRadius = 5;
            this.customTextBox1.BorderSize = 2;
            this.customTextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customTextBox1.ForeColor = System.Drawing.Color.White;
            this.customTextBox1.Location = new System.Drawing.Point(17, 176);
            this.customTextBox1.Margin = new System.Windows.Forms.Padding(4);
            this.customTextBox1.Multiline = false;
            this.customTextBox1.Name = "customTextBox1";
            this.customTextBox1.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.customTextBox1.PasswordChar = false;
            this.customTextBox1.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.customTextBox1.PlaceholderText = "Search";
            this.customTextBox1.Size = new System.Drawing.Size(318, 28);
            this.customTextBox1.TabIndex = 68;
            this.customTextBox1.Texts = "";
            this.customTextBox1.UnderlinedStyle = false;
            // 
            // roundedToggleButton2
            // 
            this.roundedToggleButton2.AutoSize = false;
            this.roundedToggleButton2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.roundedToggleButton2.Fill = true;
            this.roundedToggleButton2.Location = new System.Drawing.Point(294, 221);
            this.roundedToggleButton2.MinimumSize = new System.Drawing.Size(10, 5);
            this.roundedToggleButton2.Name = "roundedToggleButton2";
            this.roundedToggleButton2.OffBackColor = System.Drawing.Color.Gray;
            this.roundedToggleButton2.OffToggleColor = System.Drawing.Color.Gainsboro;
            this.roundedToggleButton2.OnBackColor = System.Drawing.Color.MediumSlateBlue;
            this.roundedToggleButton2.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.roundedToggleButton2.Size = new System.Drawing.Size(41, 21);
            this.roundedToggleButton2.TabIndex = 45;
            this.roundedToggleButton2.Text = "roundedToggleButton2";
            this.roundedToggleButton2.UseVisualStyleBackColor = true;
            this.roundedToggleButton2.CheckedChanged += new System.EventHandler(this.roundedToggleButton2_CheckedChanged);
            // 
            // roundedToggleButton1
            // 
            this.roundedToggleButton1.AutoSize = false;
            this.roundedToggleButton1.Checked = true;
            this.roundedToggleButton1.CheckState = System.Windows.Forms.CheckState.Checked;
            this.roundedToggleButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.roundedToggleButton1.Fill = true;
            this.roundedToggleButton1.Location = new System.Drawing.Point(51, 221);
            this.roundedToggleButton1.MinimumSize = new System.Drawing.Size(10, 5);
            this.roundedToggleButton1.Name = "roundedToggleButton1";
            this.roundedToggleButton1.OffBackColor = System.Drawing.Color.Gray;
            this.roundedToggleButton1.OffToggleColor = System.Drawing.Color.Gainsboro;
            this.roundedToggleButton1.OnBackColor = System.Drawing.Color.MediumSlateBlue;
            this.roundedToggleButton1.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.roundedToggleButton1.Size = new System.Drawing.Size(41, 21);
            this.roundedToggleButton1.TabIndex = 43;
            this.roundedToggleButton1.Text = "roundedToggleButton1";
            this.roundedToggleButton1.UseVisualStyleBackColor = true;
            this.roundedToggleButton1.CheckedChanged += new System.EventHandler(this.roundedToggleButton1_CheckedChanged);
            // 
            // roundedButton3
            // 
            this.roundedButton3.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.roundedButton3.BorderColor = System.Drawing.Color.Black;
            this.roundedButton3.BorderRadius = 5;
            this.roundedButton3.BorderSize = 0;
            this.roundedButton3.FlatAppearance.BorderSize = 0;
            this.roundedButton3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.roundedButton3.ForeColor = System.Drawing.Color.White;
            this.roundedButton3.Location = new System.Drawing.Point(179, 115);
            this.roundedButton3.Name = "roundedButton3";
            this.roundedButton3.Size = new System.Drawing.Size(75, 23);
            this.roundedButton3.TabIndex = 39;
            this.roundedButton3.Text = "Set Volume";
            this.roundedButton3.UseVisualStyleBackColor = false;
            this.roundedButton3.Click += new System.EventHandler(this.roundedButton3_Click);
            // 
            // trackBarCustom1
            // 
            this.trackBarCustom1.AutoSize = false;
            this.trackBarCustom1.KnobColor = System.Drawing.Color.MediumSlateBlue;
            this.trackBarCustom1.Location = new System.Drawing.Point(13, 147);
            this.trackBarCustom1.Maximum = 100;
            this.trackBarCustom1.Name = "trackBarCustom1";
            this.trackBarCustom1.Size = new System.Drawing.Size(327, 25);
            this.trackBarCustom1.TabIndex = 38;
            this.trackBarCustom1.TickStyle = System.Windows.Forms.TickStyle.None;
            // 
            // roundedButton2
            // 
            this.roundedButton2.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.roundedButton2.BorderColor = System.Drawing.Color.Black;
            this.roundedButton2.BorderRadius = 5;
            this.roundedButton2.BorderSize = 0;
            this.roundedButton2.FlatAppearance.BorderSize = 0;
            this.roundedButton2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.roundedButton2.ForeColor = System.Drawing.Color.White;
            this.roundedButton2.Location = new System.Drawing.Point(17, 86);
            this.roundedButton2.Name = "roundedButton2";
            this.roundedButton2.Size = new System.Drawing.Size(75, 23);
            this.roundedButton2.TabIndex = 1;
            this.roundedButton2.Text = "Back";
            this.roundedButton2.UseVisualStyleBackColor = false;
            this.roundedButton2.Click += new System.EventHandler(this.roundedButton2_Click);
            // 
            // roundedButton1
            // 
            this.roundedButton1.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.roundedButton1.BorderColor = System.Drawing.Color.Black;
            this.roundedButton1.BorderRadius = 5;
            this.roundedButton1.BorderSize = 0;
            this.roundedButton1.FlatAppearance.BorderSize = 0;
            this.roundedButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.roundedButton1.ForeColor = System.Drawing.Color.White;
            this.roundedButton1.Location = new System.Drawing.Point(98, 86);
            this.roundedButton1.Name = "roundedButton1";
            this.roundedButton1.Size = new System.Drawing.Size(75, 23);
            this.roundedButton1.TabIndex = 0;
            this.roundedButton1.Text = "Next";
            this.roundedButton1.UseVisualStyleBackColor = false;
            this.roundedButton1.Click += new System.EventHandler(this.roundedButton1_Click);
            // 
            // MainClient
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(49)))), ((int)(((byte)(69)))));
            this.ClientSize = new System.Drawing.Size(352, 259);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.roundedToggleButton3);
            this.Controls.Add(this.roundedButton8);
            this.Controls.Add(this.roundedButton7);
            this.Controls.Add(this.roundedButton6);
            this.Controls.Add(this.roundedButton5);
            this.Controls.Add(this.roundedButton4);
            this.Controls.Add(this.customTextBox1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.roundedToggleButton2);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.roundedToggleButton1);
            this.Controls.Add(this.roundedButton3);
            this.Controls.Add(this.trackBarCustom1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.roundedButton2);
            this.Controls.Add(this.roundedButton1);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainClient";
            this.Text = " ";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.trackBarCustom1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MusicPlayer.RoundedButton roundedButton1;
        private MusicPlayer.RoundedButton roundedButton2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private MusicPlayer.TrackBarCustom trackBarCustom1;
        private MusicPlayer.RoundedButton roundedButton3;
        private System.Windows.Forms.Label label7;
        private MusicPlayer.RoundedToggleButton roundedToggleButton1;
        private System.Windows.Forms.Label label3;
        private MusicPlayer.RoundedToggleButton roundedToggleButton2;
        private MusicPlayer.CustomTextBox customTextBox1;
        private MusicPlayer.RoundedButton roundedButton4;
        private MusicPlayer.RoundedButton roundedButton5;
        private MusicPlayer.RoundedButton roundedButton6;
        private MusicPlayer.RoundedButton roundedButton7;
        private MusicPlayer.RoundedButton roundedButton8;
        private System.Windows.Forms.Label label4;
        private MusicPlayer.RoundedToggleButton roundedToggleButton3;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label8;
    }
}

