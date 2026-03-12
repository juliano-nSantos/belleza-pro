using BellezaPro.Application.Dtos;
using BellezaPro.Domain.Entities;
using BellezaPro.Shared.Helpers;

namespace BellezaPro.Application.Mappers
{
    public class MapperSalao
    {
        public Salao MapperToEntity(AddSalaoDto addSalaoDto)
        {
            var salao = new Salao(addSalaoDto.Nome, addSalaoDto.NomeFantasia, addSalaoDto.Cnpj.SomenteNumeros(), addSalaoDto.Email, addSalaoDto.Telefone.SomenteNumeros());

            return salao;
        }

        public SalaoDto MapperToDto(Salao salao)
        {
            return new SalaoDto
            {
                Id = salao.Id,
                Nome = salao.Nome,
                NomeFantasia = salao.NomeFantasia,
                Cnpj = salao.Cnpj,
                Email = salao.Email,
                Telefone = salao.Telefone,
                Ativo = salao.Ativo,
                CriadoEm = salao.CriadoEm.ToString("dd/MM/yyyy HH:mm:ss"),
                AtualizadoEm = salao.AtualizadoEm?.ToString("dd/MM/yyyy HH:mm:ss")
            };
        }

        public List<ListaSalaoDto> MapperToListDto(List<Salao> lstSaloes)
        {
            var lstSaloesDto = new List<ListaSalaoDto>();

            foreach (var item in lstSaloes)
            {
                lstSaloesDto.Add(new ListaSalaoDto
                {
                    Id = item.Id,
                    NomeFantasia = item.NomeFantasia,
                    Cnpj = item.Cnpj,
                    Email = item.Email,
                    Ativo = item.Ativo
                });
            }

            return lstSaloesDto;
        }
    }
}
