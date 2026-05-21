using System.Windows.Forms;
using My_Automation_Project_Example_with_EF.Models;
using My_Automation_Project_Example_with_EF.Services;

namespace My_Automation_Project_Example_with_EF.Forms
{
    public class ProductForm : EntityManagementFormBase
    {
        private readonly AutomationRepository _repository;

        public ProductForm()
            : base("Product Form")
        {
            _repository = new AutomationRepository();
            ListEntities();
        }

        protected override void BuildFields()
        {
            AddInputField("Product_Id", "Product Id");
            AddInputField("Product_Name", "Product Name");
            AddInputField("Product_Price", "Product Price");
            AddInputField("Category_Id", "Category Id");
        }

        protected override void AddEntity()
        {
            _repository.AddProduct(new Product
            {
                Product_Id = ReadInt("Product_Id"),
                Product_Name = ReadRequiredText("Product_Name"),
                Product_Price = ReadDecimal("Product_Price"),
                Category_Id = ReadInt("Category_Id")
            });

            ListEntities();
            ClearInputs();
            ShowInfo("Urun kaydi basariyla eklendi.");
        }

        protected override void UpdateEntity()
        {
            _repository.UpdateProduct(new Product
            {
                Product_Id = ReadInt("Product_Id"),
                Product_Name = ReadRequiredText("Product_Name"),
                Product_Price = ReadDecimal("Product_Price"),
                Category_Id = ReadInt("Category_Id")
            });

            ListEntities();
            ShowInfo("Urun kaydi basariyla guncellendi.");
        }

        protected override void DeleteEntity()
        {
            var productId = ReadInt("Product_Id");
            var deleteResult = MessageBox.Show("Urun kaydini silmek istiyor musunuz?", "Silme Onayi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (deleteResult != DialogResult.Yes)
            {
                return;
            }

            _repository.DeleteProduct(productId);
            ListEntities();
            ClearInputs();
            ShowInfo("Urun kaydi basariyla silindi.");
        }

        protected override void ListEntities()
        {
            BindData(_repository.GetProducts());
            ShowInfo("Urun listesi guncellendi.");
        }
    }
}
