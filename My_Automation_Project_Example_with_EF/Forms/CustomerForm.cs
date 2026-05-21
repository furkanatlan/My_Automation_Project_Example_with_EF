using System.Windows.Forms;
using My_Automation_Project_Example_with_EF.Models;
using My_Automation_Project_Example_with_EF.Services;

namespace My_Automation_Project_Example_with_EF.Forms
{
    public class CustomerForm : EntityManagementFormBase
    {
        private readonly AutomationRepository _repository;

        public CustomerForm()
            : base("Customer Form")
        {
            _repository = new AutomationRepository();
            ListEntities();
        }

        protected override void BuildFields()
        {
            AddInputField("Customer_Id", "Customer Id");
            AddInputField("Customer_Name", "Customer Name");
            AddInputField("Customer_Surname", "Customer Surname");
            AddInputField("Customer_Email", "Customer Email");
            AddInputField("Customer_Telephone", "Customer Telephone");
        }

        protected override void AddEntity()
        {
            _repository.AddCustomer(new Customer
            {
                Customer_Id = ReadInt("Customer_Id"),
                Customer_Name = ReadRequiredText("Customer_Name"),
                Customer_Surname = ReadRequiredText("Customer_Surname"),
                Customer_Email = ReadRequiredText("Customer_Email"),
                Customer_Telephone = ReadRequiredText("Customer_Telephone")
            });

            ListEntities();
            ClearInputs();
            ShowInfo("Musteri kaydi basariyla eklendi.");
        }

        protected override void UpdateEntity()
        {
            _repository.UpdateCustomer(new Customer
            {
                Customer_Id = ReadInt("Customer_Id"),
                Customer_Name = ReadRequiredText("Customer_Name"),
                Customer_Surname = ReadRequiredText("Customer_Surname"),
                Customer_Email = ReadRequiredText("Customer_Email"),
                Customer_Telephone = ReadRequiredText("Customer_Telephone")
            });

            ListEntities();
            ShowInfo("Musteri kaydi basariyla guncellendi.");
        }

        protected override void DeleteEntity()
        {
            var customerId = ReadInt("Customer_Id");
            var deleteResult = MessageBox.Show("Musteri kaydini silmek istiyor musunuz?", "Silme Onayi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (deleteResult != DialogResult.Yes)
            {
                return;
            }

            _repository.DeleteCustomer(customerId);
            ListEntities();
            ClearInputs();
            ShowInfo("Musteri kaydi basariyla silindi.");
        }

        protected override void ListEntities()
        {
            BindData(_repository.GetCustomers());
            ShowInfo("Musteri listesi guncellendi.");
        }
    }
}
