using BellezaPro.Application.ApplicationServices.Base;
using BellezaPro.Application.Dtos;
using BellezaPro.Application.Interfaces.ApplicationServices;
using BellezaPro.Application.Interfaces.Repositories;
using BellezaPro.Application.Mappers;
using BellezaPro.Domain.Entities;
using FluentValidation.Results;

namespace BellezaPro.Application.ApplicationServices
{
    public class UnidadeApplicationService : Service, IUnidadeApplicationService
    {
        private readonly IUnidadeRepository _unidadeRepository;
        private readonly MapperUnidade _mapperUnidade;

        public UnidadeApplicationService(IUnidadeRepository unidadeRepository)
        {
            _unidadeRepository = unidadeRepository;
            _mapperUnidade = new MapperUnidade();
        }

        public async Task<ValidationResult> AddAsync(AddUnidadeDto addUnidadeDto)
        {
            var unidade = _mapperUnidade.MapperToEntity(addUnidadeDto);

            if(!await _unidadeRepository.AddAsync(unidade))
            {
                AddError("Erro ao cadastrar a unidade do salão");
                return _validationResult;
            }

            return _validationResult;
        }

        public async Task<ValidationResult> DeleteAsync(int id)
        {
            if (!await _unidadeRepository.DeleteAsync(id))
            {
                AddError("Erro ao excluir a unidade do salão");
                return _validationResult;
            }

            return _validationResult;
        }

        public async Task<List<ListaUnidadeDto>> GetAllAsync()
        {
            var lstUnidades = await _unidadeRepository.GetAllAsync();

            return _mapperUnidade.MapperToListDto(lstUnidades);
        }

        public async Task<UnidadeDto?> GetByIdAsync(int id)
        {
            var unidade = await _unidadeRepository.GetByIdAsync(id);

            return unidade is null ? null : _mapperUnidade.MapperToDto(unidade);
        }

        public async Task<ValidationResult> UpdateAsync(int id, UpdateUnidadeDto updateUnidadeDto)
        {
            var unidade = await _unidadeRepository.GetByIdAsync(id);

            if (unidade is null)
            {
                AddError("Dados da unidade do salão não encontrado");
                return _validationResult;
            }

            unidade.SetNome(updateUnidadeDto.Nome);
            unidade.SetAtivo(updateUnidadeDto.Ativo);
            unidade.SetAtualizadoEm(DateTime.Now);

            unidade.Endereco.SetLogradouro(updateUnidadeDto.Logradouro);
            unidade.Endereco.SetNumero(updateUnidadeDto.Numero);
            unidade.Endereco.SetComplemento(updateUnidadeDto.Complemento);
            unidade.Endereco.SetBairro(updateUnidadeDto.Bairro);
            unidade.Endereco.SetCidade(updateUnidadeDto.Cidade);
            unidade.Endereco.SetUf(updateUnidadeDto.UF);
            unidade.Endereco.SetCep(updateUnidadeDto.Cep);
            
            if (!await _unidadeRepository.UpdateAsync(unidade))
            {
                AddError("Erro ao atualizar os dados da unidade do salão");
                return _validationResult;
            }

            return _validationResult;
        }
    }
}
