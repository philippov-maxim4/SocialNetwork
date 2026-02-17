namespace SocialNetwork.BLL;

public class UserExistsException : Exception
{
    public UserExistsException(string message) : base(message) { }
}

public class EmailInvalidException : Exception
{
    public EmailInvalidException(string message) : base(message) { }
}

public class PasswordInvalidException : Exception
{
    public PasswordInvalidException(string message) : base(message) { }
}

public class DataBaseException : Exception
{
    public DataBaseException(string message) : base(message) { }
}

public class UserNotFoundException : Exception
{
    public UserNotFoundException(string message) : base(message) { }
}

public class WrongPasswordException : Exception
{
    public WrongPasswordException(string message) : base(message) { }
}

public class MessageIsTooLongException : Exception { }

public class FriendNotFound : Exception { }