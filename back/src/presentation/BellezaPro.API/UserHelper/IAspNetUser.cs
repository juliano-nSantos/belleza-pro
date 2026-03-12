namespace BellezaPro.API.UserHelper
{
    public interface IAspNetUser
    {
        string Name { get; }
        string ShortName { get; }
        int UserId();
        string GetUserName();
        string GetUserEmail();
        string GetUserRole();
        bool IsAuthenticated();
        IEnumerable<object> GetClaims();
    }
}
