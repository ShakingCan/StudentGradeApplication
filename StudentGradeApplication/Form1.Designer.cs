namespace StudentGradeApplication
{
    partial class frmStudentGradeProgram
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmStudentGradeProgram));
            this.namelbl = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.nametb = new System.Windows.Forms.TextBox();
            this.engtb = new System.Windows.Forms.TextBox();
            this.mathtb = new System.Windows.Forms.TextBox();
            this.sciencetb = new System.Windows.Forms.TextBox();
            this.filipinotb = new System.Windows.Forms.TextBox();
            this.historytb = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.outputLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // namelbl
            // 
            this.namelbl.AutoSize = true;
            this.namelbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.namelbl.Location = new System.Drawing.Point(16, 6);
            this.namelbl.Name = "namelbl";
            this.namelbl.Size = new System.Drawing.Size(61, 24);
            this.namelbl.TabIndex = 0;
            this.namelbl.Text = "Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(13, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 24);
            this.label2.TabIndex = 1;
            this.label2.Text = "English";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(15, 73);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 24);
            this.label3.TabIndex = 2;
            this.label3.Text = "Math";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(14, 99);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(79, 24);
            this.label4.TabIndex = 3;
            this.label4.Text = "Science";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(15, 127);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(71, 24);
            this.label5.TabIndex = 4;
            this.label5.Text = "Filipino";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(15, 161);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(64, 24);
            this.label6.TabIndex = 5;
            this.label6.Text = "history";
            // 
            // nametb
            // 
            this.nametb.Location = new System.Drawing.Point(100, 6);
            this.nametb.Name = "nametb";
            this.nametb.Size = new System.Drawing.Size(128, 20);
            this.nametb.TabIndex = 6;
            // 
            // engtb
            // 
            this.engtb.Location = new System.Drawing.Point(96, 47);
            this.engtb.Name = "engtb";
            this.engtb.Size = new System.Drawing.Size(128, 20);
            this.engtb.TabIndex = 7;
            // 
            // mathtb
            // 
            this.mathtb.Location = new System.Drawing.Point(95, 75);
            this.mathtb.Name = "mathtb";
            this.mathtb.Size = new System.Drawing.Size(128, 20);
            this.mathtb.TabIndex = 8;
            // 
            // sciencetb
            // 
            this.sciencetb.Location = new System.Drawing.Point(94, 103);
            this.sciencetb.Name = "sciencetb";
            this.sciencetb.Size = new System.Drawing.Size(128, 20);
            this.sciencetb.TabIndex = 9;
            // 
            // filipinotb
            // 
            this.filipinotb.Location = new System.Drawing.Point(95, 130);
            this.filipinotb.Name = "filipinotb";
            this.filipinotb.Size = new System.Drawing.Size(128, 20);
            this.filipinotb.TabIndex = 10;
            this.filipinotb.TextChanged += new System.EventHandler(this.filipinotb_TextChanged);
            // 
            // historytb
            // 
            this.historytb.Location = new System.Drawing.Point(93, 164);
            this.historytb.Name = "historytb";
            this.historytb.Size = new System.Drawing.Size(129, 20);
            this.historytb.TabIndex = 11;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.button1.Location = new System.Drawing.Point(38, 194);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(170, 41);
            this.button1.TabIndex = 12;
            this.button1.Text = "Generate average";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // outputLabel
            // 
            this.outputLabel.AutoSize = true;
            this.outputLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.outputLabel.Location = new System.Drawing.Point(248, 101);
            this.outputLabel.Name = "outputLabel";
            this.outputLabel.Size = new System.Drawing.Size(51, 20);
            this.outputLabel.TabIndex = 13;
            this.outputLabel.Text = "label7";
            this.outputLabel.Visible = false;
            this.outputLabel.Click += new System.EventHandler(this.outputLabel_Click);
            // 
            // frmStudentGradeProgram
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::StudentGradeApplication.Properties.Resources.mambo;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(495, 257);
            this.Controls.Add(this.outputLabel);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.historytb);
            this.Controls.Add(this.filipinotb);
            this.Controls.Add(this.sciencetb);
            this.Controls.Add(this.mathtb);
            this.Controls.Add(this.engtb);
            this.Controls.Add(this.nametb);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.namelbl);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmStudentGradeProgram";
            this.Text = "frmStudentGradeProgram";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label namelbl;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox nametb;
        private System.Windows.Forms.TextBox engtb;
        private System.Windows.Forms.TextBox mathtb;
        private System.Windows.Forms.TextBox sciencetb;
        private System.Windows.Forms.TextBox filipinotb;
        private System.Windows.Forms.TextBox historytb;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label outputLabel;
    }
}

