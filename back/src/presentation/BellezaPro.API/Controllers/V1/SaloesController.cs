using Asp.Versioning;
using BellezaPro.API.Controllers.Base;
using BellezaPro.Application.Dtos;
using BellezaPro.Application.Interfaces.ApplicationServices;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace BellezaPro.API.Controllers.V1
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    public class SaloesController : MainController
    {
        private readonly ISalaoApplicationService _salaoApplicationService;

        public SaloesController(ISalaoApplicationService salaoApplicationService)
        {
            _salaoApplicationService = salaoApplicationService;
        }

        [HttpGet]
        [SwaggerResponse(statusCode: 200, description: "Sucesso ao consultar todos os salões", type: typeof(List<ListaSalaoDto>))]
        [SwaggerResponse(statusCode: 500, description: "Erro interno ao consultar os salões", type: typeof(ValidationResult))]
        public async Task<IActionResult> Get()
        {
            var lstSaloes = await _salaoApplicationService.GetAllAsync();

            return CustomResponse(lstSaloes);
        }

        [HttpGet("{id}")]
        [SwaggerResponse(statusCode: 200, description: "Sucesso ao consultar o salão por código", type: typeof(SalaoDto))]
        [SwaggerResponse(statusCode: 404, description: "Dados do salão não encontrado")]
        [SwaggerResponse(statusCode: 500, description: "Erro interno ao consultar o salão", type: typeof(ValidationResult))]
        public async Task<IActionResult> Get(int id)
        {
            var salao = await _salaoApplicationService.GetByIdAsync(id);

            return salao is null ? CustomNotFoundResponse() : CustomResponse(salao);
        }

        [HttpPost]
        [SwaggerResponse(statusCode: 200, description: "Sucesso ao cadastrar  o salão", type: typeof(ValidationResult))]
        [SwaggerResponse(statusCode: 400, description: "Erro nos campos", type: typeof(ValidationResult))]
        [SwaggerResponse(statusCode: 400, description: "Erro ao cadastrar o salão", type: typeof(ValidationResult))]
        [SwaggerResponse(statusCode: 500, description: "Erro interno ao cadastrar o modulo", type: typeof(ValidationResult))]
        public async Task<IActionResult> Post(AddSalaoDto addSalaoDto)
        {
            var response = await _salaoApplicationService.AddAsync(addSalaoDto);

            return CustomResponse(response);
        }

        [HttpPut("{id}")]
        [SwaggerResponse(statusCode: 200, description: "Sucesso ao atualizar o salão", type: typeof(ValidationResult))]
        [SwaggerResponse(statusCode: 400, description: "Erro nos campos", type: typeof(ValidationResult))]
        [SwaggerResponse(statusCode: 400, description: "Erro ao atualizar o salão", type: typeof(ValidationResult))]
        [SwaggerResponse(statusCode: 500, description: "Erro interno ao atualizar o salão", type: typeof(ValidationResult))]
        public async Task<IActionResult> Put(int id, UpdateSalaoDto updateSalaoDto)
        {
            var response = await _salaoApplicationService.UpdateAsync(id, updateSalaoDto);

            return CustomResponse(response);
        }

        [HttpDelete("{id}")]
        [SwaggerResponse(statusCode: 204, description: "Sucesso ao excluir o salão")]
        [SwaggerResponse(statusCode: 400, description: "Erro ao excluir o salão", type: typeof(ValidationResult))]
        [SwaggerResponse(statusCode: 500, description: "Erro interno ao excluir o salão", type: typeof(ValidationResult))]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _salaoApplicationService.DeleteAsync(id);

            if (response.IsValid)
                return CustomNoContentResponse();

            return CustomResponse(response);
        }
    }
}
 