using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MVC.Models
{
    public class Category
    {
        [Key] //data annotation (but since i used 'Id' as the property name its not needed).
        public int Id { get; set; }
        [MaxLength(40)]
        [DisplayName("Category Name")]
        [Required]
        public required string Name { get; set; }
        [DisplayName("Display Order")]
        [Range(1, 100, ErrorMessage = "Display order cannot be set to over 100.")]
        public int DisplayOrder { get; set; }
    }
}
