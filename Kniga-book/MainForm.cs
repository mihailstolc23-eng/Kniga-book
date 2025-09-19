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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
        }


        private void btnManageBooks_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            BooksForm bookForm = new BooksForm();
            bookForm.ShowDialog();
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {

        }
    }
}
