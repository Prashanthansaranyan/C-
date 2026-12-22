namespace sglconnect
{
    partial class studentForm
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
            dataGridView1 = new DataGridView();
            btnConnect = new Button();
            btnInsert = new Button();
            btnDelete = new Button();
            btnGet = new Button();
            btnclear = new Button();
            btnUpdate = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 51);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(904, 372);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(12, 440);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(87, 36);
            btnConnect.TabIndex = 1;
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(115, 440);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(87, 36);
            btnInsert.TabIndex = 1;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(318, 440);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(87, 36);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnGet
            // 
            btnGet.Location = new Point(208, 440);
            btnGet.Name = "btnGet";
            btnGet.Size = new Size(87, 36);
            btnGet.TabIndex = 1;
            btnGet.Text = "Get All";
            btnGet.UseVisualStyleBackColor = true;
            btnGet.Click += btnGet_Click;
            // 
            // btnclear
            // 
            btnclear.Location = new Point(532, 440);
            btnclear.Name = "btnclear";
            btnclear.Size = new Size(87, 36);
            btnclear.TabIndex = 1;
            btnclear.Text = "Clear";
            btnclear.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(427, 440);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(87, 36);
            btnUpdate.TabIndex = 1;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // studentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(941, 528);
            Controls.Add(btnGet);
            Controls.Add(btnUpdate);
            Controls.Add(btnclear);
            Controls.Add(btnDelete);
            Controls.Add(btnInsert);
            Controls.Add(btnConnect);
            Controls.Add(dataGridView1);
            Name = "studentForm";
            Text = "studentForm";
            Load += studentForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnConnect;
        private Button btnInsert;
        private Button btnDelete;
        private Button btnGet;
        private Button btnclear;
        private Button btnUpdate;
    }
}