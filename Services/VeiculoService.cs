using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using minimal.Interfaces;
using minimal.Model;
using minimal.Context;
using Microsoft.EntityFrameworkCore;

namespace minimal.Services
{
    public class VeiculoService : IVeiculo
    {

        private readonly AppDbContext appDbContext;

        public VeiculoService(AppDbContext _appDbContext)
        {
            this.appDbContext = _appDbContext;
        }




        public void Apagar(Veiculo veiculo)
        {
            appDbContext.veiculos.Remove(veiculo);
            appDbContext.SaveChanges();
        }

        public void Atualizar(Veiculo veiculo)
        {
            appDbContext.veiculos.Update(veiculo);
        }

        public Veiculo? BuscarPorId(int id)
        {
            return appDbContext.veiculos.Where(v => v.Id == id).FirstOrDefault();
        }

        public void Incluir(Veiculo veiculo)
        {
            appDbContext.veiculos.Add(veiculo);
            appDbContext.SaveChanges();
        }

        public List<Veiculo> Todos(int pag = 1, string? nome = null, string? marca = null)
        {
            var query = appDbContext.veiculos.AsQueryable();
            if (!string.IsNullOrEmpty(nome)) // Se NÃO for Null ou Empty, ou seja, se houver um valor no campo nome realizara a pesquisa
            {
                query = query.Where(v => EF.Functions.Like(v.Nome.ToLower(), $"%{nome}%"));
            }

            int itensPorPagina = 10;

            query = query.Skip((pag - 1) * itensPorPagina).Take(itensPorPagina);

            return query.ToList();
        }
    }
}
