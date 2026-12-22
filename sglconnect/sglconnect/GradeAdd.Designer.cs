namespace sglconnect
{
    partial class GradeAdd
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
            btnColour = new Button();
          
            this.txtgroup = new TextBox();
            this.txtOrder = new TextBox();
            txtname = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnSave = new Button();
            SuspendLayout();
            // 
            // btnColour
            // 
            btnColour.Location = new Point(215, 201);
            btnColour.Name = "btnColour";
            btnColour.Size = new Size(100, 23);
            btnColour.TabIndex = 23;
            btnColour.Text = "select colour";
            btnColour.UseVisualStyleBackColor = true;
            // 
          
            // txtgroup
            // 
            this.txtgroup.Location = new Point(215, 82);
            this.txtgroup.Name = "txtgroup";
            this.txtgroup.Size = new Size(100, 23);
            this.txtgroup.TabIndex = 18;
            // 
            // txtOrder
            // 
            this.txtOrder.Location = new Point(215, 141);
            this.txtOrder.Name = "txtOrder";
            this.txtOrder.Size = new Size(100, 23);
            this.txtOrder.TabIndex = 19;
            // 
            // txtname
            // 
            txtname.Location = new Point(215, 36);
            txtname.Name = "txtname";
            txtname.Size = new Size(100, 23);
            txtname.TabIndex = 20;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15.75F);
            label4.Location = new Point(5, 193);
            label4.Name = "label4";
            label4.Size = new Size(74, 30);
            label4.TabIndex = 17;
            label4.Text = "Colour";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15.75F);
            label3.Location = new Point(5, 134);
            label3.Name = "label3";
            label3.Size = new Size(127, 30);
            label3.TabIndex = 16;
            label3.Text = "Grade Order";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15.75F);
            label2.Location = new Point(-1, 75);
            label2.Name = "label2";
            label2.Size = new Size(131, 30);
            label2.TabIndex = 15;
            label2.Text = "Grade Group";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F);
            label1.Location = new Point(2, 29);
            label1.Name = "label1";
            label1.Size = new Size(128, 30);
            label1.TabIndex = 14;
            label1.Text = "grade Name";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(115, 252);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 33);
            btnSave.TabIndex = 26;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // GradeAdd
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(352, 295);
            Controls.Add(btnSave);
            Controls.Add(btnColour);
            
            Controls.Add(this.txtgroup);
            Controls.Add(this.txtOrder);
            Controls.Add(txtname);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "GradeAdd";
            Text = "GradeAdd";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

       
        private Label label5;
        private Button btnColour;
      
        private TextBox txtgroup;
        private TextBox txtOrder;
        private TextBox txtname;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnSave;
    }
}