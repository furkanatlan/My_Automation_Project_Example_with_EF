using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace My_Automation_Project_Example_with_EF.Models
{
    [Table("Customer")]
    public class Customer
    {
        public Customer()
        {
            CustomerProducts = new HashSet<CustomerProduct>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Customer_Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Customer_Name { get; set; }

        [Required]
        [StringLength(50)]
        public string Customer_Surname { get; set; }

        [Required]
        [StringLength(50)]
        public string Customer_Email { get; set; }

        [Required]
        [StringLength(50)]
        public string Customer_Telephone { get; set; }

        public virtual ICollection<CustomerProduct> CustomerProducts { get; set; }
    }
}
