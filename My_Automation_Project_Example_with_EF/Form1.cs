using System;
using System.Windows.Forms;
using My_Automation_Project_Example_with_EF.Forms;

namespace My_Automation_Project_Example_with_EF
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCategoryForm_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CategoryForm());
        }

        private void btnProductForm_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ProductForm());
        }

        private void btnCustomerForm_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CustomerForm());
        }

        private void btnCustomerProductForm_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CustomerProductForm());
        }

        private void OpenChildForm(Form childForm)
        {
            Hide();
            using (childForm)
            {
                childForm.ShowDialog(this);
            }

            Show();
        }
    }
}
