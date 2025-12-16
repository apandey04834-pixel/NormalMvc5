namespace NormalMvc5.CustomException
{
    public class NotFoundException:Exception
    {
        public NotFoundException(string Message):base(Message) { }
        
    }
}
