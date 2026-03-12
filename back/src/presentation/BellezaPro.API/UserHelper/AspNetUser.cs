
using BellezaPro.API.Extensions;

namespace BellezaPro.API.UserHelper
{
    public class AspNetUser : IAspNetUser
    {
        private readonly IHttpContextAccessor _contextAccessor;

        public AspNetUser(IHttpContextAccessor contextAccessor)
        {
            _contextAccessor = contextAccessor;
        }

        public string Name => _contextAccessor.HttpContext?.User?.Identity?.Name ?? string.Empty;

        public string ShortName => IsAuthenticated() ? _contextAccessor.HttpContext?.User.GetNomeCurto() : Name;

        public IEnumerable<object> GetClaims()
        {
            return _contextAccessor.HttpContext?.User?.Claims.Select(c => new { c.Type, c.Value }).ToList() ?? Enumerable.Empty<object>();
        }

        public string GetUserEmail()
        {
            return IsAuthenticated() ? _contextAccessor.HttpContext?.User?.GetUserEmail() : string.Empty;
        }

        public string GetUserName()
        {
            return IsAuthenticated() ? _contextAccessor.HttpContext?.User?.GetUserName() : string.Empty;
        }

        public string GetUserRole()
        {
            return IsAuthenticated() ? _contextAccessor.HttpContext?.User.GetUserRole() : string.Empty;
        }

        public bool IsAuthenticated()
        {
            return _contextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
        }

        public int UserId()
        {
            var userId = IsAuthenticated() ? _contextAccessor.HttpContext?.User?.GetUserId() : 0;

            return userId ?? 0;
        }
    }
}
