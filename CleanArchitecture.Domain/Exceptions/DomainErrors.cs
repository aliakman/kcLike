namespace CleanArchitecture.Domain.Exceptions;

public static class DomainErrors
{
    public static class User
    {
        public const string NullParam = "user_param_null";
        public const string InvalidFirstName = "user_invalid_firstname";
        public const string InvalidLength = "user_invalid_length";
        public const string InvalidFormat = "user_invalid_format";
        //public const string NameCannotBeChanged = "user_name_immutable";
        //public const string PasswordSameAsName = "user_password_weak_similarity";
    }

    public static class Role
    {
        public const string NullParam = "role_param_null";
        public const string InvalidFormat = "user_invalid_format";
        public const string InvalidLength = "user_invalid_length";
    }

    public static class RefreshToken
    {
        public const string NullParam = "refreshToken_param_null";
        public const string InvalidParam = "refreshToken_invalid_param";
        public const string InvalidFormat = "refreshToken_invalid_format";
        public const string InvalidLength = "refreshToken_invalid_length";
    }
}