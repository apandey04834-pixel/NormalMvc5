namespace NormalMvc5.CustomException
{
    public class UserExistException:Exception
    {
        public UserExistException(string Message):base(Message) 
        {
            
        }
    }
}
