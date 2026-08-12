namespace OtechFlow.E2ETests;

public static class TestConfig
{
    public const string BaseUrl = "http://localhost:5266";

    public static class Users
    {
        public const string Password = "OtechFlow1!";

        public const string Admin     = "admin@otech.edu";
        public const string Manager   = "manager@otech.edu";
        public const string Approver  = "approver@otech.edu";
        public const string Requester = "requester@otech.edu";
    }
}
