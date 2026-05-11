namespace lab4
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.rb90 = new System.Windows.Forms.RadioButton();
            this.rb180 = new System.Windows.Forms.RadioButton();
            this.rb270 = new System.Windows.Forms.RadioButton();
            this.btnRotate = new System.Windows.Forms.Button();
            this.btnInvertColors = new System.Windows.Forms.Button();
            this.btnUpsideDown = new System.Windows.Forms.Button();
            this.btnOnlyGreen = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Location = new System.Drawing.Point(180, 20);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(580, 480);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // rb90
            // 
            this.rb90.AutoSize = true;
            this.rb90.Checked = true;
            this.rb90.Location = new System.Drawing.Point(20, 20);
            this.rb90.Name = "rb90";
            this.rb90.Size = new System.Drawing.Size(43, 17);
            this.rb90.TabIndex = 1;
            this.rb90.TabStop = true;
            this.rb90.Text = "90°";
            this.rb90.UseVisualStyleBackColor = true;
            // 
            // rb180
            // 
            this.rb180.AutoSize = true;
            this.rb180.Location = new System.Drawing.Point(20, 45);
            this.rb180.Name = "rb180";
            this.rb180.Size = new System.Drawing.Size(49, 17);
            this.rb180.TabIndex = 2;
            this.rb180.Text = "180°";
            this.rb180.UseVisualStyleBackColor = true;
            // 
            // rb270
            // 
            this.rb270.AutoSize = true;
            this.rb270.Location = new System.Drawing.Point(20, 70);
            this.rb270.Name = "rb270";
            this.rb270.Size = new System.Drawing.Size(49, 17);
            this.rb270.TabIndex = 3;
            this.rb270.Text = "270°";
            this.rb270.UseVisualStyleBackColor = true;
            // 
            // btnRotate
            // 
            this.btnRotate.BackColor = System.Drawing.Color.LightCoral;
            this.btnRotate.Location = new System.Drawing.Point(20, 100);
            this.btnRotate.Name = "btnRotate";
            this.btnRotate.Size = new System.Drawing.Size(130, 40);
            this.btnRotate.TabIndex = 4;
            this.btnRotate.Text = "Rotate";
            this.btnRotate.UseVisualStyleBackColor = false;
            this.btnRotate.Click += new System.EventHandler(this.btnRotate_Click);
            // 
            // btnInvertColors
            // 
            this.btnInvertColors.BackColor = System.Drawing.Color.LightBlue;
            this.btnInvertColors.Location = new System.Drawing.Point(20, 150);
            this.btnInvertColors.Name = "btnInvertColors";
            this.btnInvertColors.Size = new System.Drawing.Size(130, 40);
            this.btnInvertColors.TabIndex = 5;
            this.btnInvertColors.Text = "Invert Colors";
            this.btnInvertColors.UseVisualStyleBackColor = false;
            this.btnInvertColors.Click += new System.EventHandler(this.btnInvertColors_Click);
            // 
            // btnUpsideDown
            // 
            this.btnUpsideDown.BackColor = System.Drawing.Color.LightBlue;
            this.btnUpsideDown.Location = new System.Drawing.Point(20, 200);
            this.btnUpsideDown.Name = "btnUpsideDown";
            this.btnUpsideDown.Size = new System.Drawing.Size(130, 40);
            this.btnUpsideDown.TabIndex = 6;
            this.btnUpsideDown.Text = "Upside Down";
            this.btnUpsideDown.UseVisualStyleBackColor = false;
            this.btnUpsideDown.Click += new System.EventHandler(this.btnUpsideDown_Click);
            // 
            // btnOnlyGreen
            // 
            this.btnOnlyGreen.BackColor = System.Drawing.Color.LightGreen;
            this.btnOnlyGreen.Location = new System.Drawing.Point(20, 250);
            this.btnOnlyGreen.Name = "btnOnlyGreen";
            this.btnOnlyGreen.Size = new System.Drawing.Size(130, 40);
            this.btnOnlyGreen.TabIndex = 7;
            this.btnOnlyGreen.Text = "OnlyGreen";
            this.btnOnlyGreen.UseVisualStyleBackColor = false;
            this.btnOnlyGreen.Click += new System.EventHandler(this.btnOnlyGreen_Click);
            // 
            // btnLoad
            // 
            this.btnLoad.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnLoad.Location = new System.Drawing.Point(20, 300);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(130, 40);
            this.btnLoad.TabIndex = 8;
            this.btnLoad.Text = "Load";
            this.btnLoad.UseVisualStyleBackColor = false;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 521);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnOnlyGreen);
            this.Controls.Add(this.btnUpsideDown);
            this.Controls.Add(this.btnInvertColors);
            this.Controls.Add(this.btnRotate);
            this.Controls.Add(this.rb270);
            this.Controls.Add(this.rb180);
            this.Controls.Add(this.rb90);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Form1";
            this.Text = "Main Window";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.RadioButton rb90;
        private System.Windows.Forms.RadioButton rb180;
        private System.Windows.Forms.RadioButton rb270;
        private System.Windows.Forms.Button btnRotate;
        private System.Windows.Forms.Button btnInvertColors;
        private System.Windows.Forms.Button btnUpsideDown;
        private System.Windows.Forms.Button btnOnlyGreen;
        private System.Windows.Forms.Button btnLoad;
    }
}