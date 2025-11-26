using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SQL;

namespace SQL
{
    public partial class FrmUpdateMember : Form
    {
        private ClubRegistrationQuery clubQuery;

        public FrmUpdateMember()
        {
            InitializeComponent();
            clubQuery = new ClubRegistrationQuery();
        }
        public long SelectedStudentId { get; set; }

        private void FrmUpdateMember_Load(object sender, EventArgs e)
        {

            cbStudentId.Items.Clear();

            
            DataTable dt = clubQuery.GetStudentList();

            
            cbStudentId.DataSource = dt;
            cbStudentId.DisplayMember = "StudentId";
            cbStudentId.ValueMember = "StudentId";

           
            cbStudentId.SelectedIndex = -1;

            

            
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (cbStudentId.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a Student ID first.");
                return;
            }

            // Convert properly from DataRowView or string
            long studentId;
            if (cbStudentId.SelectedItem is DataRowView drv)
                studentId = Convert.ToInt64(drv["StudentId"]);
            else
                studentId = Convert.ToInt64(cbStudentId.SelectedItem.ToString());

            bool success = clubQuery.UpdateStudent(
                studentId,
                txtFirstName.Text,
                txtMiddleName.Text,
                txtLastName.Text,
                Convert.ToInt32(txtAge.Text),
                cbGender.Text,
                cbProgram.Text
            );

            if (success)
            {
                MessageBox.Show("Student Updated Successfully!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Update Failed.");
            }
        }




        private void cbStudent_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbStudentId.SelectedIndex != -1 && cbStudentId.SelectedValue != null)
            {
                long id;
                if (long.TryParse(cbStudentId.SelectedValue.ToString(), out id))
                {
                    // FIXED: Method name changed from 'GetStudentByStudentId' to 'SearchStudent'
                    DataTable data = clubQuery.SearchStudent(id);

                    if (data != null && data.Rows.Count > 0)
                    {
                        DataRow row = data.Rows[0];
                        txtFirstName.Text = row["FirstName"].ToString();
                        txtMiddleName.Text = row["MiddleName"].ToString();
                        txtLastName.Text = row["LastName"].ToString();
                        txtAge.Text = row["Age"].ToString();

                        // FIXED: Variable names changed to match typical 'cbo' prefix
                        cbGender.Text = row["Gender"].ToString();
                        cbProgram.Text = row["Program"].ToString();
                    }
                }
            }
        }

        
        

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (cbStudentId.Text == "")
            {
                MessageBox.Show("Please select a Student ID first.");
                return;
            }

            // FIXED: Using 'cboStudentId' instead of 'cbStudentId'
            long studentId = Convert.ToInt64(cbStudentId.Text);

            bool success = clubQuery.UpdateStudent(
                studentId,
                txtFirstName.Text,
                txtMiddleName.Text,
                txtLastName.Text,
                Convert.ToInt32(txtAge.Text),
                cbGender.Text,
                cbProgram.Text
            );

            if (success)
            {
                MessageBox.Show("Student Updated Successfully!");
                this.DialogResult = DialogResult.OK; // Signal main form to refresh
                this.Close();
            }
            else
            {
                MessageBox.Show("Update Failed.");
            }
        }

        private void ClearFields()
        {
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtLastName.Clear();
            txtAge.Clear();
            cbGender.SelectedIndex = -1;
            cbProgram.SelectedIndex = -1;
        }
    }
}
