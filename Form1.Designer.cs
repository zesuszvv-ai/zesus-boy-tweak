namespace zesusLDMtweaks
{
    partial class powerThrottleOff_Click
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(powerThrottleOff_Click));
            panel1 = new Panel();
            panel2 = new Panel();
            pictureBox1 = new PictureBox();
            gpuSched = new Button();
            disableAnimations = new Button();
            mmcssZero = new Button();
            button1 = new Button();
            debloatApps = new Button();
            finalBoost = new Button();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Control;
            panel1.Location = new Point(-57, 96);
            panel1.Name = "panel1";
            panel1.Size = new Size(860, 10);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.Control;
            panel2.Location = new Point(114, -2);
            panel2.Name = "panel2";
            panel2.Size = new Size(10, 452);
            panel2.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(177, -2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(601, 92);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // gpuSched
            // 
            gpuSched.BackColor = SystemColors.ButtonFace;
            gpuSched.FlatAppearance.BorderColor = Color.WhiteSmoke;
            gpuSched.FlatStyle = FlatStyle.Flat;
            gpuSched.Location = new Point(193, 136);
            gpuSched.Name = "gpuSched";
            gpuSched.Size = new Size(113, 35);
            gpuSched.TabIndex = 3;
            gpuSched.Text = "Gpu Schelding";
            gpuSched.UseVisualStyleBackColor = false;
            gpuSched.Click += gpuSched_Click;
            // 
            // disableAnimations
            // 
            disableAnimations.BackColor = SystemColors.ButtonFace;
            disableAnimations.FlatAppearance.BorderColor = Color.WhiteSmoke;
            disableAnimations.FlatStyle = FlatStyle.Flat;
            disableAnimations.Location = new Point(418, 136);
            disableAnimations.Name = "disableAnimations";
            disableAnimations.Size = new Size(113, 35);
            disableAnimations.TabIndex = 4;
            disableAnimations.Text = "Disable Animations";
            disableAnimations.UseVisualStyleBackColor = false;
            disableAnimations.Click += disableAnimations_Click;
            // 
            // mmcssZero
            // 
            mmcssZero.BackColor = SystemColors.ButtonFace;
            mmcssZero.FlatAppearance.BorderColor = Color.WhiteSmoke;
            mmcssZero.FlatStyle = FlatStyle.Flat;
            mmcssZero.Location = new Point(629, 136);
            mmcssZero.Name = "mmcssZero";
            mmcssZero.Size = new Size(113, 35);
            mmcssZero.TabIndex = 5;
            mmcssZero.Text = "Zero MMCSS";
            mmcssZero.UseVisualStyleBackColor = false;
            mmcssZero.Click += mmcssZero_Click;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ButtonFace;
            button1.FlatAppearance.BorderColor = Color.WhiteSmoke;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Location = new Point(177, 355);
            button1.Name = "button1";
            button1.Size = new Size(147, 35);
            button1.TabIndex = 6;
            button1.Text = "Disable Power Throttling";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // debloatApps
            // 
            debloatApps.BackColor = SystemColors.ButtonFace;
            debloatApps.FlatAppearance.BorderColor = Color.WhiteSmoke;
            debloatApps.FlatStyle = FlatStyle.Flat;
            debloatApps.Location = new Point(393, 355);
            debloatApps.Name = "debloatApps";
            debloatApps.Size = new Size(147, 35);
            debloatApps.TabIndex = 7;
            debloatApps.Text = "Debloat Apps";
            debloatApps.UseVisualStyleBackColor = false;
            debloatApps.Click += debloatApps_Click;
            // 
            // finalBoost
            // 
            finalBoost.BackColor = SystemColors.ButtonFace;
            finalBoost.FlatAppearance.BorderColor = Color.WhiteSmoke;
            finalBoost.FlatStyle = FlatStyle.Flat;
            finalBoost.Location = new Point(615, 355);
            finalBoost.Name = "finalBoost";
            finalBoost.Size = new Size(147, 35);
            finalBoost.TabIndex = 8;
            finalBoost.Text = "Final Boost";
            finalBoost.UseVisualStyleBackColor = false;
            finalBoost.Click += finalBoost_Click;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.ButtonFace;
            button2.FlatAppearance.BorderColor = Color.WhiteSmoke;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Location = new Point(8, 136);
            button2.Name = "button2";
            button2.Size = new Size(88, 35);
            button2.TabIndex = 9;
            button2.Text = "Latency";
            button2.UseVisualStyleBackColor = false;
            // 
            // powerThrottleOff_Click
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(800, 450);
            Controls.Add(button2);
            Controls.Add(finalBoost);
            Controls.Add(debloatApps);
            Controls.Add(button1);
            Controls.Add(mmcssZero);
            Controls.Add(disableAnimations);
            Controls.Add(gpuSched);
            Controls.Add(pictureBox1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "powerThrottleOff_Click";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private PictureBox pictureBox1;
        private Button gpuSched;
        private Button disableAnimations;
        private Button mmcssZero;
        private Button button1;
        private Button debloatApps;
        private Button finalBoost;
        private Button button2;
    }
}
