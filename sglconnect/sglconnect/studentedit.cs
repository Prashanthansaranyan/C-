using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace sglconnect
{
    public partial class studentedit : Form
    {
        int studentId;

        string connectionString =
            "server=localhost;user id=root;password=;database=school;port=3306";


        public studentedit(int id)
        {
            InitializeComponent();

            studentId = id;

            LoadComboBoxes();
            LoadStudentDetails();
        }
        private void LoadStudentDetails()
        {
            using (MySqlConnection conn =
                new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT * FROM students WHERE id = @id";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@id", studentId);

                MySqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txtid.Text = dr["id"].ToString();

                    txtadmision.Text = dr["admission_number"].ToString();

                    txtname.Text = dr["first_name"].ToString();

                    txtlastname.Text = dr["last_name"].ToString();

                    txtTele.Text = dr["tele_number"].ToString();

                    txtNic.Text = dr["nic_number"].ToString();

                    cmbmedium.Text = dr["medium"].ToString();

                    cmbper.Text = dr["per_address"].ToString();

                    rdbmale.Checked = dr["gender"].ToString() == "Male";

                    rdbFemale.Checked = dr["gender"].ToString() == "Female";

                    dateTimePicker1.Value =
                        Convert.ToDateTime(dr["date_of_birth"]);

                    dateTimePicker2.Value =
                        Convert.ToDateTime(dr["date_of_admission"]);

                    cmbgrade.SelectedValue = dr["grade_id"];

                    cmbHouse.SelectedValue = dr["house_id"];

                    cmbfamily.SelectedValue = dr["family_id"];
                }

                dr.Close();
            }
        }
        private void LoadComboBoxes()
        {
            using (MySqlConnection conn =
                new MySqlConnection(connectionString))
            {
                conn.Open();

                // Grade
                MySqlDataAdapter da1 =
                    new MySqlDataAdapter("SELECT * FROM grades", conn);

                DataTable dt1 = new DataTable();
                da1.Fill(dt1);

                cmbgrade.DataSource = dt1;
                cmbgrade.DisplayMember = "grade_name";
                cmbgrade.ValueMember = "id";

                // House
                MySqlDataAdapter da2 =
                    new MySqlDataAdapter("SELECT * FROM houses", conn);

                DataTable dt2 = new DataTable();
                da2.Fill(dt2);

                cmbHouse.DataSource = dt2;
                cmbHouse.DisplayMember = "house_name";
                cmbHouse.ValueMember = "id";

                // Family
                MySqlDataAdapter da3 =
                    new MySqlDataAdapter("SELECT * FROM families", conn);

                DataTable dt3 = new DataTable();
                da3.Fill(dt3);

                cmbfamily.DataSource = dt3;
                cmbfamily.DisplayMember = "id";
                cmbfamily.ValueMember = "id";
            }
        }

        //private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        //{
        //    if (e.RowIndex < 0)
        //        return;

        //    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

        //    txtid.Text = row.Cells["id"].Value?.ToString();
        //    txtadmision.Text = row.Cells["admission_number"].Value?.ToString();
        //    txtname.Text = row.Cells["first_name"].Value?.ToString();
        //    txtlastname.Text = row.Cells["last_name"].Value?.ToString();
        //    txtTele.Text = row.Cells["tele_number"].Value?.ToString();
        //    txtNic.Text = row.Cells["nic_number"].Value?.ToString();

        //    cmbmedium.Text = row.Cells["medium"].Value?.ToString();
        //    cmbper.Text = row.Cells["per_address"].Value?.ToString();

        //    rdbmale.Checked = row.Cells["gender"].Value?.ToString() == "Male";
        //    rdbFemale.Checked = !rdbmale.Checked;

        //    dateTimePicker1.Value = Convert.ToDateTime(row.Cells["date_of_birth"].Value);
        //    dateTimePicker2.Value = Convert.ToDateTime(row.Cells["date_of_admission"].Value);
        //}
        private void LoadStudents()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT * FROM students";

                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                // dataGridView1.DataSource = dt;
            }
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            //if (dataGridView1.CurrentRow == null)
            //{
            //    MessageBox.Show("Please select a student!");
            //    return;
            //}

            //int id = Convert.ToInt32(
            //    dataGridView1.CurrentRow.Cells["id"].Value
            //);

            studentedit st1 = new studentedit(studentId);

            st1.ShowDialog();

            LoadStudents();
        }

        private void btnupdate_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtadmision.Text) ||
     string.IsNullOrWhiteSpace(txtname.Text))
            {
                MessageBox.Show("Admission Number and First Name are required!");
                return;
            }

            if (!rdbmale.Checked && !rdbFemale.Checked)
            {
                MessageBox.Show("Please select Gender!");
                return;
            }

            if (cmbgrade.SelectedValue == null ||
                cmbHouse.SelectedValue == null ||
                cmbfamily.SelectedValue == null)
            {
                MessageBox.Show("Please select Grade, House and Family!");
                return;
            }

            string gender = rdbmale.Checked ? "Male" : "Female";

            try
            {
                using (MySqlConnection conn =
                    new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                UPDATE students SET
                    admission_number = @admission,
                    first_name = @firstname,
                    last_name = @lastname,
                    gender = @gender,
                    date_of_birth = @dob,
                    nic_number = @nic,
                    tele_number = @tele,
                    house_id = @house,
                    grade_id = @grade,
                    medium = @medium,
                    date_of_admission = @doa,
                    per_address = @address,
                    family_id = @family
                WHERE id = @id";

                    using (MySqlCommand cmd =
                        new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@admission", txtadmision.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@firstname", txtname.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@lastname", txtlastname.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@gender", gender);

                        cmd.Parameters.AddWithValue(
                            "@dob", dateTimePicker1.Value.Date);

                        cmd.Parameters.AddWithValue(
                            "@nic", txtNic.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@tele", txtTele.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@house", Convert.ToInt32(cmbHouse.SelectedValue));

                        cmd.Parameters.AddWithValue(
                            "@grade", Convert.ToInt32(cmbgrade.SelectedValue));

                        cmd.Parameters.AddWithValue(
                            "@medium", cmbmedium.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@doa", dateTimePicker2.Value.Date);

                        cmd.Parameters.AddWithValue(
                            "@address", cmbper.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@family", Convert.ToInt32(cmbfamily.SelectedValue));

                        cmd.Parameters.AddWithValue("@id", studentId);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show(
                                "Student Updated Successfully!",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("No changes were saved.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update Error: " + ex.Message);
            }

        }
    }
}
