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
    public partial class BookEditForm : Form
    {
        private int bookId;
        private bool isEdit;

        public BookEditForm()
        {
            InitializeComponent();
            isEdit = false;
            Text = "Добавить книгу";

            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
        }

        public BookEditForm(int id, string title, string author, decimal price, int quantity)
        {
            InitializeComponent();
            isEdit = true;
            Text = "Редактировать книгу";
            bookId = id;
            txtTitle.Text = title;
            txtAuthor.Text = author;
            txtPrice.Text = price.ToString();
            txtQuantity.Text = quantity.ToString();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtAuthor.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text) || string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            decimal price;
            int quantity;
            if (!decimal.TryParse(txtPrice.Text, out price) || !int.TryParse(txtQuantity.Text, out quantity))
            {
                MessageBox.Show("Цена и количество должны быть числами");
                return;
            }

            Database db = new Database();
            string query;
            if (isEdit)
            {
                query = "UPDATE books SET title=@title, author=@author, price=@price, quantity=@quantity WHERE book_id=@book_id";
            }
            else
            {
                query = "INSERT INTO books (title, author, price, quantity) VALUES (@title, @author, @price, @quantity)";
            }

            using (var connection = db.GetConnection())
            {
                connection.Open();
                NpgsqlCommand cmd = new NpgsqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@title", txtTitle.Text);
                cmd.Parameters.AddWithValue("@author", txtAuthor.Text);
                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@quantity", quantity);
                if (isEdit)
                {
                    cmd.Parameters.AddWithValue("@book_id", bookId);
                }
                cmd.ExecuteNonQuery();
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
