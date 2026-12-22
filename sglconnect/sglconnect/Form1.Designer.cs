namespace sglconnect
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
            btnSave = new Button();
            butsave = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtGradename = new TextBox();
            txtGradegroup = new TextBox();
            txtgradeorder = new TextBox();
            txtcolour = new TextBox();
            SuspendLayout();
            // 
            // btnSave
            // 
            btnSave.Location = new Point(12, 12);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(107, 25);
            btnSave.TabIndex = 0;
            btnSave.Text = "conncet";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // butsave
            // 
            butsave.Location = new Point(166, 12);
            butsave.Name = "butsave";
            butsave.RightToLeft = RightToLeft.Yes;
            butsave.Size = new Size(113, 25);
            butsave.TabIndex = 1;
            butsave.Text = "save";
            butsave.UseVisualStyleBackColor = true;
            butsave.Click += butsave_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 76);
            label1.Name = "label1";
            label1.Size = new Size(70, 15);
            label1.TabIndex = 2;
            label1.Text = "GradeName";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(24, 146);
            label2.Name = "label2";
            label2.Size = new Size(68, 15);
            label2.TabIndex = 2;
            label2.Text = "GradeOrder";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(24, 175);
            label3.Name = "label3";
            label3.Size = new Size(43, 15);
            label3.TabIndex = 2;
            label3.Text = "Colour";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(24, 109);
            label4.Name = "label4";
            label4.Size = new Size(71, 15);
            label4.TabIndex = 2;
            label4.Text = "GradeGroup";
            // 
            // txtGradename
            // 
            txtGradename.Location = new Point(131, 68);
            txtGradename.Name = "txtGradename";
            txtGradename.Size = new Size(100, 23);
            txtGradename.TabIndex = 3;
            txtGradename.TextChanged += txtGradename_TextChanged;
            // 
            // txtGradegroup
            // 
            txtGradegroup.Location = new Point(131, 106);
            txtGradegroup.Name = "txtGradegroup";
            txtGradegroup.Size = new Size(100, 23);
            txtGradegroup.TabIndex = 3;
            txtGradegroup.TextChanged += txtGradegroup_TextChanged;
            // 
            // txtgradeorder
            // 
            txtgradeorder.Location = new Point(131, 138);
            txtgradeorder.Name = "txtgradeorder";
            txtgradeorder.Size = new Size(100, 23);
            txtgradeorder.TabIndex = 3;
            // 
            // txtcolour
            // 
            txtcolour.Location = new Point(131, 167);
            txtcolour.Name = "txtcolour";
            txtcolour.Size = new Size(100, 23);
            txtcolour.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(457, 264);
            Controls.Add(txtcolour);
            Controls.Add(txtgradeorder);
            Controls.Add(txtGradegroup);
            Controls.Add(txtGradename);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(butsave);
            Controls.Add(btnSave);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSave;
        private Button butsave;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtGradename;
        private TextBox txtGradegroup;
        private TextBox txtgradeorder;
        private TextBox txtcolour;
    }
}
