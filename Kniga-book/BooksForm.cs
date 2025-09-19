using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kniga_book
{
    public partial class BooksForm : Form
    {
        private Database db;

        public BooksForm()
        {
            InitializeComponent();
            db = new Database();
            LoadBooks();
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; 
            MinimizeBox = false; 
        }

        private void LoadBooks()
        {
            string query = "SELECT * FROM books";
            using (var connection = db.GetConnection())
            {
                connection.Open();
                NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(query, connection);
                DataTable table = new DataTable();
                adapter.Fill(table);

                dgvBooks.AutoGenerateColumns = true;
                dgvBooks.DataSource = table;

                SetRussianColumnNames();
            }
        }

        private void SetRussianColumnNames()
        {
            if (dgvBooks.Columns.Contains("book_id"))
                dgvBooks.Columns["book_id"].HeaderText = "Идентификатор";
            if (dgvBooks.Columns.Contains("title"))
                dgvBooks.Columns["title"].HeaderText = "Название";
            if (dgvBooks.Columns.Contains("author"))
                dgvBooks.Columns["author"].HeaderText = "Автор";
            if (dgvBooks.Columns.Contains("price"))
                dgvBooks.Columns["price"].HeaderText = "Цена";
            if (dgvBooks.Columns.Contains("quantity"))
                dgvBooks.Columns["quantity"].HeaderText = "Количество";

            if (dgvBooks.Columns.Contains("price"))
                dgvBooks.Columns["price"].DefaultCellStyle.Format = "C2";
            if (dgvBooks.Columns.Contains("quantity"))
                dgvBooks.Columns["quantity"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            BookEditForm addForm = new BookEditForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadBooks();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvBooks.CurrentRow.Cells["book_id"].Value);
                string title = dgvBooks.CurrentRow.Cells["title"].Value.ToString();
                string author = dgvBooks.CurrentRow.Cells["author"].Value.ToString();
                decimal price = Convert.ToDecimal(dgvBooks.CurrentRow.Cells["price"].Value);
                int quantity = Convert.ToInt32(dgvBooks.CurrentRow.Cells["quantity"].Value);

                BookEditForm editForm = new BookEditForm(id, title, author, price, quantity);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadBooks();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvBooks.CurrentRow.Cells["book_id"].Value);
                DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить эту книгу?", "Подтверждение", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    string query = "DELETE FROM books WHERE book_id = @book_id";
                    using (var connection = db.GetConnection())
                    {
                        connection.Open();
                        NpgsqlCommand cmd = new NpgsqlCommand(query, connection);
                        cmd.Parameters.AddWithValue("@book_id", id);
                        cmd.ExecuteNonQuery();
                    }
                    LoadBooks();
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadBooks();
        }
    }
}
