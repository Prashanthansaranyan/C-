namespace sglconnect
{
    partial class Form2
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
            btnSave = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtSubjectname = new TextBox();
            txtSubjectOrder = new TextBox();
            txtSubjectindex = new TextBox();
            SubjectNumber = new Label();
            txtNumber = new TextBox();
            colorDialog1 = new ColorDialog();
            btnColour = new Button();
            colorDialog2 = new ColorDialog();
            btnUpdate = new Button();
            butDelete = new Button();
            label5 = new Label();
            txtSubjectid = new TextBox();
            btnSearch = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(7, 22);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(75, 23);
            btnConnect.TabIndex = 0;
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(7, 283);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 1;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 106);
            label1.Name = "label1";
            label1.Size = new Size(78, 15);
            label1.TabIndex = 2;
            label1.Text = "SubjectName";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(3, 145);
            label2.Name = "label2";
            label2.Size = new Size(78, 15);
            label2.TabIndex = 3;
            label2.Text = "Subject index";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 175);
            label3.Name = "label3";
            label3.Size = new Size(76, 15);
            label3.TabIndex = 4;
            label3.Text = "SubjectOrder";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(10, 205);
            label4.Name = "label4";
            label4.Size = new Size(43, 15);
            label4.TabIndex = 5;
            label4.Text = "Colour";
            // 
            // txtSubjectname
            // 
            txtSubjectname.Location = new Point(127, 103);
            txtSubjectname.Name = "txtSubjectname";
            txtSubjectname.Size = new Size(100, 23);
            txtSubjectname.TabIndex = 6;
            txtSubjectname.TextChanged += txtSubjectname_TextChanged;
            // 
            // txtSubjectOrder
            // 
            txtSubjectOrder.Location = new Point(127, 167);
            txtSubjectOrder.Name = "txtSubjectOrder";
            txtSubjectOrder.Size = new Size(100, 23);
            txtSubjectOrder.TabIndex = 6;
            txtSubjectOrder.TextChanged += txtSubjectOrder_TextChanged;
            // 
            // txtSubjectindex
            // 
            txtSubjectindex.Location = new Point(127, 137);
            txtSubjectindex.Name = "txtSubjectindex";
            txtSubjectindex.Size = new Size(100, 23);
            txtSubjectindex.TabIndex = 6;
            txtSubjectindex.TextChanged += txtSubjectindex_TextChanged;
            // 
            // SubjectNumber
            // 
            SubjectNumber.AutoSize = true;
            SubjectNumber.Location = new Point(6, 239);
            SubjectNumber.Name = "SubjectNumber";
            SubjectNumber.Size = new Size(90, 15);
            SubjectNumber.TabIndex = 7;
            SubjectNumber.Text = "SubjectNumber";
            SubjectNumber.Click += SubjectNumber_Click;
            // 
            // txtNumber
            // 
            txtNumber.Location = new Point(127, 231);
            txtNumber.Name = "txtNumber";
            txtNumber.Size = new Size(100, 23);
            txtNumber.TabIndex = 8;
            txtNumber.TextChanged += txtNumber_TextChanged;
            // 
            // btnColour
            // 
            btnColour.Location = new Point(127, 197);
            btnColour.Name = "btnColour";
            btnColour.Size = new Size(100, 23);
            btnColour.TabIndex = 9;
            btnColour.Text = "select colour";
            btnColour.UseVisualStyleBackColor = true;
            btnColour.Click += btnColour_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(87, 283);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // butDelete
            // 
            butDelete.Location = new Point(179, 283);
            butDelete.Name = "butDelete";
            butDelete.Size = new Size(75, 23);
            butDelete.TabIndex = 11;
            butDelete.Text = "Delete";
            butDelete.UseVisualStyleBackColor = true;
            butDelete.Click += butDelete_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(3, 75);
            label5.Name = "label5";
            label5.Size = new Size(59, 15);
            label5.TabIndex = 12;
            label5.Text = "Subject Id";
            // 
            // txtSubjectid
            // 
            txtSubjectid.Location = new Point(127, 67);
            txtSubjectid.Name = "txtSubjectid";
            txtSubjectid.Size = new Size(100, 23);
            txtSubjectid.TabIndex = 13;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(136, 22);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 14;
            btnSearch.Text = "DataShow";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(283, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(637, 419);
            dataGridView1.TabIndex = 15;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(923, 422);
            Controls.Add(dataGridView1);
            Controls.Add(btnSearch);
            Controls.Add(txtSubjectid);
            Controls.Add(label5);
            Controls.Add(butDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnColour);
            Controls.Add(txtNumber);
            Controls.Add(SubjectNumber);
            Controls.Add(txtSubjectindex);
            Controls.Add(txtSubjectOrder);
            Controls.Add(txtSubjectname);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnSave);
            Controls.Add(btnConnect);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion


        private Button btnConnect;
        private Button btnSave;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtSubjectname;
        private TextBox txtSubjectOrder;
        private TextBox txtSubjectindex;
        private Label SubjectNumber;
        private TextBox txtNumber;
        private ColorDialog colorDialog1;
        private Button btnColour;
        private ColorDialog colorDialog2;
        private Button btnUpdate;
        private Button butDelete;
        private Label label5;
        private TextBox txtSubjectid;
        private Button btnSearch;
        private DataGridView dataGridView1;
    }
}