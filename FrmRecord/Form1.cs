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

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DisplayToList();
            FrmRegistration registrationForm = new FrmRegistration();
            registrationForm.Show();
            this.Hide();
        }
        private void DisplayToList()
        {
            openFileDialog1.InitialDirectory = @"C:";
            openFileDialog1.Title = "Browse Text Files";
            openFileDialog1.DefaultExt = "txt";
            openFileDialog1.Filter = "Text files (.txt)|.txt|All files (.)|.";
            openFileDialog1.ShowDialog();

            string path = openFileDialog1.FileName;

            using (StreamReader streamReader = File.OpenText(path))
            {
                string getText = "";
                while ((getText = streamReader.ReadLine()) != null)
                {
                    Console.WriteLine(getText);
                    lvShowText.Items.Add(getText);
                }
            }

           
        }
    }
}
