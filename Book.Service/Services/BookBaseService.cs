using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Book.Common.Exceptions;
using Book.DB.Enums;
using Book.Utils;
using System.Security.Claims;

namespace Book.Service.Services;

public class BookBaseService
{
    public readonly IHttpContextAccessor HttpContextAccessor;
    public BookBaseService(IHttpContextAccessor contextAccessor)
    {
        HttpContextAccessor = contextAccessor;
    }
    public bool IsAuthenticated
    {
        get
        {
            var res = false;
            try
            {
                if (HttpContextAccessor.HttpContext.User.Identity != null)
                    res = HttpContextAccessor.HttpContext.User.Identity.IsAuthenticated;
                else
                    res = false;
            }
            catch
            {
                res = false;
            }
            return res;
        }
    }

    public Guid GetUserId()
    {
        var id = HttpContextAccessor.HttpContext.User.Claims.Where(x => x.Type == "UserId").FirstOrDefault();
        if (id == null)
        {
            throw new BaseException("User Claims Error", 403, new ErrorResponse("User Claims Error", 403, "User Claims Error"));
        }
        return new Guid(id.Value.ToString());
    }

 


        public bool CheckUserRole(params UserRole[] allowRoles)
        {
            var roleClaim = HttpContextAccessor.HttpContext?.User.Claims
                .FirstOrDefault(x => x.Type == ClaimTypes.Role);

            if (roleClaim == null || !Enum.TryParse(roleClaim.Value, out UserRole userRole))
            {
                throw new BaseException("User Role Error", 403,
                    new ErrorResponse("User Role Error", 403, "User does not have a role assigned"));
            }

            return allowRoles.Any(role => (userRole & role) == role);
        }


}
