using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentRegistrationForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void cmbCountry_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            ////Collecting Input Values
            //String name = txtName.Text;
            //String email = txtEmail.Text;
            //String password = txtPassword.Text;
            //String gender = rdoMale.Checked ? "Male" : rdoFemale.Checked ? "Female" : "Other";
            //string birthdate = dtpBirthdate.Value.ToShortDateString();
            //string country = cmbCountry.SelectedItem?.ToString() ?? "Not Selected";
            //string color = lblSelectedColor.Text.Replace("Selected Color: ", ""); //Extracting selected Color

            ////Display result
            //lblResult.Text = $"Name: {name}\nEmail: {email}\nGender: {gender}\nBirthdate: {birthdate}\nCountry: {country}\nFavorate Color: {color}";

            //Validate Name
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            //Validate Email(Basic Email Format Check)
            if (!Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Enter a valid email address!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;

            }
            //if (!Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            //{
            //    MessageBox.Show("Enter a valid email address!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    txtEmail.Focus();
            //    return;
            //}


            //Validate Password (Min 6 characters)
            if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }
            
            //Validate Gender Selection
            if(!rdoMale.Checked && !rdoFemale.Checked && !rdoOther.Checked)
            {
                MessageBox.Show("Please Select a gender!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                grpGender.Focus();
                return;
            }

            //Validate Country Selection
            if(cmbCountry.SelectedItem == null)
            {
                MessageBox.Show("Please select a country!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCountry.Focus();
                return;
            }

            //Validate Favorate Color
            if(lblSelectedColor.Text=="No Color Selected")
            {
                MessageBox.Show("Please select your favorate color!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnPickColor.Focus();
                return;
            }

            //All validation passed => Proceed with displaying data
            //Collecting Input Values
            String name = txtName.Text;
            String email = txtEmail.Text;
            String password = txtPassword.Text;
            String gender = rdoMale.Checked ? "Male" : rdoFemale.Checked ? "Female" : "Other";
            string birthdate = dtpBirthdate.Value.ToShortDateString();
            string country = cmbCountry.SelectedItem?.ToString() ?? "Not Selected";
            string color = lblSelectedColor.Text.Replace("Selected Color: ", ""); //Extracting selected Color

            //Display result
            lblResult.Text = $"Name: {name}\nEmail: {email}\nGender: {gender}\nBirthdate: {birthdate}\nCountry: {country}\nFavorate Color: {color}";

        }

        private void btnPickColor_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            if(colorDialog.ShowDialog() == DialogResult.OK)
            {
                lblSelectedColor.Text = $"Selected Color: {colorDialog.Color.Name}";
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            //Clear text fields
            txtName.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";

            //Unchecked Radio Buttons
            rdoMale.Checked = false;    
            rdoFemale.Checked = false;  
            rdoOther.Checked = false;

            //Reset dropdown list selection
            cmbCountry.SelectedIndex = -1;

            //Reset Date Picker To Current Date
            dtpBirthdate.Value = DateTime.Now;

            //Reset Favorate Color Label
            lblSelectedColor.Text = "No Selected Color";

            //Clear Result Lable
            lblResult.Text = "";

            //Clear student picture
            picStudent.Image = null;

            //Set Focus back to the first input field
            txtName.Focus();

        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            //Create an Open File Dialog
            OpenFileDialog openFileDialog = new OpenFileDialog();

            //Set File Filters(allow only image files)
            openFileDialog.Filter = "image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            if(openFileDialog.ShowDialog() == DialogResult.OK)
            {
                //Display selected image in Picture Box
                picStudent.Image = Image.FromFile(openFileDialog.FileName);

            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Please fill in at least Name and Email before saving!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string data = $"{txtName.Text}\n{txtEmail.Text}\n{txtPassword.Text}\n" +
                $"{(rdoMale.Checked ? "Male" : rdoFemale.Checked ? "Female" : "Other")}\n" +
                $"{dtpBirthdate.Value.ToString()}\n" +
                $"{cmbCountry.SelectedItem?.ToString()}\n" +
                $"{lblSelectedColor.Text.Replace("Selected Color: ", "")}\n" +
                $"{(picStudent.Image != null ? "student_picture.jpg" : "NoImage")}\n";
            File.WriteAllText("student_data.txt", data);
            if(picStudent.Image != null)
            {
                picStudent.Image.Save("student_picture.jpg");

            }
            MessageBox.Show("Data Saved Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (!File.Exists("student_data.txt"))
            {
                MessageBox.Show("No Saved Data Found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string[] lines = File.ReadAllLines("student_data.txt");
            if (lines.Length < 8)
            {
                MessageBox.Show("Saved data is incompleted or corrupted!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; 
            }
            txtName.Text = lines[0];
            txtEmail.Text = lines[1];
            txtPassword.Text = lines[2];

            if (lines[3] == "Male") rdoMale.Checked = true;
            else if (lines[3] == "Female") rdoFemale.Checked = true;
            else rdoOther.Checked = true;

            dtpBirthdate.Value=DateTime.Parse(lines[4]);
            cmbCountry.SelectedItem=lines[5];
            lblSelectedColor.Text = "Selected Color: " + lines[6];

            if (File.Exists("student_picture.jpg") && lines[7] == "student_picture.jpg")
            {
                picStudent.Image = Image.FromFile("student_picture.jpg");
            }
            else
            {
                picStudent.Image = null;
            }
            MessageBox.Show("Data loaded successfully!","Success",MessageBoxButtons.OK,MessageBoxIcon.Information);

        }
    }
}
