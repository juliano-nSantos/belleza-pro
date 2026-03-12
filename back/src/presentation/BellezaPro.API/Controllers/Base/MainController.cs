using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;

namespace BellezaPro.API.Controllers.Base
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class MainController : Controller
    {
        protected ValidationResult _validationResult;

        protected MainController()
        {
            _validationResult = new ValidationResult();
        }

        protected ActionResult CustomResponse(object? result = null)
        {
            if (ValidOperation())
            {
                return Ok(result);
            }

            return BadRequest(result);
        }

        protected ActionResult CustomResponse(ValidationResult validationResult)
        {
            if (validationResult.IsValid)
                return Ok(validationResult);

            return BadRequest(validationResult);
        }

        protected ActionResult CustomResponse(List<string> errors)
        {
            foreach (var error in errors)
            {
                AddErrorToStack(error);
            }

            return CustomResponse();
        }

        protected ActionResult CustomResponse(string error)
        {
            AddErrorToStack(error);

            return CustomResponse();
        }

        protected ActionResult CustomNotFoundResponse()
        {
            return NotFound("Dados não encontrado");
        }

        protected ActionResult CustomNoContentResponse()
        {
            return NoContent();
        }

        protected ActionResult CustomInternalServerError(object? result = null)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, result);
        }

        protected ActionResult CustomInternalServerError()
        {
            if (!ValidOperation())
                return StatusCode(StatusCodes.Status500InternalServerError, _validationResult);

            AddErrorToStack("Erro generico ao registrar o pedido");

            return StatusCode(StatusCodes.Status500InternalServerError, _validationResult);
        }

        protected bool ValidOperation()
        {
            return _validationResult.IsValid;
        }

        protected void AddErrorToStack(string error)
        {
            _validationResult.Errors.Add(new ValidationFailure("", error));
        }

        protected void AddErrorToStack(string key, string error)
        {
            _validationResult.Errors.Add(new ValidationFailure(key, error));
        }
    }
}
