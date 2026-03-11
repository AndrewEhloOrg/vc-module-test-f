namespace AndrewEhloOrg.TestF.Core;

public static class ModuleConstants
{
    public static class Security
    {
        public static class Permissions
        {
            public const string Create = "test-f:create";
            public const string Read = "test-f:read";
            public const string Update = "test-f:update";
            public const string Delete = "test-f:delete";

            public static string[] AllPermissions { get; } =
            [
                Create,
                Read,
                Update,
                Delete,
            ];
        }
    }
}
