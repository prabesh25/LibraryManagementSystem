////using Microsoft.Data.SqlClient;
////using System;
////using System.Collections.Generic;
////using System.ComponentModel;
////using System.Data;
////using System.Drawing;
////using System.Text;
////using System.Windows.Forms;

////namespace WinFormsApp1
////{
////    public partial class IssueBooks : Form
////    {
////        public IssueBooks()
////        {
////            InitializeComponent();
////        }

////        private void IssueBooks_Load(object sender, EventArgs e)
////        {
////            SqlConnection con = new SqlConnection();
////            con.ConnectionString = "data source =DESKTOP-643EUFU\\SQLEXPRESS; database=library;integrated security=True;TrustServerCertificate=True";
////            SqlCommand cmd = new SqlCommand();
////            cmd.Connection = con;
////            con.Open();

////            cmd = new SqlCommand("select bName from NewBook", con);
////            SqlDataReader Sdr = cmd.ExecuteReader();

////            while (Sdr.Read())
////            {
////                for (int i = 0; i < Sdr.FieldCount; i++)
////                {
////                    comboBoxBooks.Items.Add(Sdr.GetString(i));
////                }
////            }
////            Sdr.Close();
////            con.Close();
////        }

////        int count;
////        private void btnSearch_Click(object sender, EventArgs e)
////        {
////            if (txtEnrollement.Text != "")
////            {
////                String eid = txtEnrollement.Text;
////                SqlConnection con = new SqlConnection();
////                con.ConnectionString = "data source =DESKTOP-643EUFU\\SQLEXPRESS; database=library;integrated security=True;TrustServerCertificate=True";
////                SqlCommand cmd = new SqlCommand();
////                cmd.Connection = con;

////                cmd.CommandText = "select * from NewStudent where enroll = '" + eid + "'";
////                SqlDataAdapter DA = new SqlDataAdapter(cmd);
////                DataSet DS = new DataSet();
////                DA.Fill(DS);

////                //---------------------------------------------------------------------------------
////                //Code to Count how many book has been issued on this enrollement number
////                cmd.CommandText = "select count(std_enroll) from IRBook where std_enroll = '" + eid + "' and book_return_date is null";
////                SqlDataAdapter DA1 = new SqlDataAdapter(cmd);
////                DataSet DS1 = new DataSet();
////                DA1.Fill(DS1);

////                count = int.Parse(DS1.Tables[0].Rows[0][0].ToString());

////                //---------------------------------------------------------------------------------

////                if (DS.Tables[0].Rows.Count != 0)
////                {
////                    txtName.Text = DS.Tables[0].Rows[0][1].ToString();
////                    txtDep.Text = DS.Tables[0].Rows[0][3].ToString();
////                    txtSem.Text = DS.Tables[0].Rows[0][4].ToString();
////                    txtContact.Text = DS.Tables[0].Rows[0][5].ToString();
////                    txtEmail.Text = DS.Tables[0].Rows[0][6].ToString();
////                }
////                else
////                {
////                    txtName.Clear();
////                    txtDep.Clear();
////                    txtSem.Clear();
////                    txtContact.Clear();
////                    txtEmail.Clear();
////                    MessageBox.Show("Invalid Enrollement No", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
////                }
////            }
////        }

////        private void btnIssueBook_Click(object sender, EventArgs e)
////        {
////            if (txtName.Text != "")
////            {
////                if (comboBoxBooks.SelectedIndex != -1 && count <= 2)
////                {
////                    String enroll = txtEnrollement.Text;
////                    String sname = txtName.Text;
////                    String sdep = txtDep.Text;
////                    String sem = txtSem.Text;
////                    Int64 contact = Int64.Parse(txtContact.Text);
////                    String email = txtEmail.Text;
////                    String bookname = comboBoxBooks.Text;
////                    String bookIssueDate = dateTimePicker.Text;

////                    String eid = txtEnrollement.Text;
////                    SqlConnection con = new SqlConnection();
////                    con.ConnectionString = "data source =DESKTOP-643EUFU\\SQLEXPRESS; database=library;integrated security=True;TrustServerCertificate=True";
////                    SqlCommand cmd = new SqlCommand();
////                    cmd.Connection = con;
////                    con.Open();
////                    cmd.CommandText = "insert into IRBook (std_enroll,std_name,std_dep,std_sem,std_contact,std_email,book_name,book_issue_date) values ('" + enroll + "','" + sname + "','" + sdep + "','" + sem + "'," + contact + ",'" + email + "','" + bookname + "','" + bookIssueDate + "')";
////                    cmd.ExecuteNonQuery();
////                    con.Close();

////                    MessageBox.Show("Book Issued.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
////                }
////                else
////                {
////                    MessageBox.Show("Select Book. OR Maximum number of Book Has been ISSUED", "No Book Selected", MessageBoxButtons.OK, MessageBoxIcon.Error);
////                }
////            }
////            else
////            {
////                MessageBox.Show("Enter Valid Enrollement No", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
////            }
////        }

////        private void txtEnrollement_TextChanged(object sender, EventArgs e)
////        {
////            if (txtEnrollement.Text == "")
////            {
////                txtName.Clear();
////                txtDep.Clear();
////                txtSem.Clear();
////                txtContact.Clear();
////                txtEmail.Clear();
////            }
////        }

////        private void btnRefresh_Click(object sender, EventArgs e)
////        {
////            txtEnrollement.Clear();
////        }

////        private void btnExit_Click(object sender, EventArgs e)
////        {
////            if (MessageBox.Show("Are You Sure?", "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
////            {
////                this.Close();
////            }
////        }
////    }
////}



//using Microsoft.Data.SqlClient;
//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Text;
//using System.Windows.Forms;

//namespace WinFormsApp1
//{
//    public partial class IssueBooks : Form
//    {
//        public IssueBooks()
//        {
//            InitializeComponent();
//        }

//        private void IssueBooks_Load(object sender, EventArgs e)
//        {
//            SqlConnection con = new SqlConnection();
//            con.ConnectionString = "data source =DESKTOP-643EUFU\\SQLEXPRESS; database=library;integrated security=True;TrustServerCertificate=True";
//            SqlCommand cmd = new SqlCommand();
//            cmd.Connection = con;
//            con.Open();

//            cmd = new SqlCommand("select bName from NewBook", con);
//            SqlDataReader Sdr = cmd.ExecuteReader();

//            while (Sdr.Read())
//            {
//                for (int i = 0; i < Sdr.FieldCount; i++)
//                {
//                    comboBoxBooks.Items.Add(Sdr.GetString(i));
//                }
//            }
//            Sdr.Close();
//            con.Close();
//        }

//        int count;

//        private void btnSearch_Click(object sender, EventArgs e)
//        {
//            if (txtEnrollement.Text != "")
//            {
//                String eid = txtEnrollement.Text;
//                SqlConnection con = new SqlConnection();
//                con.ConnectionString = "data source =DESKTOP-643EUFU\\SQLEXPRESS; database=library;integrated security=True;TrustServerCertificate=True";
//                SqlCommand cmd = new SqlCommand();
//                cmd.Connection = con;

//                cmd.CommandText = "select * from NewStudent where enroll = '" + eid + "'";
//                SqlDataAdapter DA = new SqlDataAdapter(cmd);
//                DataSet DS = new DataSet();
//                DA.Fill(DS);

//                //---------------------------------------------------------------------------------
//                //Code to Count how many book has been issued on this enrollement number
//                cmd.CommandText = "select count(std_enroll) from IRBook where std_enroll = '" + eid + "' and book_return_date is null";
//                SqlDataAdapter DA1 = new SqlDataAdapter(cmd);
//                DataSet DS1 = new DataSet();
//                DA1.Fill(DS1);

//                count = int.Parse(DS1.Tables[0].Rows[0][0].ToString());
//                //---------------------------------------------------------------------------------

//                if (DS.Tables[0].Rows.Count != 0)
//                {
//                    txtName.Text = DS.Tables[0].Rows[0][1].ToString();
//                    txtDep.Text = DS.Tables[0].Rows[0][3].ToString();
//                    txtSem.Text = DS.Tables[0].Rows[0][4].ToString();
//                    txtContact.Text = DS.Tables[0].Rows[0][5].ToString();
//                    txtEmail.Text = DS.Tables[0].Rows[0][6].ToString();
//                }
//                else
//                {
//                    txtName.Clear();
//                    txtDep.Clear();
//                    txtSem.Clear();
//                    txtContact.Clear();
//                    txtEmail.Clear();
//                    MessageBox.Show("Invalid Enrollement No", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                }
//            }
//        }

//        private void btnIssueBook_Click(object sender, EventArgs e)
//        {
//            if (txtName.Text != "")
//            {
//                // Recount books before issuing (always fresh count)
//                String eid = txtEnrollement.Text;
//                SqlConnection con2 = new SqlConnection();
//                con2.ConnectionString = "data source =DESKTOP-643EUFU\\SQLEXPRESS; database=library;integrated security=True;TrustServerCertificate=True";
//                SqlCommand cmd2 = new SqlCommand();
//                cmd2.Connection = con2;
//                cmd2.CommandText = "select count(std_enroll) from IRBook where std_enroll = '" + eid + "' and book_return_date is null";
//                SqlDataAdapter DA2 = new SqlDataAdapter(cmd2);
//                DataSet DS2 = new DataSet();
//                DA2.Fill(DS2);
//                count = int.Parse(DS2.Tables[0].Rows[0][0].ToString());

//                if (comboBoxBooks.SelectedIndex != -1 && count <= 2)
//                {
//                    String enroll = txtEnrollement.Text;
//                    String sname = txtName.Text;
//                    String sdep = txtDep.Text;
//                    String sem = txtSem.Text;
//                    Int64 contact = Int64.Parse(txtContact.Text);
//                    String email = txtEmail.Text;
//                    String bookname = comboBoxBooks.Text;
//                    String bookIssueDate = dateTimePicker.Text;

//                    SqlConnection con = new SqlConnection();
//                    con.ConnectionString = "data source =DESKTOP-643EUFU\\SQLEXPRESS; database=library;integrated security=True;TrustServerCertificate=True";
//                    SqlCommand cmd = new SqlCommand();
//                    cmd.Connection = con;
//                    con.Open();
//                    cmd.CommandText = "insert into IRBook (std_enroll,std_name,std_dep,std_sem,std_contact,std_email,book_name,book_issue_date) values ('" + enroll + "','" + sname + "','" + sdep + "','" + sem + "'," + contact + ",'" + email + "','" + bookname + "','" + bookIssueDate + "')";
//                    cmd.ExecuteNonQuery();
//                    con.Close();

//                    MessageBox.Show("Book Issued.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                }
//                else
//                {
//                    MessageBox.Show("Select Book. OR Maximum number of Book Has been ISSUED", "No Book Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                }
//            }
//            else
//            {
//                MessageBox.Show("Enter Valid Enrollement No", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void txtEnrollement_TextChanged(object sender, EventArgs e)
//        {
//            if (txtEnrollement.Text == "")
//            {
//                txtName.Clear();
//                txtDep.Clear();
//                txtSem.Clear();
//                txtContact.Clear();
//                txtEmail.Clear();
//            }
//        }

//        private void btnRefresh_Click(object sender, EventArgs e)
//        {
//            txtEnrollement.Clear();
//        }

//        private void btnExit_Click(object sender, EventArgs e)
//        {
//            if (MessageBox.Show("Are You Sure?", "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
//            {
//                this.Close();
//            }
//        }
//    }
//}


using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class IssueBooks : Form
    {
        public IssueBooks()
        {
            InitializeComponent();
        }

        private void IssueBooks_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "data source =DESKTOP-643EUFU\\SQLEXPRESS; database=library;integrated security=True;TrustServerCertificate=True";
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            con.Open();

            cmd = new SqlCommand("select bName from NewBook", con);
            SqlDataReader Sdr = cmd.ExecuteReader();

            while (Sdr.Read())
            {
                for (int i = 0; i < Sdr.FieldCount; i++)
                {
                    comboBoxBooks.Items.Add(Sdr.GetString(i));
                }
            }
            Sdr.Close();
            con.Close();
        }

        int count;

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtEnrollement.Text != "")
            {
                String eid = txtEnrollement.Text;
                SqlConnection con = new SqlConnection();
                con.ConnectionString = "data source =DESKTOP-643EUFU\\SQLEXPRESS; database=library;integrated security=True;TrustServerCertificate=True";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;

                cmd.CommandText = "select * from NewStudent where enroll = '" + eid + "'";
                SqlDataAdapter DA = new SqlDataAdapter(cmd);
                DataSet DS = new DataSet();
                DA.Fill(DS);

                //---------------------------------------------------------------------------------
                //Code to Count how many book has been issued on this enrollement number
                cmd.CommandText = "select count(std_enroll) from IRBook where std_enroll = '" + eid + "' and book_return_date is null";
                SqlDataAdapter DA1 = new SqlDataAdapter(cmd);
                DataSet DS1 = new DataSet();
                DA1.Fill(DS1);

                count = int.Parse(DS1.Tables[0].Rows[0][0].ToString());
                //---------------------------------------------------------------------------------

                if (DS.Tables[0].Rows.Count != 0)
                {
                    txtName.Text = DS.Tables[0].Rows[0][1].ToString();
                    txtDep.Text = DS.Tables[0].Rows[0][3].ToString();
                    txtSem.Text = DS.Tables[0].Rows[0][4].ToString();
                    txtContact.Text = DS.Tables[0].Rows[0][5].ToString();
                    txtEmail.Text = DS.Tables[0].Rows[0][6].ToString();
                }
                else
                {
                    txtName.Clear();
                    txtDep.Clear();
                    txtSem.Clear();
                    txtContact.Clear();
                    txtEmail.Clear();
                    MessageBox.Show("Invalid Enrollement No", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnIssueBook_Click(object sender, EventArgs e)
        {
            if (txtName.Text != "")
            {
                // Recount books before issuing (always fresh count)
                String eid = txtEnrollement.Text;
                SqlConnection con2 = new SqlConnection();
                con2.ConnectionString = "data source =DESKTOP-643EUFU\\SQLEXPRESS; database=library;integrated security=True;TrustServerCertificate=True";
                SqlCommand cmd2 = new SqlCommand();
                cmd2.Connection = con2;
                cmd2.CommandText = "select count(std_enroll) from IRBook where std_enroll = '" + eid + "' and book_return_date is null";
                SqlDataAdapter DA2 = new SqlDataAdapter(cmd2);
                DataSet DS2 = new DataSet();
                DA2.Fill(DS2);
                count = int.Parse(DS2.Tables[0].Rows[0][0].ToString());

                if (comboBoxBooks.SelectedIndex != -1 && count <= 2)
                {
                    // Check if same book already issued to this student
                    SqlConnection con3 = new SqlConnection();
                    con3.ConnectionString = "data source =DESKTOP-643EUFU\\SQLEXPRESS; database=library;integrated security=True;TrustServerCertificate=True";
                    SqlCommand cmd3 = new SqlCommand();
                    cmd3.Connection = con3;
                    cmd3.CommandText = "select count(*) from IRBook where std_enroll = '" + eid + "' and book_name = '" + comboBoxBooks.Text + "' and book_return_date is null";
                    SqlDataAdapter DA3 = new SqlDataAdapter(cmd3);
                    DataSet DS3 = new DataSet();
                    DA3.Fill(DS3);
                    int dupCount = int.Parse(DS3.Tables[0].Rows[0][0].ToString());

                    if (dupCount > 0)
                    {
                        MessageBox.Show("This book is already issued to this student!", "Duplicate Book", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    String enroll = txtEnrollement.Text;
                    String sname = txtName.Text;
                    String sdep = txtDep.Text;
                    String sem = txtSem.Text;
                    Int64 contact = Int64.Parse(txtContact.Text);
                    String email = txtEmail.Text;
                    String bookname = comboBoxBooks.Text;
                    String bookIssueDate = dateTimePicker.Text;

                    SqlConnection con = new SqlConnection();
                    con.ConnectionString = "data source =DESKTOP-643EUFU\\SQLEXPRESS; database=library;integrated security=True;TrustServerCertificate=True";
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    con.Open();
                    cmd.CommandText = "insert into IRBook (std_enroll,std_name,std_dep,std_sem,std_contact,std_email,book_name,book_issue_date) values ('" + enroll + "','" + sname + "','" + sdep + "','" + sem + "'," + contact + ",'" + email + "','" + bookname + "','" + bookIssueDate + "')";
                    cmd.ExecuteNonQuery();
                    con.Close();

                    MessageBox.Show("Book Issued.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Select Book. OR Maximum number of Book Has been ISSUED", "No Book Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Enter Valid Enrollement No", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtEnrollement_TextChanged(object sender, EventArgs e)
        {
            if (txtEnrollement.Text == "")
            {
                txtName.Clear();
                txtDep.Clear();
                txtSem.Clear();
                txtContact.Clear();
                txtEmail.Clear();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtEnrollement.Clear();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure?", "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {
                this.Close();
            }
        }
    }
}