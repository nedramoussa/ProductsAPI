using System.ComponentModel.DataAnnotations.Schema;

namespace OrdersAPI
{
    public class Product
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
