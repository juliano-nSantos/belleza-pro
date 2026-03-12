using BellezaPro.Application.ApplicationServices.Base;
using BellezaPro.Application.Dtos;
using BellezaPro.Application.Interfaces.ApplicationServices;
using BellezaPro.Application.Interfaces.Repositories;
using BellezaPro.Application.Mappers;
using FluentValidation.Results;

namespace BellezaPro.Application.ApplicationServices
{
    public class SalaoApplicationService : Service, ISalaoApplicationService
    {
        private readonly ISalaoRepository _salaoRepository;
        private readonly MapperSalao _mapperSalao;

        public SalaoApplicationService(ISalaoRepository salaoRepository)
        {
            _salaoRepository = salaoRepository;
            _mapperSalao = new MapperSalao();
        }

        public async Task<ValidationResult> AddAsync(AddSalaoDto addSalaoDto)
        {
            var salao = _mapperSalao.MapperToEntity(addSalaoDto);

            if(!await _salaoRepository.AddAsync(salao))
            {
                AddError("Erro ao cadastrar o salão");
                return _validationResult;
            }

            return _validationResult;
        }

        public async Task<ValidationResult> DeleteAsync(int id)
        {
            if(!await _salaoRepository.DeleteAsync(id))
            {
                AddError("Erro ao excluir o salão");
                return _validationResult;
            }

            return _validationResult;
        }

        public async Task<List<ListaSalaoDto>> GetAllAsync()
        {
            var lstSaloes = await _salaoRepository.GetAllAsync();

            return _mapperSalao.MapperToListDto(lstSaloes);
        }

        public async Task<SalaoDto?> GetByIdAsync(int id)
        {
            var salao = await _salaoRepository.GetByIdAsync(id);

            return salao is null ? null : _mapperSalao.MapperToDto(salao);
        }

        public async Task<ValidationResult> UpdateAsync(int id, UpdateSalaoDto updateSalaoDto)
        {
            var salao = await _salaoRepository.GetByIdAsync(id);

            if(salao is null)
            {
                AddError("Dados do salão não encontrado");
                return _validationResult;
            }

            salao.SetNomeFantasia(updateSalaoDto.NomeFantasia);
            salao.SetEmail(updateSalaoDto.Email);
            salao.SetTelefone(updateSalaoDto.Telefone);
            salao.SetAtivo(updateSalaoDto.Ativo);
            salao.SetAtualizadoEm(DateTime.Now);

            if(!await _salaoRepository.UpdateAsync(salao))
            {
                AddError("Erro ao atualizar os dados do salão");
                return _validationResult;
            }

            return _validationResult;
        }
    }
}
