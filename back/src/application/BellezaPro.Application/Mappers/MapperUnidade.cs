using BellezaPro.Application.Dtos;
using BellezaPro.Domain.Entities;

namespace BellezaPro.Application.Mappers
{
    public class MapperUnidade
    {
        public Unidade MapperToEntity(AddUnidadeDto addUnidadeDto)
        {
            var unidade = new Unidade(addUnidadeDto.SalaoId, addUnidadeDto.Nome);

            var endereco = new Endereco(addUnidadeDto.Logradouro, addUnidadeDto.Numero, addUnidadeDto.Complemento,
                addUnidadeDto.Bairro, addUnidadeDto.Cidade, addUnidadeDto.UF, addUnidadeDto.Cep);

            unidade.SetEndereco(endereco);

            return unidade;
        }

        public UnidadeDto MapperToDto(Unidade unidade)
        {
            return new UnidadeDto
            {
                Id = unidade.Id,
                Nome = unidade.Nome,
                SalaoId = unidade.SalaoId,
                NomeSalao = unidade.Salao.Nome,
                EnderecoId = unidade.EnderecoId,
                Ativo = unidade.Ativo,
                CriadoEm = unidade.CriadoEm.ToString("dd/MM/yyyy HH:mm:ss"),
                AtualizadoEm = unidade.AtualizadoEm?.ToString("dd/MM/yyyy HH:mm:ss"),
                Logradouro = unidade.Endereco.Logradouro,
                Numero = unidade.Endereco.Numero,
                Complemento = unidade.Endereco.Complemento,
                Bairro = unidade.Endereco.Bairro,
                Cidade = unidade.Endereco.Cidade,
                UF = unidade.Endereco.UF,
                Cep = unidade.Endereco.Cep
            };
        }

        public List<ListaUnidadeDto> MapperToListDto(List<Unidade> lstUnidades)
        {
            var lstUnidadesDto = new List<ListaUnidadeDto>();

            foreach (var item in lstUnidades)
            {
                lstUnidadesDto.Add(new ListaUnidadeDto
                {
                    Id = item.Id,
                    Nome = item.Nome,
                    NomeSalao = item.Salao.Nome,
                    Ativo = item.Ativo
                });
            }

            return lstUnidadesDto;
        }
    }
}
