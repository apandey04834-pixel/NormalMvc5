namespace NormalMvc5.Dtos
{
    public class BankDetailsDto
    {
        public int Id { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public int AccountNo { get; set; }
        public int IFSCCode { get; set; }
    }
}
