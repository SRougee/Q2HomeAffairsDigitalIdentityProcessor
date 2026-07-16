using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        private CitizenProfile currentProfile;

        public Form1()
        {
            InitializeComponent();
            cboCitizenship.Items.Add("Citizen");
            cboCitizenship.Items.Add("Permanent Resident");
            cboCitizenship.Items.Add("Visitor");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string id = txtID.Text.Trim();
            string citizenship = cboCitizenship.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(id) || citizenship == null)
            {
                lblValidationResult.Text = "Please fill in all fields before validating.";
                return;
            }

            currentProfile = new CitizenProfile(name, id, citizenship);
            lblValidationResult.Text = currentProfile.ValidateID();
        }

        private void button2_Click(object sender, EventArgs e)
        {
             if (currentProfile == null)
            {
                txtResults.Text = "Please validate the ID before generating a profile.";
                return;
            }

            string validationResult = currentProfile.ValidateID();

            txtResults.Text =
                "==== DIGITAL CITIZEN SUMMARY ====" + Environment.NewLine +
                $"Name: {currentProfile.FullName}" + Environment.NewLine +
                $"ID Number: {currentProfile.IDNumber}" + Environment.NewLine +
                $"Age: {currentProfile.Age}" + Environment.NewLine +
                $"Citizenship: {currentProfile.CitizenshipStatus}" + Environment.NewLine +
                $"Validation: {validationResult}" + Environment.NewLine +
                "Processed at: Home Affairs Digital Desk" + Environment.NewLine +
                $"Timestamp: {DateTime.Now}";
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
