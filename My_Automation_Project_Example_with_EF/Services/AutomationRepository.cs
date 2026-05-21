using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using My_Automation_Project_Example_with_EF.Data;
using My_Automation_Project_Example_with_EF.Models;
using My_Automation_Project_Example_with_EF.ViewModels;

namespace My_Automation_Project_Example_with_EF.Services
{
    public class AutomationRepository
    {
        public List<Category> GetCategories()
        {
            using (var context = new AutomationDbContext())
            {
                return context.Categories
                    .AsNoTracking()
                    .OrderBy(category => category.Category_Id)
                    .ToList();
            }
        }

        public void AddCategory(Category category)
        {
            using (var context = new AutomationDbContext())
            {
                context.Categories.Add(category);
                context.SaveChanges();
            }
        }

        public void UpdateCategory(Category category)
        {
            using (var context = new AutomationDbContext())
            {
                var existingCategory = context.Categories.Find(category.Category_Id);
                if (existingCategory == null)
                {
                    throw new InvalidOperationException("Guncellenecek kategori bulunamadi.");
                }

                existingCategory.Category_Name = category.Category_Name;
                context.SaveChanges();
            }
        }

        public void DeleteCategory(int categoryId)
        {
            using (var context = new AutomationDbContext())
            {
                var existingCategory = context.Categories.Find(categoryId);
                if (existingCategory == null)
                {
                    throw new InvalidOperationException("Silinecek kategori bulunamadi.");
                }

                context.Categories.Remove(existingCategory);
                context.SaveChanges();
            }
        }

        public List<ProductGridModel> GetProducts()
        {
            using (var context = new AutomationDbContext())
            {
                return context.Products
                    .AsNoTracking()
                    .Include(product => product.Category)
                    .OrderBy(product => product.Product_Id)
                    .Select(product => new ProductGridModel
                    {
                        Product_Id = product.Product_Id,
                        Product_Name = product.Product_Name,
                        Product_Price = product.Product_Price,
                        Category_Id = product.Category_Id,
                        Category_Name = product.Category.Category_Name
                    })
                    .ToList();
            }
        }

        public void AddProduct(Product product)
        {
            using (var context = new AutomationDbContext())
            {
                context.Products.Add(product);
                context.SaveChanges();
            }
        }

        public void UpdateProduct(Product product)
        {
            using (var context = new AutomationDbContext())
            {
                var existingProduct = context.Products.Find(product.Product_Id);
                if (existingProduct == null)
                {
                    throw new InvalidOperationException("Guncellenecek urun bulunamadi.");
                }

                existingProduct.Product_Name = product.Product_Name;
                existingProduct.Product_Price = product.Product_Price;
                existingProduct.Category_Id = product.Category_Id;
                context.SaveChanges();
            }
        }

        public void DeleteProduct(int productId)
        {
            using (var context = new AutomationDbContext())
            {
                var existingProduct = context.Products.Find(productId);
                if (existingProduct == null)
                {
                    throw new InvalidOperationException("Silinecek urun bulunamadi.");
                }

                context.Products.Remove(existingProduct);
                context.SaveChanges();
            }
        }

        public List<Customer> GetCustomers()
        {
            using (var context = new AutomationDbContext())
            {
                return context.Customers
                    .AsNoTracking()
                    .OrderBy(customer => customer.Customer_Id)
                    .ToList();
            }
        }

        public void AddCustomer(Customer customer)
        {
            using (var context = new AutomationDbContext())
            {
                context.Customers.Add(customer);
                context.SaveChanges();
            }
        }

        public void UpdateCustomer(Customer customer)
        {
            using (var context = new AutomationDbContext())
            {
                var existingCustomer = context.Customers.Find(customer.Customer_Id);
                if (existingCustomer == null)
                {
                    throw new InvalidOperationException("Guncellenecek musteri bulunamadi.");
                }

                existingCustomer.Customer_Name = customer.Customer_Name;
                existingCustomer.Customer_Surname = customer.Customer_Surname;
                existingCustomer.Customer_Email = customer.Customer_Email;
                existingCustomer.Customer_Telephone = customer.Customer_Telephone;
                context.SaveChanges();
            }
        }

        public void DeleteCustomer(int customerId)
        {
            using (var context = new AutomationDbContext())
            {
                var existingCustomer = context.Customers.Find(customerId);
                if (existingCustomer == null)
                {
                    throw new InvalidOperationException("Silinecek musteri bulunamadi.");
                }

                context.Customers.Remove(existingCustomer);
                context.SaveChanges();
            }
        }

        public List<CustomerProductGridModel> GetCustomerProducts()
        {
            using (var context = new AutomationDbContext())
            {
                return context.CustomerProducts
                    .AsNoTracking()
                    .Include(customerProduct => customerProduct.Customer)
                    .Include(customerProduct => customerProduct.Product)
                    .OrderBy(customerProduct => customerProduct.CusPro_Id)
                    .Select(customerProduct => new CustomerProductGridModel
                    {
                        CusPro_Id = customerProduct.CusPro_Id,
                        Customer_Id = customerProduct.Customer_Id,
                        Customer_FullName = customerProduct.Customer.Customer_Name + " " + customerProduct.Customer.Customer_Surname,
                        Product_Id = customerProduct.Product_Id,
                        Product_Name = customerProduct.Product.Product_Name,
                        Product_Price = customerProduct.Product.Product_Price
                    })
                    .ToList();
            }
        }

        public void AddCustomerProduct(CustomerProduct customerProduct)
        {
            using (var context = new AutomationDbContext())
            {
                context.CustomerProducts.Add(customerProduct);
                context.SaveChanges();
            }
        }

        public void UpdateCustomerProduct(CustomerProduct customerProduct)
        {
            using (var context = new AutomationDbContext())
            {
                var existingCustomerProduct = context.CustomerProducts.Find(customerProduct.CusPro_Id);
                if (existingCustomerProduct == null)
                {
                    throw new InvalidOperationException("Guncellenecek musteri-urun kaydi bulunamadi.");
                }

                existingCustomerProduct.Customer_Id = customerProduct.Customer_Id;
                existingCustomerProduct.Product_Id = customerProduct.Product_Id;
                context.SaveChanges();
            }
        }

        public void DeleteCustomerProduct(int customerProductId)
        {
            using (var context = new AutomationDbContext())
            {
                var existingCustomerProduct = context.CustomerProducts.Find(customerProductId);
                if (existingCustomerProduct == null)
                {
                    throw new InvalidOperationException("Silinecek musteri-urun kaydi bulunamadi.");
                }

                context.CustomerProducts.Remove(existingCustomerProduct);
                context.SaveChanges();
            }
        }

        public List<ProductPurchaseStatistic> GetMostPurchasedProducts()
        {
            using (var context = new AutomationDbContext())
            {
                var productStatistics = context.CustomerProducts
                    .AsNoTracking()
                    .GroupBy(customerProduct => new
                    {
                        customerProduct.Product_Id,
                        customerProduct.Product.Product_Name
                    })
                    .Select(group => new ProductPurchaseStatistic
                    {
                        Product_Id = group.Key.Product_Id,
                        Product_Name = group.Key.Product_Name,
                        Purchase_Count = group.Count()
                    })
                    .OrderByDescending(statistic => statistic.Purchase_Count)
                    .ThenBy(statistic => statistic.Product_Name)
                    .ToList();

                if (!productStatistics.Any())
                {
                    return productStatistics;
                }

                var maxPurchaseCount = productStatistics.First().Purchase_Count;
                return productStatistics
                    .Where(statistic => statistic.Purchase_Count == maxPurchaseCount)
                    .ToList();
            }
        }

        public List<CustomerPurchaseStatistic> GetCustomersWithMostPurchases()
        {
            using (var context = new AutomationDbContext())
            {
                var customerStatistics = context.CustomerProducts
                    .AsNoTracking()
                    .GroupBy(customerProduct => new
                    {
                        customerProduct.Customer_Id,
                        customerProduct.Customer.Customer_Name,
                        customerProduct.Customer.Customer_Surname
                    })
                    .Select(group => new CustomerPurchaseStatistic
                    {
                        Customer_Id = group.Key.Customer_Id,
                        Customer_FullName = group.Key.Customer_Name + " " + group.Key.Customer_Surname,
                        Purchase_Count = group.Count()
                    })
                    .OrderByDescending(statistic => statistic.Purchase_Count)
                    .ThenBy(statistic => statistic.Customer_FullName)
                    .ToList();

                if (!customerStatistics.Any())
                {
                    return customerStatistics;
                }

                var maxPurchaseCount = customerStatistics.First().Purchase_Count;
                return customerStatistics
                    .Where(statistic => statistic.Purchase_Count == maxPurchaseCount)
                    .ToList();
            }
        }

        public List<CustomerSpendingStatistic> GetHighestSpendingCustomers()
        {
            using (var context = new AutomationDbContext())
            {
                var spendingStatistics = context.CustomerProducts
                    .AsNoTracking()
                    .GroupBy(customerProduct => new
                    {
                        customerProduct.Customer_Id,
                        customerProduct.Customer.Customer_Name,
                        customerProduct.Customer.Customer_Surname
                    })
                    .Select(group => new CustomerSpendingStatistic
                    {
                        Customer_Id = group.Key.Customer_Id,
                        Customer_FullName = group.Key.Customer_Name + " " + group.Key.Customer_Surname,
                        Total_Spending = group.Sum(customerProduct => customerProduct.Product.Product_Price)
                    })
                    .OrderByDescending(statistic => statistic.Total_Spending)
                    .ThenBy(statistic => statistic.Customer_FullName)
                    .ToList();

                if (!spendingStatistics.Any())
                {
                    return spendingStatistics;
                }

                var maxSpending = spendingStatistics.First().Total_Spending;
                return spendingStatistics
                    .Where(statistic => statistic.Total_Spending == maxSpending)
                    .ToList();
            }
        }
    }
}
