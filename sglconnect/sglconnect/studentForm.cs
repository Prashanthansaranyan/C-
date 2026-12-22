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
    public partial class studentForm : Form
    {
        private readonly string connectionString =
            "Server=localhost;Database=school;Uid=root;Pwd=;Port=3306;";
        public studentForm()
        {
            InitializeComponent();

        }

        private void studentForm_Load(object sender, EventArgs e)
        {

        }
        private void LoadStudents()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(
                    "Server=localhost;Database=school;Uid=root;Pwd=;Port=3306;"))
                {
                    conn.Open();

                    string query = "SELECT * FROM students";

                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load Error: " + ex.Message);
            }
        }

        private void btnGet_Click(object sender, EventArgs e)
        {
            //     string connectionString =
            //"server=localhost;user id=root;password=;database=school;port=3306";

            try
            {
                using (MySqlConnection conn =
                    new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "SELECT * FROM students";

                    using (MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();

                        adapter.Fill(dt);

                        dataGridView1.DataSource = dt;

                        MessageBox.Show(
                            "Student Data Loaded Successfully!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            MySqlConnection conn = new MySqlConnection("Server=localhost;User=root;Database=school;Port=3306;Password=;");

            try
            {
                conn.Open();

                MessageBox.Show("connection successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
                { }
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {

            studentadd st = new studentadd();
            st.Show();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a student!");
                return;
            }

            int studentId = Convert.ToInt32(
                dataGridView1.CurrentRow.Cells["id"].Value
            );

            studentedit st1 = new studentedit(studentId);

            st1.ShowDialog();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Check student selection
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a student!");
                return;
            }

            // Get selected student ID
            int studentId = Convert.ToInt32(
                dataGridView1.CurrentRow.Cells["id"].Value
            );

            // Confirmation
            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this student?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm == DialogResult.No)
            {
                return;
            }

            string connectionString =
                "Server=localhost;Database=school;Uid=root;Pwd=;Port=3306;";

            try
            {
                using (MySqlConnection conn =
                    new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query =
                        "DELETE FROM students WHERE id = @id";

                    using (MySqlCommand cmd =
                        new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", studentId);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show(
                                "Student Deleted Successfully!",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );

                            // Refresh DataGridView
                            LoadStudents();
                        }
                        else
                        {
                            MessageBox.Show("Student not found!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Delete Error: " + ex.Message
                );
            }
        }

    }
}
