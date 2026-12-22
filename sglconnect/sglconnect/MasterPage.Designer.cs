namespace sglconnect
{
    partial class MasterPage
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
            btnGrade = new Button();
            btnSubject = new Button();
            btnstudent = new Button();
            SuspendLayout();
            // 
            // btnGrade
            // 
            btnGrade.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGrade.Location = new Point(46, 64);
            btnGrade.Name = "btnGrade";
            btnGrade.Size = new Size(132, 50);
            btnGrade.TabIndex = 0;
            btnGrade.Text = "Grade ";
            btnGrade.UseVisualStyleBackColor = true;
            btnGrade.Click += btnGrade_Click;
            // 
            // btnSubject
            // 
            btnSubject.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSubject.Location = new Point(46, 137);
            btnSubject.Name = "btnSubject";
            btnSubject.Size = new Size(132, 48);
            btnSubject.TabIndex = 1;
            btnSubject.Text = "Subject";
            btnSubject.UseVisualStyleBackColor = true;
            btnSubject.Click += btnSubject_Click;
            // 
            // btnstudent
            // 
            btnstudent.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnstudent.Location = new Point(46, 205);
            btnstudent.Name = "btnstudent";
            btnstudent.Size = new Size(132, 51);
            btnstudent.TabIndex = 2;
            btnstudent.Text = "Student";
            btnstudent.UseVisualStyleBackColor = true;
            // 
            // MasterPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(216, 320);
            Controls.Add(btnstudent);
            Controls.Add(btnSubject);
            Controls.Add(btnGrade);
            Name = "MasterPage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MasterPage";
            ResumeLayout(false);
        }

        #endregion

        private Button btnGrade;
        private Button btnSubject;
        private Button btnstudent;
    }
}