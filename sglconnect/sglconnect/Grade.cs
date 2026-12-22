
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace sglconnect
{
    public partial class Grade : Form
    {
        string connectionString =
            "Server=localhost;Database=school;Uid=root;Pwd=;Port=3306;";

        public Grade()
        {
            InitializeComponent();
        }

        // CONNECT BUTTON
        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection con =
                    new MySqlConnection(connectionString))
                {
                    con.Open();

                    MessageBox.Show("Database Connected Successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection Error: " + ex.Message);
            }
            finally
            {
                // Connection will be closed automatically due to the using statement
            }
        }

        // DATA SHOW BUTTON
        private void btnDataShow_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection con =
                    new MySqlConnection(connectionString))
                {
                    con.Open();

                    string query = "SELECT * FROM grades";

                    MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, con);

                    DataTable dt = new DataTable();

                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;

                    MessageBox.Show("Grade Data Loaded Successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // ADD BUTTON
        private void btnAdd_Click(object sender, EventArgs e)
        {
            GradeAdd gradeAddForm = new GradeAdd();
            gradeAddForm.ShowDialog();

            // Refresh data after closing Add Form
            LoadGradeData();
        }

        // LOAD GRADE DATA
        private void LoadGradeData()
        {
            try
            {
                using (MySqlConnection con =
                    new MySqlConnection(connectionString))
                {
                    con.Open();

                    string query = "SELECT * FROM grades";

                    MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, con);

                    DataTable dt = new DataTable();

                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
