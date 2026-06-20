using Asp.Versioning;
using BellezaPro.API.Controllers.Base;
using BellezaPro.Application.ApplicationServices;
using BellezaPro.Application.Dtos;
using BellezaPro.Application.Interfaces.ApplicationServices;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace BellezaPro.API.Controllers.V1
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    public class ClientesController : MainController
    {
        private readonly IClienteApplicationService _clienteApplicationService;

        public ClientesController(IClienteApplicationService clienteApplicationService)
        {
            _clienteApplicationService = clienteApplicationService;
        }

        [HttpGet]
        [SwaggerResponse(statusCode: 200, description: "Sucesso ao consultar todos os clientes", type: typeof(List<ListaSalaoDto>))]
        [SwaggerResponse(statusCode: 500, description: "Erro interno ao consultar os clientes", type: typeof(ValidationResult))]
        public async Task<IActionResult> Get()
        {
            var lstClientes = await _clienteApplicationService.GetAllAsync();

            return CustomResponse(lstClientes);
        }

        [HttpGet("{id}")]
        [SwaggerResponse(statusCode: 200, description: "Sucesso ao consultar o cliente por código", type: typeof(ClienteDto))]
        [SwaggerResponse(statusCode: 404, description: "Dados do cliente não encontrado")]
        [SwaggerResponse(statusCode: 500, description: "Erro interno ao consultar o cliente", type: typeof(ValidationResult))]
        public async Task<IActionResult> Get(int id)
        {
            var salao = await _clienteApplicationService.GetByIdAsync(id);

            return salao is null ? CustomNotFoundResponse() : CustomResponse(salao);
        }

        [HttpPost]
        [SwaggerResponse(statusCode: 200, description: "Sucesso ao cadastrar  o cliente", type: typeof(ValidationResult))]
        [SwaggerResponse(statusCode: 400, description: "Erro nos campos", type: typeof(ValidationResult))]
        [SwaggerResponse(statusCode: 400, description: "Erro ao cadastrar o cliente", type: typeof(ValidationResult))]
        [SwaggerResponse(statusCode: 500, description: "Erro interno ao cadastrar o cliente", type: typeof(ValidationResult))]
        public async Task<IActionResult> Post(AddClienteDto addClienteDto)
        {
            var response = await _clienteApplicationService.AddAsync(addClienteDto);

            return CustomResponse(response);
        }

        [HttpPut("{id}")]
        [SwaggerResponse(statusCode: 200, description: "Sucesso ao atualizar o cliente", type: typeof(ValidationResult))]
        [SwaggerResponse(statusCode: 400, description: "Erro nos campos", type: typeof(ValidationResult))]
        [SwaggerResponse(statusCode: 400, description: "Erro ao atualizar o cliente", type: typeof(ValidationResult))]
        [SwaggerResponse(statusCode: 500, description: "Erro interno ao atualizar o cliente", type: typeof(ValidationResult))]
        public async Task<IActionResult> Put(int id, UpdateClienteDto updateClienteDto)
        {
            var response = await _clienteApplicationService.UpdateAsync(id, updateClienteDto);

            return CustomResponse(response);
        }

        [HttpDelete("{id}")]
        [SwaggerResponse(statusCode: 204, description: "Sucesso ao excluir o cliente")]
        [SwaggerResponse(statusCode: 400, description: "Erro ao excluir o cliente", type: typeof(ValidationResult))]
        [SwaggerResponse(statusCode: 500, description: "Erro interno ao excluir o cliente", type: typeof(ValidationResult))]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _clienteApplicationService.DeleteAsync(id);

            if (response.IsValid)
                return CustomNoContentResponse();

            return CustomResponse(response);
        }
    }
}
