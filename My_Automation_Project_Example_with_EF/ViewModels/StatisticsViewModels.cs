namespace My_Automation_Project_Example_with_EF.ViewModels
{
    public class ProductPurchaseStatistic
    {
        public int Product_Id { get; set; }

        public string Product_Name { get; set; }

        public int Purchase_Count { get; set; }
    }

    public class CustomerPurchaseStatistic
    {
        public int Customer_Id { get; set; }

        public string Customer_FullName { get; set; }

        public int Purchase_Count { get; set; }
    }

    public class CustomerSpendingStatistic
    {
        public int Customer_Id { get; set; }

        public string Customer_FullName { get; set; }

        public decimal Total_Spending { get; set; }
    }
}
