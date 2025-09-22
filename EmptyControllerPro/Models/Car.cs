using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmptyControllerPro.Models
{
    public class Car
    {
        [Key]
        public int CarId { get; set; }
        public string Name { get; set; }   
        public decimal Price { get; set; }
        public int Year { get; set; }
        [ForeignKey("ManufacturerId")]
        public int? ManufacturerId { get; set; } 
        //Navigation property
        public Manufacturer? Manufacturer { get; set; }

    }// ttemptign jfnvjnvj;nvvnn
    // ttemptign jfnvjnvj;nvvnn
}
