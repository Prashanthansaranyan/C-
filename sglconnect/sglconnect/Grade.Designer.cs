namespace sglconnect
{
    partial class Grade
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
            btnConnect = new Button();
            btnAdd = new Button();
            btnShow = new Button();
            btnEdit = new Button();
            butDelete = new Button();
            btnDataShow = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // btnConnect
            // 
            btnConnect.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnConnect.Location = new Point(-1, 12);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(127, 38);
            btnConnect.TabIndex = 0;
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(-1, 139);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(127, 41);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "AddGrade";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnShow
            // 
            btnShow.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnShow.Location = new Point(-1, 200);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(127, 39);
            btnShow.TabIndex = 2;
            btnShow.Text = "ShowGrade";
            btnShow.UseVisualStyleBackColor = true;
            // 
            // btnEdit
            // 
            btnEdit.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEdit.Location = new Point(-1, 258);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(127, 37);
            btnEdit.TabIndex = 4;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // butDelete
            // 
            butDelete.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            butDelete.Location = new Point(-1, 319);
            butDelete.Name = "butDelete";
            butDelete.Size = new Size(127, 32);
            butDelete.TabIndex = 5;
            butDelete.Text = "Delete";
            butDelete.UseVisualStyleBackColor = true;
            // 
            // btnDataShow
            // 
            btnDataShow.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDataShow.Location = new Point(-1, 72);
            btnDataShow.Name = "btnDataShow";
            btnDataShow.Size = new Size(127, 39);
            btnDataShow.TabIndex = 6;
            btnDataShow.Text = "Data Show";
            btnDataShow.UseVisualStyleBackColor = true;
            btnDataShow.Click += btnDataShow_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(153, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(648, 417);
            dataGridView1.TabIndex = 7;
            // 
            // Grade
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 429);
            Controls.Add(dataGridView1);
            Controls.Add(btnDataShow);
            Controls.Add(butDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnShow);
            Controls.Add(btnAdd);
            Controls.Add(btnConnect);
            Name = "Grade";
            Text = "Grade";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnConnect;
        private Button btnAdd;
        private Button btnShow;
        private Button btnEdit;
        private Button butDelete;
        private Button btnDataShow;
        private DataGridView dataGridView1;
    }
}