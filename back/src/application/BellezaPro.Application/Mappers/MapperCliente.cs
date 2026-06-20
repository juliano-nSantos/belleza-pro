using BellezaPro.Application.Dtos;
using BellezaPro.Domain.Entities;

namespace BellezaPro.Application.Mappers
{
    public class MapperCliente
    {
        public Cliente MapperToEntity(AddClienteDto addClienteDto)
        {
            return new Cliente(addClienteDto.Nome, addClienteDto.Celular, addClienteDto.Email, addClienteDto.Cpf,
                Convert.ToDateTime(addClienteDto.DataNascimento), addClienteDto.SalaoId, null, addClienteDto.Observacao);
        }

        public ClienteDto MapperToDto(Cliente cliente)
        {
            return new ClienteDto
            {
                Id = cliente.Id,
                Nome = cliente.Nome,
                Celular = cliente.Celular,
                Email = cliente.Email,
                Cpf = cliente.Cpf,
                DataNascimento = cliente.DataNascimento.ToString("dd/MM/yyyy"),
                SalaoId = cliente.SalaoId,
                NomeSalao = cliente.Salao?.NomeFantasia,
                Observacao = cliente.Observacao,
                Ativo = cliente.Ativo,
                CriadoEm = cliente.CriadoEm.ToString("dd/MM/yyyy HH:mm:ss"),
                AtualizadoEm = cliente?.AtualizadoEm?.ToString("dd/MM/yyyy HH:mm:ss")
            };
        }

        public List<ListaClienteDto> MapperToListDto(List<Cliente> lstClientes)
        {
            var lstClientesDto = new List<ListaClienteDto>();

            foreach (var item in lstClientes)
            {
                lstClientesDto.Add(new ListaClienteDto
                {
                    Id = item.Id,
                    Nome = item.Nome,
                    Email = item.Email,
                    NomeSalao = item.Salao?.NomeFantasia,
                    Ativo = item.Ativo
                });
            }

            return lstClientesDto;
        }
    }
}
