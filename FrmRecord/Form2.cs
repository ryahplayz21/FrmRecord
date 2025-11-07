using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FrmRecord
{
    public partial class FrmRegistration : Form
    {
        public FrmRegistration()
        {
            InitializeComponent();
            cboProgram.Items.AddRange(new string[] { "BSIT", "BSCS", "BSBA", "BSHM" });
            cboGender.Items.AddRange(new string[] { "Male", "Female", "Prefer not to say" });
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string filePath = @"C:\StudentRecords.txt"; // You can change this path

            using (StreamWriter writer = new StreamWriter(filePath, true))
            {
                writer.WriteLine("Student No.: " + txtStudentNo.Text);
                writer.WriteLine("Last Name: " + txtLastName.Text);
                writer.WriteLine("First Name: " + txtFirstName.Text);
                writer.WriteLine("M.I.: " + txtMI.Text);
                writer.WriteLine("Program: " + cboProgram.Text);
                writer.WriteLine("Age: " + txtAge.Text);
                writer.WriteLine("Gender: " + cboGender.Text);
                writer.WriteLine("Birthday: " + dtBirthday.Value.ToShortDateString());
                writer.WriteLine("Contact No.: " + txtContactNo.Text);
                writer.WriteLine("------------------------------");
            }

            MessageBox.Show("Registration Saved Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Clear all inputs after saving
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox)
                    ctrl.Text = "";
                if (ctrl is ComboBox combo)
                    combo.SelectedIndex = -1;
            }
        }

        private void btnRecord_Click(object sender, EventArgs e)
        {
            FrmStudentRecord recordForm = new FrmStudentRecord();
            recordForm.Show();
            this.Hide();
        }
    }
}
