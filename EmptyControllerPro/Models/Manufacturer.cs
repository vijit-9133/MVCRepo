using System.ComponentModel.DataAnnotations;

namespace EmptyControllerPro.Models
{
    public class Manufacturer
    {
        [Key]
        public int ManufacturerId { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }
        //Navigation property

        public ICollection<Car>? Cars { get; set; }
    }
}
