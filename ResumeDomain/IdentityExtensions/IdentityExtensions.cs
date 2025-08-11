using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Resume.Domain.IdentityExtensions
{
    public static class IdentityExtensions
    {
        public static long GetUserId(this ClaimsPrincipal claimsPrincipal)
        {
            if (claimsPrincipal == null)
            {
                return default;
            }

            string? userId = claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return string.IsNullOrEmpty(userId) ? default : long.Parse(userId);
        }


        public static long GetUserId(this IPrincipal principal)
        {
            if (principal == null)
            {
                return default;
            }

            var user = (ClaimsPrincipal)principal;

            return user.GetUserId();
        }
    }
}
