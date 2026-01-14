using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using minimal.Model;

namespace minimal.Interfaces
{
    public interface IVeiculo
    {
        List<Veiculo> Todos(int pag = 1, string? nome = null, string? marca = null);

        Veiculo? BuscarPorId(int id);
        void Incluir(Veiculo veiculo);
        void Atualizar(Veiculo veiculo);
        void Apagar(Veiculo veiculo);
    }
}
