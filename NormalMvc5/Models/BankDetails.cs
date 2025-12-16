using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace NormalMvc5.Models
{
    public class BankDetails
    {
        [Key]
        public int Id { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public int AccountNo { get; set; }
        public  int IFSCCode { get; set; }
        public int EmpId { get; set; }
        [ForeignKey("EmpId")]
        [JsonIgnore]
        public Employee? Employee { get; set; }

    }
}
