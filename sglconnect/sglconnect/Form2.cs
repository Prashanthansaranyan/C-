using MySql.Data.MySqlClient;
using Org.BouncyCastle.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


namespace sglconnect
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();

            btnConnect.Click += btnConnect_Click;
        }

        private void LoadGrade()
        {
            try
            {
                string connectionString =
                    "Server=localhost;Database=school;Uid=root;Pwd=;";

                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();

                    string query = "SELECT * FROM grades";

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();

                        adapter.Fill(dt);

                        dataGridView1.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadGrade();
        }
        private void txtcolour_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            MySqlConnection conn = new MySqlConnection("server=localhost;user id=root;password=;database=school;port=3306");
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            MySqlConnection conn = new MySqlConnection("server=localhost;user=root;password=;database=school;port=3306");
            try
            {
                conn.Open();

                MySqlCommand cmd = new MySqlCommand($"INSERT INTO `subjects`( `subject_name`, `subject_index`, `subject_order`, `subject_number`, `colour`)VALUES('{txtSubjectname.Text}','{txtSubjectindex.Text}',{txtSubjectOrder.Text},{txtNumber.Text},'{btnColour.BackColor.ToArgb().ToString("X")}')", conn);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Subject added successfully!");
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

        private void txtSubjectname_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void SubjectNumber_Click(object sender, EventArgs e)
        {

        }

        private void txtSubjectindex_TextChanged(object sender, EventArgs e)
        {

        }
        private void txtSubjectOrder_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void btnColour_Click(object sender, EventArgs e)
        {
            using (ColorDialog colorDialog = new ColorDialog())
            {
                colorDialog.AllowFullOpen = true;
                colorDialog.FullOpen = true;

                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    btnColour.BackColor = colorDialog.Color;
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }



        private void btnUpdate_Click(object sender, EventArgs e)
        {

            MySqlConnection conn = new MySqlConnection("server=localhost;user=root;password=;database=school;port=3306");
            try
            {
                conn.Open();

                MySqlCommand cmd = new MySqlCommand($"UPDATE`subjects` SET `id` = {txtSubjectid.Text},`subject_name` = '{txtSubjectname.Text}', `subject_index` = '{txtSubjectindex.Text}',`subject_order` = {txtSubjectOrder.Text},`subject_number` = {txtNumber.Text},  `colour` = '{btnColour.BackColor.ToArgb().ToString("X")}'WHERE `id` = {txtSubjectid.Text}", conn);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Subject updated successfully!");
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


        private void butDelete_Click(object sender, EventArgs e)
        {
            string connString = "server=localhost;user=root;password=;database=school;port=3306";

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    DialogResult confirm = MessageBox.Show(
                        "Are you sure you want to delete this subject?",
                        "Confirm Delete",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (confirm == DialogResult.Yes)
                    {
                        string query = "DELETE FROM subjects WHERE id = @id";

                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id",
                                Convert.ToInt32(txtSubjectid.Text));

                            int result = cmd.ExecuteNonQuery();

                            if (result > 0)
                            {
                                MessageBox.Show("Subject deleted successfully!");

                                txtSubjectid.Clear();
                                txtSubjectname.Clear();
                                txtSubjectindex.Clear();
                                txtSubjectOrder.Clear();
                                txtNumber.Clear();
                            }
                            else
                            {
                                MessageBox.Show("Subject ID not found!");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string connectionString =
                    "Server=localhost;Database=school;Uid=root;Pwd=;";

                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();

                    string query = "SELECT * FROM subjects";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, con);

                    DataTable dt = new DataTable();

                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;

                    MessageBox.Show("Grade Data Loaded Successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
