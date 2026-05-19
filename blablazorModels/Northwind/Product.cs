using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace blablazorModels.Northwind
{
    [Table("Products")]
    public class Product
    {
        [Key]
        [Column("ProductID")]
        public int ProductId { get; set; }
        [Column("ProductName")]
         
        public string ProductName { get; set; } = string.Empty;
        [Column("UnitPrice")]
        public decimal? UnitPrice { get; set; }
        // Navigation property
        //[Column("CategoryID")]
        [ForeignKey(nameof(CategoryId))]
        public Category Category { get; set; }
        //  [ForeignKey("CategoryId")]
        [Column("CategoryID")]
        public int CategoryId {  get; set; }

    }
}
