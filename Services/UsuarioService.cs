using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using minimal.Context;
using minimal.Interfaces;
using minimal.Model;

namespace minimal.Services
{
    public class UsuarioService : IUsuarioServices
    {

        private readonly AppDbContext appDbContext;


        public UsuarioService(AppDbContext _appDbContext)
        {
            this.appDbContext = _appDbContext;
        }

        public Usuario? Login(LoginDTO loginDTO)
        {
            var adm = appDbContext.usuarios.Where(a => a.Email == loginDTO.Email && a.Senha == loginDTO.Senha).FirstOrDefault();
            return adm;
        }
    }
}
