using Application.models;
using Application.models.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Data.Interfaces
{
    public interface ICustomAuthenticationService
    {
        TokenResponse Authenticate(AuthenticationDTO authenticationRequest);
    }
}
