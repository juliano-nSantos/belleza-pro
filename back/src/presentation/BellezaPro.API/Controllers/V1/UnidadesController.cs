using Asp.Versioning;
using BellezaPro.API.Controllers.Base;
using BellezaPro.Application.ApplicationServices;
using BellezaPro.Application.Dtos;
using BellezaPro.Application.Interfaces.ApplicationServices;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace BellezaPro.API.Controllers.V1
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    public class UnidadesController : MainController
    {
        private readonly IUnidadeApplicationService _unidadeApplicationService;

        public UnidadesController(IUnidadeApplicationService unidadeApplicationService)
        {
            _unidadeApplicationService = unidadeApplicationService;
        }

        [HttpGet]
        [SwaggerResponse(statusCode: 200, description: "Sucesso ao consultar todas as unidades de salões", type: typeof(List<ListaUnidadeDto>))]
        [SwaggerResponse(statusCode: 500, description: "Erro interno ao consultar as unidades de salões", type: typeof(ValidationResult))]
        public async Task<IActionResult> Get()
        {
            var lstUnidades = await _unidadeApplicationService.GetAllAsync();

            return CustomResponse(lstUnidades);
        }

        [HttpGet("{id}")]
        [SwaggerResponse(statusCode: 200, description: "Sucesso ao consultar a unidade de salão por código", type: typeof(UnidadeDto))]
        [SwaggerResponse(statusCode: 404, description: "Dados da unidade de salão não encontrado")]
        [SwaggerResponse(statusCode: 500, description: "Erro interno ao consultar a unidade de salão", type: typeof(ValidationResult))]
        public async Task<IActionResult> Get(int id)
        {
            var unidade = await _unidadeApplicationService.GetByIdAsync(id);

            return unidade is null ? CustomNotFoundResponse() : CustomResponse(unidade);
        }

        [HttpPost]
        [SwaggerResponse(statusCode: 200, description: "Sucesso ao cadastrar a unidade de salão", type: typeof(ValidationResult))]
        [SwaggerResponse(statusCode: 400, description: "Erro nos campos", type: typeof(ValidationResult))]
        [SwaggerResponse(statusCode: 400, description: "Erro ao cadastrar a unidade de salão", type: typeof(ValidationResult))]
        [SwaggerResponse(statusCode: 500, description: "Erro interno ao cadastrar a unidade de salão", type: typeof(ValidationResult))]
        public async Task<IActionResult> Post(AddUnidadeDto addUnidadeDto)
        {
            var response = await _unidadeApplicationService.AddAsync(addUnidadeDto);

            return CustomResponse(response);
        }

        [HttpPut("{id}")]
        [SwaggerResponse(statusCode: 200, description: "Sucesso ao atualizar a unidade do salão", type: typeof(ValidationResult))]
        [SwaggerResponse(statusCode: 400, description: "Erro nos campos", type: typeof(ValidationResult))]
        [SwaggerResponse(statusCode: 400, description: "Erro ao atualizar a unidade do salão", type: typeof(ValidationResult))]
        [SwaggerResponse(statusCode: 500, description: "Erro interno ao atualizar a unidade do salão", type: typeof(ValidationResult))]
        public async Task<IActionResult> Put(int id, UpdateUnidadeDto updateUnidadeDto)
        {
            var response = await _unidadeApplicationService.UpdateAsync(id, updateUnidadeDto);

            return CustomResponse(response);
        }

        [HttpDelete("{id}")]
        [SwaggerResponse(statusCode: 204, description: "Sucesso ao excluir a unidade do salão")]
        [SwaggerResponse(statusCode: 400, description: "Erro ao excluir a unidade do salão", type: typeof(ValidationResult))]
        [SwaggerResponse(statusCode: 500, description: "Erro interno ao excluir a unidade do salão", type: typeof(ValidationResult))]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _unidadeApplicationService.DeleteAsync(id);

            if (response.IsValid)
                return CustomNoContentResponse();

            return CustomResponse(response);
        }
    }
}
