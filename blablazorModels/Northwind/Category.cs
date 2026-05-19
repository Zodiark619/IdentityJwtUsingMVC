using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace blablazorModels.Northwind
{
    [Table("Categories")]
    public class Category
    {
        [Key]
        [Column("CategoryID")]
        public int CategoryId { get; set; }
        [Column("CategoryName")]
        public string CategoryName { get; set; } = string.Empty;
        [Column("Description")]
        public string Description { get; set; } = string.Empty;

         
    }
}
