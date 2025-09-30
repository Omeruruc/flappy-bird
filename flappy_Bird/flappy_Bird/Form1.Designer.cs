namespace flappy_Bird
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            bird = new PictureBox();
            zemin = new PictureBox();
            boruAlt = new PictureBox();
            boruÜst = new PictureBox();
            GameTime = new System.Windows.Forms.Timer(components);
            ScoreText = new Label();
            btnTekrarOyna = new Button();
            ((System.ComponentModel.ISupportInitialize)bird).BeginInit();
            ((System.ComponentModel.ISupportInitialize)zemin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)boruAlt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)boruÜst).BeginInit();
            SuspendLayout();
            // 
            // bird
            // 
            bird.Image = (Image)resources.GetObject("bird.Image");
            bird.Location = new Point(61, 81);
            bird.Name = "bird";
            bird.Size = new Size(59, 61);
            bird.SizeMode = PictureBoxSizeMode.StretchImage;
            bird.TabIndex = 0;
            bird.TabStop = false;
            bird.Click += bird_Click;
            // 
            // zemin
            // 
            zemin.Image = (Image)resources.GetObject("zemin.Image");
            zemin.Location = new Point(-2, 379);
            zemin.Name = "zemin";
            zemin.Size = new Size(800, 78);
            zemin.SizeMode = PictureBoxSizeMode.StretchImage;
            zemin.TabIndex = 1;
            zemin.TabStop = false;
            zemin.Click += pictureBox2_Click;
            // 
            // boruAlt
            // 
            boruAlt.Image = (Image)resources.GetObject("boruAlt.Image");
            boruAlt.Location = new Point(525, 272);
            boruAlt.Name = "boruAlt";
            boruAlt.Size = new Size(106, 111);
            boruAlt.SizeMode = PictureBoxSizeMode.StretchImage;
            boruAlt.TabIndex = 2;
            boruAlt.TabStop = false;
            boruAlt.Click += pictureBox3_Click;
            // 
            // boruÜst
            // 
            boruÜst.Image = (Image)resources.GetObject("boruÜst.Image");
            boruÜst.Location = new Point(490, 0);
            boruÜst.Name = "boruÜst";
            boruÜst.Size = new Size(106, 106);
            boruÜst.SizeMode = PictureBoxSizeMode.StretchImage;
            boruÜst.TabIndex = 3;
            boruÜst.TabStop = false;
            boruÜst.Click += pictureBox4_Click;
            // 
            // GameTime
            // 
            GameTime.Enabled = true;
            GameTime.Interval = 20;
            GameTime.Tick += GameTimeEvent;
            // 
            // ScoreText
            // 
            ScoreText.AutoSize = true;
            ScoreText.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 162);
            ScoreText.Location = new Point(12, 460);
            ScoreText.Name = "ScoreText";
            ScoreText.Size = new Size(130, 45);
            ScoreText.TabIndex = 4;
            ScoreText.Text = "Skor: 0";
            // 
            // btnTekrarOyna
            // 
            btnTekrarOyna.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnTekrarOyna.Location = new Point(300, 200);
            btnTekrarOyna.Name = "btnTekrarOyna";
            btnTekrarOyna.Size = new Size(200, 60);
            btnTekrarOyna.TabIndex = 5;
            btnTekrarOyna.Text = "Tekrar Oyna";
            btnTekrarOyna.UseVisualStyleBackColor = true;
            btnTekrarOyna.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Aqua;
            ClientSize = new Size(800, 498);
            Controls.Add(btnTekrarOyna);
            Controls.Add(ScoreText);
            Controls.Add(boruÜst);
            Controls.Add(boruAlt);
            Controls.Add(zemin);
            Controls.Add(bird);
            Name = "Form1";
            Text = "Flappy Bird";
            Load += Form1_Load;
            KeyDown += gamekeyisdown;
            KeyUp += gamekeyisup;
            ((System.ComponentModel.ISupportInitialize)bird).EndInit();
            ((System.ComponentModel.ISupportInitialize)zemin).EndInit();
            ((System.ComponentModel.ISupportInitialize)boruAlt).EndInit();
            ((System.ComponentModel.ISupportInitialize)boruÜst).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        
        private PictureBox bird;
        private PictureBox zemin;
        private PictureBox boruAlt;
        private PictureBox boruÜst;
        private System.Windows.Forms.Timer GameTime;
        private Label ScoreText;
        private Button btnTekrarOyna;
    }
}
