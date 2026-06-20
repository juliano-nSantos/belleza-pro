using BellezaPro.Application.ApplicationServices.Base;
using BellezaPro.Application.Dtos;
using BellezaPro.Application.Interfaces.ApplicationServices;
using BellezaPro.Application.Interfaces.Repositories;
using BellezaPro.Application.Mappers;
using FluentValidation.Results;

namespace BellezaPro.Application.ApplicationServices
{
    public class ClienteApplicationService : Service, IClienteApplicationService
    {
        private readonly IClienteRepository _clienteRepository;
        private readonly MapperCliente _mapperCliente;

        public ClienteApplicationService(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
            _mapperCliente = new MapperCliente();
        }

        public async Task<ValidationResult> AddAsync(AddClienteDto addClienteDto)
        {
            var cliente = _mapperCliente.MapperToEntity(addClienteDto);

            if(!await _clienteRepository.AddAsync(cliente))
            {
                AddError("Erro ao cadastrar o cliente");
                return _validationResult;
            }

            return _validationResult;
        }

        public async Task<ValidationResult> DeleteAsync(int id)
        {
            if (!await _clienteRepository.DeleteAsync(id))
            {
                AddError("Erro ao excluir o cliente");
                return _validationResult;
            }

            return _validationResult;
        }

        public async Task<List<ListaClienteDto>> GetAllAsync()
        {
            var lstClientes=await _clienteRepository.GetAllAsync();

            return _mapperCliente.MapperToListDto(lstClientes);
        }

        public async Task<ClienteDto?> GetByIdAsync(int id)
        {
            var cliente = await _clienteRepository.GetByIdAsync(id);

            return cliente is null ? null : _mapperCliente.MapperToDto(cliente);
        }

        public async Task<ValidationResult> UpdateAsync(int id, UpdateClienteDto updateClienteDto)
        {
            var cliente = await _clienteRepository.GetByIdAsync(id);

            if (cliente is null)
            {
                AddError("Dados do cliente não encontrado");
                return _validationResult;
            }

            cliente.SetNome(updateClienteDto.Nome);
            cliente.SetCelular(updateClienteDto.Celular);
            cliente.SetEmail(updateClienteDto.Email);
            cliente.SetSalaoId(updateClienteDto.SalaoId);
            cliente.SetObservacao(updateClienteDto.Observacao);
            cliente.SetAtivo(updateClienteDto.Ativo);
            cliente.SetAtualizadoEm(DateTime.Now);

            if(!await _clienteRepository.UpdateAsync(cliente))
            {
                AddError("Erro ao atualizar os dados do cliente");
                return _validationResult;
            }

            return _validationResult;
        }
    }
}
