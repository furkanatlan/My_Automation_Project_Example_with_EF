using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace My_Automation_Project_Example_with_EF.Models
{
    [Table("CustomerProduct")]
    public class CustomerProduct
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CusPro_Id { get; set; }

        public int Customer_Id { get; set; }

        public int Product_Id { get; set; }

        [ForeignKey("Customer_Id")]
        public virtual Customer Customer { get; set; }

        [ForeignKey("Product_Id")]
        public virtual Product Product { get; set; }
    }
}
