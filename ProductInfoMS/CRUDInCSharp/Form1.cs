using System.Data;
using System.Data.SqlClient;

namespace CRUDInCSharp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        SqlConnection connection = new SqlConnection("Data Source=DESKTOP-AUUKJ8M;Initial Catalog=ProgrammingTutorialDB;Integrated Security=True");
        private void btnInsert_Click(object sender, EventArgs e)
        {
            connection.Open();

            //insert values

            SqlCommand command = new SqlCommand("INSERT INTO ProductInfo VALUES ('" + int.Parse(txtProdID.Text) + "', '" + txtItemName.Text + "', '" + txtDesign.Text + "', '" + txtColour.Text + "', '" + DateTime.Parse(dtpInsertDate.Text) + "', getDate())", connection);
            command.ExecuteNonQuery();
            MessageBox.Show("Successfully Inserted!");

            connection.Close();
            BindData();
        }

        public void BindData()
        {
            SqlCommand command = new SqlCommand("SELECT * FROM ProductInfo", connection);
            SqlDataAdapter sd = new SqlDataAdapter(command);

            DataTable dt = new DataTable();
            sd.Fill(dt);
            dgvProducts.DataSource = dt;

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            BindData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            connection.Open();
            SqlCommand command = new SqlCommand("UPDATE ProductInfo SET ItemName = '" + txtItemName.Text + "', Design = '" + txtDesign.Text + "', Color = '" + txtColour.Text + "', DateOfUpdate = getDate() WHERE ProductID = '" + int.Parse(txtProdID.Text) + "'", connection);
            command.ExecuteNonQuery();
            connection.Close();

            BindData();

            MessageBox.Show("Successfully Updated!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtProdID.Text != "")
            {
                if (MessageBox.Show("Are you sure you want to delete item of ID " + txtProdID.Text + " ?", "Delete Record", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand("DELETE FROM ProductInfo WHERE ProductID = '" + int.Parse(txtProdID.Text) + "'", connection);
                    command.ExecuteNonQuery();
                    connection.Close();

                    BindData();

                    MessageBox.Show("Successfully Deleted!");
                }
            }
            else
            {
                MessageBox.Show("Insert the Product ID!");
            }

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("SELECT * FROM ProductInfo WHERE ProductID = '"+int.Parse(txtProdID.Text)+"'", connection);
            SqlDataAdapter sd = new SqlDataAdapter(command);

            DataTable dt = new DataTable();
            sd.Fill(dt);
            dgvProducts.DataSource = dt;
        }
    }
}
