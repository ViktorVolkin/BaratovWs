namespace Contracts.Constants;

public static class ErrorCodes
{
    public const string VALIDATION_ERROR = "VALIDATION_ERROR";
    public const string USER_ALREADY_EXISTS = "USER_ALREADY_EXISTS";
    public const string USER_NOT_FOUND = "USER_NOT_FOUND";
    public const string INVALID_CREDENTIALS = "INVALID_CREDENTIALS";
    public const string UNAUTHORIZED = "UNAUTHORIZED";
    public const string SESSION_INVALID_OR_EXPIRED = "SESSION_INVALID_OR_EXPIRED";
    public const string NO_REFRESH_TOKEN = "NO_REFRESH_TOKEN";
    public const string NO_TOKEN_PROVIDED = "NO_TOKEN_PROVIDED";
    public const string INTERNAL_SERVER_ERROR = "INTERNAL_SERVER_ERROR";
    public const string CHAT_NOT_FOUND = "CHAT_NOT_FOUND";
    public const string FORBIDDEN = "FORBIDDEN";
    public const string NETWORK_ERROR = "NETWORK_ERROR";
    public const string FILE_TOO_LARGE = "FILE_TOO_LARGE";
    public const string ALREADY_BUSY = "ALREADY_BUSY";
    public const string INVALID_FILE_TYPE = "INVALID_FILE_TYPE";
    public const string IN_GROUP_MUST_BE_MORE_THAN_ONE_PERSON = "IN_GROUP_MUST_BE_MORE_THAN_ONE_PERSON";
    public const string CHAT_MEMBER_NOT_FOUND = "CHAT_MEMBER_NOT_FOUND";
    public const string IN_PRIVATE_CHAT_CANT_BE_MORE_THAN_2_PEOPLE = "IN_PRIVATE_CHAT_CANT_BE_MORE_THAN_2_PEOPLE";
    public const string CHAT_ALREADY_EXISTS = "CHAT_ALREADY_EXISTS";
    public const string USER_ALREADY_IN_CHAT = "USER_ALREADY_IN_CHAT";
    public const string MESSAGE_NOT_FOUND = "MESSAGE_NOT_FOUND";
}
