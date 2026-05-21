namespace My_Automation_Project_Example_with_EF.ViewModels
{
    public class ProductGridModel
    {
        public int Product_Id { get; set; }

        public string Product_Name { get; set; }

        public decimal Product_Price { get; set; }

        public int Category_Id { get; set; }

        public string Category_Name { get; set; }
    }

    public class CustomerProductGridModel
    {
        public int CusPro_Id { get; set; }

        public int Customer_Id { get; set; }

        public string Customer_FullName { get; set; }

        public int Product_Id { get; set; }

        public string Product_Name { get; set; }

        public decimal Product_Price { get; set; }
    }
}
