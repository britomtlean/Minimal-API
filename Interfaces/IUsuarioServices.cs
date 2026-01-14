using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using minimal.Model;

namespace minimal.Interfaces
{
    public interface IUsuarioServices
    {
        Usuario? Login(LoginDTO login);
    }
}
