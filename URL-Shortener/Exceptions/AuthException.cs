namespace URL_Shortener.Exceptions
{
    public class AuthException : Exception
    {
        public string Email { get; }

        public AuthException(string email) => Email = email;

        public AuthException(string email, string? message) : base(message)
            => Email = email;
    }
}
