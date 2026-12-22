
using System;
using System.Drawing;
using System.Windows.Forms;

namespace sglconnect
{
    partial class studentadd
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            label15 = new Label();
            txtadmision = new TextBox();
            txtname = new TextBox();
            txtNic = new TextBox();
            txtTele = new TextBox();
            txtid = new TextBox();
            txtPer = new TextBox();
            txtlastname = new TextBox();
            txtBirthCertificate = new TextBox();
            rdbFemale = new RadioButton();
            rdbmale = new RadioButton();
            dateTimePicker1 = new DateTimePicker();
            dateTimePicker2 = new DateTimePicker();
            btnSave = new Button();
            btnback = new Button();
            btnclear = new Button();
            txtfamily = new TextBox();
            cmbgrade = new ComboBox();
            cmbhouse = new ComboBox();
            cmbmedium = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F);
            label1.Location = new Point(12, 39);
            label1.Name = "label1";
            label1.Size = new Size(31, 30);
            label1.TabIndex = 33;
            label1.Text = "Id";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15.75F);
            label2.Location = new Point(12, 84);
            label2.Name = "label2";
            label2.Size = new Size(113, 30);
            label2.TabIndex = 32;
            label2.Text = "First Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15.75F);
            label3.Location = new Point(368, 84);
            label3.Name = "label3";
            label3.Size = new Size(112, 30);
            label3.TabIndex = 31;
            label3.Text = "Last Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15.75F);
            label4.Location = new Point(368, 41);
            label4.Name = "label4";
            label4.Size = new Size(191, 30);
            label4.TabIndex = 30;
            label4.Text = "Admission Number";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 15.75F);
            label5.Location = new Point(12, 132);
            label5.Name = "label5";
            label5.Size = new Size(80, 30);
            label5.TabIndex = 29;
            label5.Text = "Gender";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 15.75F);
            label6.Location = new Point(372, 132);
            label6.Name = "label6";
            label6.Size = new Size(131, 30);
            label6.TabIndex = 28;
            label6.Text = "Date of Birth";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 15.75F);
            label7.Location = new Point(12, 182);
            label7.Name = "label7";
            label7.Size = new Size(130, 30);
            label7.TabIndex = 27;
            label7.Text = "NIC Number";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 15.75F);
            label8.Location = new Point(372, 182);
            label8.Name = "label8";
            label8.Size = new Size(190, 30);
            label8.TabIndex = 26;
            label8.Text = "Birth Certificate No";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 15.75F);
            label9.Location = new Point(12, 229);
            label9.Name = "label9";
            label9.Size = new Size(131, 30);
            label9.TabIndex = 25;
            label9.Text = "Tele Number";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 15.75F);
            label10.Location = new Point(372, 229);
            label10.Name = "label10";
            label10.Size = new Size(96, 30);
            label10.TabIndex = 24;
            label10.Text = "House Id";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 15.75F);
            label11.Location = new Point(9, 308);
            label11.Name = "label11";
            label11.Size = new Size(184, 30);
            label11.TabIndex = 23;
            label11.Text = "Date of Admission";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 15.75F);
            label12.Location = new Point(12, 268);
            label12.Name = "label12";
            label12.Size = new Size(92, 30);
            label12.TabIndex = 22;
            label12.Text = "Grade Id";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 15.75F);
            label13.Location = new Point(385, 342);
            label13.Name = "label13";
            label13.Size = new Size(95, 30);
            label13.TabIndex = 21;
            label13.Text = "Family Id";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 15.75F);
            label14.Location = new Point(390, 289);
            label14.Name = "label14";
            label14.Size = new Size(90, 30);
            label14.TabIndex = 19;
            label14.Text = "Medium";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 15.75F);
            label15.Location = new Point(12, 368);
            label15.Name = "label15";
            label15.Size = new Size(122, 30);
            label15.TabIndex = 20;
            label15.Text = "Per Address";
            // 
            // txtadmision
            // 
            txtadmision.Location = new Point(568, 48);
            txtadmision.Name = "txtadmision";
            txtadmision.Size = new Size(116, 23);
            txtadmision.TabIndex = 18;
            // 
            // txtname
            // 
            txtname.Location = new Point(142, 93);
            txtname.Name = "txtname";
            txtname.Size = new Size(116, 23);
            txtname.TabIndex = 16;
            // 
            // txtNic
            // 
            txtNic.Location = new Point(142, 182);
            txtNic.Name = "txtNic";
            txtNic.Size = new Size(116, 23);
            txtNic.TabIndex = 15;
            // 
            // txtTele
            // 
            txtTele.Location = new Point(142, 229);
            txtTele.Name = "txtTele";
            txtTele.Size = new Size(116, 23);
            txtTele.TabIndex = 14;
            // 
            // txtid
            // 
            txtid.Location = new Point(142, 46);
            txtid.Name = "txtid";
            txtid.ReadOnly = true;
            txtid.Size = new Size(116, 23);
            txtid.TabIndex = 17;
            // 
            // txtPer
            // 
            txtPer.Location = new Point(155, 368);
            txtPer.Name = "txtPer";
            txtPer.Size = new Size(180, 23);
            txtPer.TabIndex = 8;
            // 
            // txtlastname
            // 
            txtlastname.Location = new Point(568, 86);
            txtlastname.Name = "txtlastname";
            txtlastname.Size = new Size(116, 23);
            txtlastname.TabIndex = 9;
            // 
            // txtBirthCertificate
            // 
            txtBirthCertificate.Location = new Point(618, 189);
            txtBirthCertificate.Name = "txtBirthCertificate";
            txtBirthCertificate.Size = new Size(116, 23);
            txtBirthCertificate.TabIndex = 0;
            // 
            // rdbFemale
            // 
            rdbFemale.AutoSize = true;
            rdbFemale.Location = new Point(244, 142);
            rdbFemale.Name = "rdbFemale";
            rdbFemale.Size = new Size(63, 19);
            rdbFemale.TabIndex = 7;
            rdbFemale.Text = "Female";
            rdbFemale.UseVisualStyleBackColor = true;
            // 
            // rdbmale
            // 
            rdbmale.AutoSize = true;
            rdbmale.Location = new Point(142, 143);
            rdbmale.Name = "rdbmale";
            rdbmale.Size = new Size(51, 19);
            rdbmale.TabIndex = 6;
            rdbmale.Text = "Male";
            rdbmale.UseVisualStyleBackColor = true;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(211, 315);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(116, 23);
            dateTimePicker1.TabIndex = 5;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Format = DateTimePickerFormat.Short;
            dateTimePicker2.Location = new Point(568, 139);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(116, 23);
            dateTimePicker2.TabIndex = 4;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(393, 404);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 30);
            btnSave.TabIndex = 3;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnback
            // 
            btnback.Location = new Point(586, 404);
            btnback.Name = "btnback";
            btnback.Size = new Size(75, 30);
            btnback.TabIndex = 2;
            btnback.Text = "Back";
            btnback.UseVisualStyleBackColor = true;
            btnback.Click += btnback_Click;
            // 
            // btnclear
            // 
            btnclear.Location = new Point(493, 404);
            btnclear.Name = "btnclear";
            btnclear.Size = new Size(75, 30);
            btnclear.TabIndex = 1;
            btnclear.Text = "Clear";
            btnclear.UseVisualStyleBackColor = true;
            btnclear.Click += btnclear_Click;
            // 
            // txtfamily
            // 
            txtfamily.Location = new Point(568, 342);
            txtfamily.Name = "txtfamily";
            txtfamily.Size = new Size(116, 23);
            txtfamily.TabIndex = 10;
            // 
            // cmbgrade
            // 
            cmbgrade.FormattingEnabled = true;
            cmbgrade.Location = new Point(142, 275);
            cmbgrade.Name = "cmbgrade";
            cmbgrade.Size = new Size(121, 23);
            cmbgrade.TabIndex = 34;
            // 
            // cmbhouse
            // 
            cmbhouse.FormattingEnabled = true;
            cmbhouse.Location = new Point(568, 229);
            cmbhouse.Name = "cmbhouse";
            cmbhouse.Size = new Size(121, 23);
            cmbhouse.TabIndex = 35;
            // 
            // cmbmedium
            // 
            cmbmedium.FormattingEnabled = true;
            cmbmedium.Location = new Point(568, 289);
            cmbmedium.Name = "cmbmedium";
            cmbmedium.Size = new Size(121, 23);
            cmbmedium.TabIndex = 36;
            // 
            // studentadd
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cmbmedium);
            Controls.Add(cmbhouse);
            Controls.Add(cmbgrade);
            Controls.Add(txtBirthCertificate);
            Controls.Add(btnclear);
            Controls.Add(btnback);
            Controls.Add(btnSave);
            Controls.Add(dateTimePicker2);
            Controls.Add(dateTimePicker1);
            Controls.Add(rdbmale);
            Controls.Add(rdbFemale);
            Controls.Add(txtPer);
            Controls.Add(txtlastname);
            Controls.Add(txtfamily);
            Controls.Add(txtTele);
            Controls.Add(txtNic);
            Controls.Add(txtname);
            Controls.Add(txtid);
            Controls.Add(txtadmision);
            Controls.Add(label14);
            Controls.Add(label15);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "studentadd";
            Text = "Student Add";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private Label label15;

        private TextBox txtadmision;
        private TextBox txtname;
        private TextBox txtNic;
        private TextBox txtTele;
        private TextBox txtid;
        private TextBox txtPer;
        private TextBox txtlastname;
        private TextBox txtBirthCertificate;

        private RadioButton rdbFemale;
        private RadioButton rdbmale;

        private DateTimePicker dateTimePicker1;
        private DateTimePicker dateTimePicker2;

        private Button btnSave;
        private Button btnback;
        private Button btnclear;
        private TextBox txtfamily;
        private ComboBox cmbgrade;
        private ComboBox cmbhouse;
        private ComboBox cmbmedium;
    }
}
