using System.Security.Claims;

namespace ApiLibertadoresHAS.Extentions
{
    public static class ClaimTypesExtesion
    {
        public static int GetUserId(this ClaimsPrincipal user)
        {
            var claim = user?.FindFirst(ClaimTypes.NameIdentifier);
            
            if (claim is null || !int.TryParse(claim.Value, out int userId))
                return 0;

            return userId;
        }
    }
}
