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
    public partial class GradeAdd : Form
    {
        string connectionString ="server=localhost;database=school;uid=root;pwd=;";
        public GradeAdd()
        {
            InitializeComponent();
        }
        private void btnColour_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();

            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                btnColour.BackColor = colorDialog.Color;
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtgroup.Text) ||
                string.IsNullOrWhiteSpace(txtOrder.Text) ||
                string.IsNullOrWhiteSpace(txtname.Text))
            {
                MessageBox.Show("Please fill all fields!");
                return;
            }

            string query = @"INSERT INTO grades
                    (grade_group, grade_order, grade_name, colour)
                    VALUES
                    (@group, @order, @name, @colour)";

            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                try
                {
                    con.Open();

                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@group", txtgroup.Text);
                        cmd.Parameters.AddWithValue("@order", Convert.ToInt32(txtOrder.Text));
                        cmd.Parameters.AddWithValue("@name", txtname.Text);

                        string colour = ColorTranslator.ToHtml(btnColour.BackColor);
                        cmd.Parameters.AddWithValue("@colour", colour);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Grade Saved Successfully!");

                        txtgroup.Clear();
                        txtOrder.Clear();
                        txtname.Clear();
                        btnColour.BackColor = Color.White;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
