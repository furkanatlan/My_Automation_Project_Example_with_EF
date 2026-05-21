using System.Data.Entity;
using My_Automation_Project_Example_with_EF.Models;

namespace My_Automation_Project_Example_with_EF.Data
{
    public class AutomationDbContext : DbContext
    {
        static AutomationDbContext()
        {
            Database.SetInitializer<AutomationDbContext>(null);
        }

        public AutomationDbContext()
            : base("name=CustomerDbContext")
        {
            Configuration.LazyLoadingEnabled = false;
            Configuration.ProxyCreationEnabled = false;
        }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<CustomerProduct> CustomerProducts { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>()
                .Property(category => category.Category_Name)
                .HasMaxLength(50)
                .IsUnicode(true)
                .IsRequired();

            modelBuilder.Entity<Product>()
                .Property(product => product.Product_Name)
                .HasMaxLength(50)
                .IsUnicode(true)
                .IsRequired();

            modelBuilder.Entity<Product>()
                .Property(product => product.Product_Price)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Customer>()
                .Property(customer => customer.Customer_Name)
                .HasMaxLength(50)
                .IsUnicode(true)
                .IsRequired();

            modelBuilder.Entity<Customer>()
                .Property(customer => customer.Customer_Surname)
                .HasMaxLength(50)
                .IsUnicode(true)
                .IsRequired();

            modelBuilder.Entity<Customer>()
                .Property(customer => customer.Customer_Email)
                .HasMaxLength(50)
                .IsUnicode(true)
                .IsRequired();

            modelBuilder.Entity<Customer>()
                .Property(customer => customer.Customer_Telephone)
                .HasMaxLength(50)
                .IsUnicode(true)
                .IsRequired();

            modelBuilder.Entity<Category>()
                .HasMany(category => category.Products)
                .WithRequired(product => product.Category)
                .HasForeignKey(product => product.Category_Id)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Customer>()
                .HasMany(customer => customer.CustomerProducts)
                .WithRequired(customerProduct => customerProduct.Customer)
                .HasForeignKey(customerProduct => customerProduct.Customer_Id)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Product>()
                .HasMany(product => product.CustomerProducts)
                .WithRequired(customerProduct => customerProduct.Product)
                .HasForeignKey(customerProduct => customerProduct.Product_Id)
                .WillCascadeOnDelete(false);

            base.OnModelCreating(modelBuilder);
        }
    }
}
