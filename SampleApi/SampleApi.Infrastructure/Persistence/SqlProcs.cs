namespace SampleApi.Infrastructure.Persistence;

internal static class SqlProcs
{
    public static class Identity
    {
        // Users
        public const string UserInsert = "[identity].[User_Insert]";
        public const string UserDelete = "[identity].[User_Delete]";
        public const string UserSelectById = "[identity].[User_SelectById]";
        public const string UserSelectByUsername = "[identity].[User_SelectByUsername]";
        public const string UserUpdate = "[identity].[User_Update]";

        // Audit
        public const string AuditLogInsert = "[identity].[AuditLog_Insert]";

        // Refresh tokens
        public const string RefreshTokenInsert = "[identity].[RefreshToken_Insert]";
        public const string RefreshTokenGetByHash = "[identity].[RefreshToken_GetByHash]";
        public const string RefreshTokenMarkRotated = "[identity].[RefreshToken_MarkRotated]";
        public const string RefreshTokenRevokeByHash = "[identity].[RefreshToken_RevokeByHash]";
        public const string RefreshTokenRevokeAllForUser = "[identity].[RefreshToken_RevokeAllForUser]";

        // Action tokens
        public const string ActionTokenInsert = "[identity].[ActionToken_Insert]";
        public const string ActionTokenConsume = "[identity].[ActionToken_Consume]";
    }
}