using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace My_Automation_Project_Example_with_EF.Models
{
    [Table("Product")]
    public class Product
    {
        public Product()
        {
            CustomerProducts = new HashSet<CustomerProduct>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Product_Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Product_Name { get; set; }

        [Column(TypeName = "decimal")]
        public decimal Product_Price { get; set; }

        public int Category_Id { get; set; }

        [ForeignKey("Category_Id")]
        public virtual Category Category { get; set; }

        public virtual ICollection<CustomerProduct> CustomerProducts { get; set; }
    }
}
