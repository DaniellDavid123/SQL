using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SQL
{
    public partial class FrmClubRegistration : Form
    {
        private ClubRegistrationQuery clubQuery;

        public FrmClubRegistration()
        {
            InitializeComponent();
            clubQuery = new ClubRegistrationQuery();
        }

        private void RefreshListOfClubMembers()
        {
            clubQuery.DisplayList();
            dgvClubMembers.DataSource = clubQuery.bindingSource;
        }

        private void LoadData()
        {
            RefreshListOfClubMembers();
        }

        private void FrmClubRegistration_Load(object sender, EventArgs e)
        {
            RefreshListOfClubMembers();
            dgvClubMembers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClubMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
        
        

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentId.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtAge.Text) ||
                string.IsNullOrWhiteSpace(cboGender.Text) ||
                string.IsNullOrWhiteSpace(cboProgram.Text))
            {
                MessageBox.Show("Please fill in all required fields.");
                return; 
            }

            
            long studentId;
            if (!long.TryParse(txtStudentId.Text, out studentId))
            {
                MessageBox.Show("Student ID must be a valid number (no letters allowed).");
                return; 
            }

            
            int age;
            if (!int.TryParse(txtAge.Text, out age))
            {
                MessageBox.Show("Age must be a valid number.");
                return; 
            }

            
            bool success = clubQuery.RegisterStudent(
                0,
                studentId,
                txtFirstName.Text,
                txtMiddleName.Text,
                txtLastName.Text,
                age,
                cboGender.Text,
                cboProgram.Text
            );

            if (success)
            {
                MessageBox.Show("Registered Successfully!");
                RefreshListOfClubMembers(); 
                ClearInputs(); 
            }
            else
            {
                MessageBox.Show("Registration Failed.");
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dgvClubMembers.CurrentRow != null)
            {
                FrmUpdateMember updateForm = new FrmUpdateMember();
                updateForm.ShowDialog();
                RefreshListOfClubMembers();
            }
            else
            {
                MessageBox.Show("Please select a student to update.");
            }

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshListOfClubMembers();
        }

        private void dgvClubMembers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = dgvClubMembers.SelectedRows[0].Index;

            long id = Convert.ToInt64(dgvClubMembers.Rows[index].Cells["StudentId"].Value);
            string fname = dgvClubMembers.Rows[index].Cells["FirstName"].Value.ToString();
            string mname = dgvClubMembers.Rows[index].Cells["MiddleName"].Value.ToString();
            string lname = dgvClubMembers.Rows[index].Cells["LastName"].Value.ToString();
            int age = Convert.ToInt32(dgvClubMembers.Rows[index].Cells["Age"].Value);
            string gender = dgvClubMembers.Rows[index].Cells["Gender"].Value.ToString();
            string program = dgvClubMembers.Rows[index].Cells["Program"].Value.ToString();
        }

        private void ClearInputs()
        {
            txtStudentId.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtLastName.Clear();
            txtAge.Clear();
            cboGender.SelectedIndex = -1;
            cboProgram.SelectedIndex = -1;
        }

        private void ClearInput_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {

        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            txtStudentId.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtLastName.Clear();
            txtAge.Clear();
            cboGender.SelectedIndex = -1;
            cboProgram.SelectedIndex = -1;
        }

        private void dgvClubMembers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                long id = Convert.ToInt64(dgvClubMembers.Rows[e.RowIndex].Cells["StudentId"].Value);

                FrmUpdateMember updateForm = new FrmUpdateMember();
                updateForm.SelectedStudentId = id; // pass selected ID to prefill
                updateForm.ShowDialog();

                RefreshListOfClubMembers();
            }
        }

        

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvClubMembers.CurrentRow != null)
            {
                DataGridViewRow row = dgvClubMembers.CurrentRow;
                // Use the column name as it appears in your DataGridView
                long studentId = Convert.ToInt64(row.Cells["StudentId"].Value);

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to remove this student?",
                    "Confirm Remove",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    bool success = clubQuery.DeleteStudent(studentId);
                    if (success)
                    {
                        MessageBox.Show("Student removed successfully!");
                        RefreshListOfClubMembers();
                    }
                    else
                    {
                        MessageBox.Show("Failed to remove the student.");
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a student to remove.");
            }
        }
    }

}
