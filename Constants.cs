using System.Security.Claims;

namespace SharedLibrary
{
    public sealed class SqlErrorCodes
    {
        public const int UniqueVoilation = 2601;

        public const int ForeignKeyVoilation = 547;

        public const int PrimaryKeyVoilation = 262778;
    }


    public sealed class AppClaimTypes
    {
        public const string UserId = nameof(UserId);

        public const string Role = ClaimTypes.Role;

        public const string Name = nameof(Name);

        public const string Username = nameof(Username);

        public const string Email = nameof(Email);

        public const string Permission = nameof(Permission);

        public const string RequiredPermission = nameof(RequiredPermission);
    }
}
