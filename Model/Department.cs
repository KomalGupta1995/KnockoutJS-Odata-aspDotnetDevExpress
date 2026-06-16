using System.Text.Json.Serialization;

namespace Odata_Implementation.Model
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        [JsonIgnore]
        public ICollection<Customer> Customers { get; set; }
    }
}
