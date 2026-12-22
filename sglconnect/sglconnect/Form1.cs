using MySql.Data.MySqlClient;
using Mysqlx.Crud;
namespace sglconnect
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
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

        private void butsave_Click(object sender, EventArgs e)
        {
            MySqlConnection conn = new MySqlConnection("server=localhost;user=root;password=;database=school;port=3306");
            try
            {
                conn.Open();
               // MySqlCommand cmd = new MySqlCommand("INSERT INTO grades (grade_name,grade_group,grade_order,colour) VALUES('" + txtGradename.Text + "','" + txtGradegroup.Text + "'," + txtgradeorder.Text + ",'" + txtcolour.Text + "')", conn);
                MySqlCommand cmd = new MySqlCommand($"INSERT INTO grades (grade_name,grade_group,grade_order,colour) VALUES('{txtGradename.Text}','{txtGradegroup.Text}',{txtgradeorder.Text},'{txtcolour.Text}')", conn);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Grade added successfully!");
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

        private void txtGradename_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtGradegroup_TextChanged(object sender, EventArgs e)
        {

        }
    }

}