using System.Linq;
using System.Windows.Forms;
using My_Automation_Project_Example_with_EF.Models;
using My_Automation_Project_Example_with_EF.Services;

namespace My_Automation_Project_Example_with_EF.Forms
{
    public class CustomerProductForm : EntityManagementFormBase
    {
        private readonly AutomationRepository _repository;
        private readonly FlowLayoutPanel _statisticsPanel;
        private readonly RadioButton _rbMostPurchasedProducts;
        private readonly RadioButton _rbMostPurchasingCustomer;
        private readonly RadioButton _rbHighestSpendingCustomer;
        private bool _showingStatistics;

        public CustomerProductForm()
            : base("CustomerProduct Form")
        {
            _repository = new AutomationRepository();

            _statisticsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                Padding = new Padding(14, 0, 14, 8)
            };

            _rbMostPurchasedProducts = new RadioButton
            {
                Text = "En Cok Satin Alinan Urunler",
                AutoSize = true
            };
            _rbMostPurchasedProducts.CheckedChanged += (sender, args) =>
            {
                if (_rbMostPurchasedProducts.Checked)
                {
                    ShowMostPurchasedProducts();
                }
            };

            _rbMostPurchasingCustomer = new RadioButton
            {
                Text = "En Cok Urun Alan Musteri",
                AutoSize = true
            };
            _rbMostPurchasingCustomer.CheckedChanged += (sender, args) =>
            {
                if (_rbMostPurchasingCustomer.Checked)
                {
                    ShowCustomersWithMostPurchases();
                }
            };

            _rbHighestSpendingCustomer = new RadioButton
            {
                Text = "En Fazla Harcama Yapan Musteri",
                AutoSize = true
            };
            _rbHighestSpendingCustomer.CheckedChanged += (sender, args) =>
            {
                if (_rbHighestSpendingCustomer.Checked)
                {
                    ShowHighestSpendingCustomers();
                }
            };

            _statisticsPanel.Controls.Add(_rbMostPurchasedProducts);
            _statisticsPanel.Controls.Add(_rbMostPurchasingCustomer);
            _statisticsPanel.Controls.Add(_rbHighestSpendingCustomer);
            Controls.Add(_statisticsPanel);
            _statisticsPanel.BringToFront();

            ListEntities();
        }

        protected override void BuildFields()
        {
            AddInputField("CusPro_Id", "CusPro Id");
            AddInputField("Customer_Id", "Customer Id");
            AddInputField("Product_Id", "Product Id");
        }

        protected override bool ShouldPopulateInputsFromCurrentGrid()
        {
            return !_showingStatistics;
        }

        protected override void AddEntity()
        {
            _repository.AddCustomerProduct(new CustomerProduct
            {
                CusPro_Id = ReadInt("CusPro_Id"),
                Customer_Id = ReadInt("Customer_Id"),
                Product_Id = ReadInt("Product_Id")
            });

            ListEntities();
            ClearInputs();
            ShowInfo("Musteri-urun kaydi basariyla eklendi.");
        }

        protected override void UpdateEntity()
        {
            _repository.UpdateCustomerProduct(new CustomerProduct
            {
                CusPro_Id = ReadInt("CusPro_Id"),
                Customer_Id = ReadInt("Customer_Id"),
                Product_Id = ReadInt("Product_Id")
            });

            ListEntities();
            ShowInfo("Musteri-urun kaydi basariyla guncellendi.");
        }

        protected override void DeleteEntity()
        {
            var customerProductId = ReadInt("CusPro_Id");
            var deleteResult = MessageBox.Show("Musteri-urun kaydini silmek istiyor musunuz?", "Silme Onayi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (deleteResult != DialogResult.Yes)
            {
                return;
            }

            _repository.DeleteCustomerProduct(customerProductId);
            ListEntities();
            ClearInputs();
            ShowInfo("Musteri-urun kaydi basariyla silindi.");
        }

        protected override void ListEntities()
        {
            _showingStatistics = false;
            BindData(_repository.GetCustomerProducts());
            ClearStatisticSelection();
            ShowInfo("Musteri-urun listesi guncellendi.");
        }

        private void ShowMostPurchasedProducts()
        {
            var statistics = _repository.GetMostPurchasedProducts();
            _showingStatistics = true;
            BindData(statistics);
            ShowInfo(statistics.Any()
                ? "En cok satin alinan urun bilgileri listelendi."
                : "Gosterilecek satin alma verisi bulunamadi.");
        }

        private void ShowCustomersWithMostPurchases()
        {
            var statistics = _repository.GetCustomersWithMostPurchases();
            _showingStatistics = true;
            BindData(statistics);
            ShowInfo(statistics.Any()
                ? "En cok urun satin alan musteri bilgileri listelendi."
                : "Gosterilecek satin alma verisi bulunamadi.");
        }

        private void ShowHighestSpendingCustomers()
        {
            var statistics = _repository.GetHighestSpendingCustomers();
            _showingStatistics = true;
            BindData(statistics);
            ShowInfo(statistics.Any()
                ? "En fazla harcama yapan musteri bilgileri listelendi."
                : "Gosterilecek harcama verisi bulunamadi.");
        }

        private void ClearStatisticSelection()
        {
            _rbMostPurchasedProducts.Checked = false;
            _rbMostPurchasingCustomer.Checked = false;
            _rbHighestSpendingCustomer.Checked = false;
        }
    }
}
