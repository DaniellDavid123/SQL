using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SQL;

namespace SQL
{
    public class ClubRegistrationQuery
    {
        private SqlConnection sqlConnect;
        private SqlCommand sqlCommand;
        private SqlDataAdapter sqlAdapter;
        private string connectionString;

        public DataTable dataTable;
        public BindingSource bindingSource;

        public ClubRegistrationQuery()
        {
            // UPDATE PATH IF NEEDED
            connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\ADMIN\source\repos\SQL\SQL\Database1.mdf;Integrated Security=True;Connect Timeout=30";

            sqlConnect = new SqlConnection(connectionString);
            dataTable = new DataTable();
            bindingSource = new BindingSource();
        }

        public bool DeleteStudent(long studentId)
        {
            try
            {
                using (SqlConnection sqlConnect = new SqlConnection(connectionString))
                {
                    sqlConnect.Open();
                    string query = "DELETE FROM ClubMembers WHERE StudentId = @StudentId";
                    using (SqlCommand cmd = new SqlCommand(query, sqlConnect))
                    {
                        cmd.Parameters.AddWithValue("@StudentId", studentId);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting student: " + ex.Message);
                return false;
            }
        }

        // 1. Display List
        public DataTable DisplayList()
        {
            string ViewClubMembers = "SELECT ID, StudentId, FirstName, MiddleName, LastName, Age, Gender, Program FROM ClubMembers";
            dataTable.Clear();
            try
            {
                sqlAdapter = new SqlDataAdapter(ViewClubMembers, sqlConnect);
                sqlAdapter.Fill(dataTable);
                bindingSource.DataSource = dataTable;
                return dataTable;
            }
            catch (Exception ex) { MessageBox.Show("Error Displaying List: " + ex.Message); return null; }
        }

        // 2. Register Student
        public bool RegisterStudent(int ID, long StudentID, string FirstName, string MiddleName, string LastName, int Age, string Gender, string Program)
        {
            using (sqlCommand = new SqlCommand("INSERT INTO ClubMembers (StudentId, FirstName, MiddleName, LastName, Age, Gender, Program) VALUES(@StudentID, @FirstName, @MiddleName, @LastName, @Age, @Gender, @Program)", sqlConnect))
            {
                sqlCommand.Parameters.AddWithValue("@StudentID", StudentID);
                sqlCommand.Parameters.AddWithValue("@FirstName", FirstName);
                sqlCommand.Parameters.AddWithValue("@MiddleName", MiddleName);
                sqlCommand.Parameters.AddWithValue("@LastName", LastName);
                sqlCommand.Parameters.AddWithValue("@Age", Age);
                sqlCommand.Parameters.AddWithValue("@Gender", Gender);
                sqlCommand.Parameters.AddWithValue("@Program", Program);

                try
                {
                    sqlConnect.Open();
                    sqlCommand.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex) { MessageBox.Show("Registration Error: " + ex.Message); return false; }
                finally { sqlConnect.Close(); }
            }
        }

        // 3. Update Student
        public bool UpdateStudent(long StudentID, string FirstName, string MiddleName, string LastName, int Age, string Gender, string Program)
        {
            string sql = "UPDATE ClubMembers SET FirstName=@FirstName, MiddleName=@MiddleName, LastName=@LastName, Age=@Age, Gender=@Gender, Program=@Program WHERE StudentId=@StudentID";
            using (sqlCommand = new SqlCommand(sql, sqlConnect))
            {
                sqlCommand.Parameters.AddWithValue("@StudentID", StudentID);
                sqlCommand.Parameters.AddWithValue("@FirstName", FirstName);
                sqlCommand.Parameters.AddWithValue("@MiddleName", MiddleName);
                sqlCommand.Parameters.AddWithValue("@LastName", LastName);
                sqlCommand.Parameters.AddWithValue("@Age", Age);
                sqlCommand.Parameters.AddWithValue("@Gender", Gender);
                sqlCommand.Parameters.AddWithValue("@Program", Program);

                try
                {
                    sqlConnect.Open();
                    sqlCommand.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex) { MessageBox.Show("Update Error: " + ex.Message); return false; }
                finally { sqlConnect.Close(); }
            }
        }

        // 4. Get Student List (For ComboBox)
        public DataTable GetStudentList()
        {
            string sql = "SELECT StudentId FROM ClubMembers";
            DataTable dt = new DataTable();
            try
            {
                sqlAdapter = new SqlDataAdapter(sql, sqlConnect);
                sqlAdapter.Fill(dt);
                return dt;
            }
            catch (Exception ex) { MessageBox.Show("Error loading IDs: " + ex.Message); return null; }
        }

        // 5. Search Student (When ID selected)
        public DataTable SearchStudent(long id)
        {
            string sql = "SELECT * FROM ClubMembers WHERE StudentId = @Id";
            DataTable dt = new DataTable();
            try
            {
                sqlCommand = new SqlCommand(sql, sqlConnect);
                sqlCommand.Parameters.AddWithValue("@Id", id);
                sqlAdapter = new SqlDataAdapter(sqlCommand);
                sqlAdapter.Fill(dt);
                return dt;
            }
            catch (Exception ex) { MessageBox.Show("Error searching: " + ex.Message); return null; }
        }
    }
}