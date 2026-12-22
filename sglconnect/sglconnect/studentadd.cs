
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace sglconnect
{
    public partial class studentadd : Form
    {
        private readonly string connectionString =
            "Server=localhost;Database=school;Uid=root;Pwd=;Port=3306;";

        public studentadd()
        {
            InitializeComponent();

            txtid.ReadOnly = true;

            dateTimePicker1.Value = DateTime.Today;
            dateTimePicker2.Value = DateTime.Today;

            // Load ComboBoxes
            LoadGrade();
            LoadHouse();
            LoadMedium();
        }

        // ==============================
        // LOAD GRADE COMBOBOX
        // ==============================
        private void LoadGrade()
        {
            try
            {
                using (MySqlConnection conn =
                    new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query =
                        "SELECT id, grade_name FROM grades ORDER BY id";

                    using (MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        cmbgrade.DataSource = dt;
                        cmbgrade.DisplayMember = "grade_name";
                        cmbgrade.ValueMember = "id";
                        cmbgrade.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Grade Load Error: " + ex.Message);
            }
        }

        // ==============================
        // LOAD HOUSE COMBOBOX
        // ==============================
        private void LoadHouse()
        {
            try
            {
                using (MySqlConnection conn =
                    new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query =
                        "SELECT id, house_name FROM houses ORDER BY id";

                    using (MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        cmbhouse.DataSource = dt;
                        cmbhouse.DisplayMember = "house_name";
                        cmbhouse.ValueMember = "id";
                        cmbhouse.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("House Load Error: " + ex.Message);
            }
        }

        // ==============================
        // LOAD MEDIUM COMBOBOX
        // ==============================
        private void LoadMedium()
        {
            cmbmedium.Items.Clear();

            cmbmedium.Items.Add("Tamil");
            cmbmedium.Items.Add("English");
            cmbmedium.Items.Add("Sinhala");

            cmbmedium.SelectedIndex = -1;
        }

        // ==============================
        // SAVE STUDENT
        // ==============================
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtadmision.Text) ||
                string.IsNullOrWhiteSpace(txtname.Text))
            {
                MessageBox.Show(
                    "Admission Number and First Name are required!");
                return;
            }

            if (!rdbmale.Checked && !rdbFemale.Checked)
            {
                MessageBox.Show("Please select Gender!");
                return;
            }

            if (cmbhouse.SelectedValue == null ||
                cmbgrade.SelectedValue == null ||
                cmbmedium.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select House, Grade and Medium!");
                return;
            }

            if (!int.TryParse(txtfamily.Text.Trim(), out int familyId))
            {
                MessageBox.Show("Enter valid Family ID!");
                return;
            }

            int houseId = Convert.ToInt32(cmbhouse.SelectedValue);
            int gradeId = Convert.ToInt32(cmbgrade.SelectedValue);

            string gender =
                rdbmale.Checked ? "Male" : "Female";

            try
            {
                using (MySqlConnection conn =
                    new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                    INSERT INTO students
                    (
                        admission_number,
                        first_name,
                        last_name,
                        gender,
                        date_of_birth,
                        nic_number,
                        birth_certificate_number,
                        tele_number,
                        house_id,
                        grade_id,
                        medium,
                        date_of_admission,
                        per_address,
                        family_id
                    )
                    VALUES
                    (
                        @admission,
                        @firstname,
                        @lastname,
                        @gender,
                        @dob,
                        @nic,
                        @birthcertificate,
                        @tele,
                        @house,
                        @grade,
                        @medium,
                        @doa,
                        @address,
                        @family
                    )";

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
                            "@dob", dateTimePicker2.Value.Date);

                        cmd.Parameters.AddWithValue(
                            "@nic", txtNic.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@birthcertificate",
                            txtBirthCertificate.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@tele", txtTele.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@house", houseId);

                        cmd.Parameters.AddWithValue(
                            "@grade", gradeId);

                        cmd.Parameters.AddWithValue(
                            "@medium", cmbmedium.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@doa", dateTimePicker1.Value.Date);

                        cmd.Parameters.AddWithValue(
                            "@address", txtPer.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@family", familyId);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show(
                                "Student Saved Successfully!",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            ClearForm();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Insert Error: " + ex.Message);
            }
        }

        // ==============================
        // CLEAR FORM
        // ==============================
        private void btnclear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtid.Clear();
            txtadmision.Clear();
            txtname.Clear();
            txtlastname.Clear();
            txtNic.Clear();
            txtBirthCertificate.Clear();
            txtTele.Clear();
            txtPer.Clear();
            txtfamily.Clear();

            cmbgrade.SelectedIndex = -1;
            cmbhouse.SelectedIndex = -1;
            cmbmedium.SelectedIndex = -1;

            rdbmale.Checked = false;
            rdbFemale.Checked = false;

            dateTimePicker1.Value = DateTime.Today;
            dateTimePicker2.Value = DateTime.Today;

            txtadmision.Focus();
        }

      
        private void btnback_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
