using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace NormalMvc5.Models
{
    public class Address
    {
        [Key]
        public int Id { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public int EmpId { get; set; }
        [ForeignKey("EmpId")]
        [JsonIgnore]
        public Employee? Employee { get; set; }
    }
}
