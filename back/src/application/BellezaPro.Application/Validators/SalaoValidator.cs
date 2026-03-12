using BellezaPro.Application.Dtos;
using BellezaPro.Shared.Extensions;
using BellezaPro.Shared.Helpers;
using FluentValidation;

namespace BellezaPro.Application.Validators
{
    public class SalaoValidator : AbstractValidator<AddSalaoDto>
    {
        public SalaoValidator()
        {
            RuleFor(x => x.Nome).NotEmpty().WithMessage("Nome é de preenchimento obrigatório")
                .Length(3, 100).WithMessage("Nome deve ter entre 3 e 100 caracteres");

            RuleFor(x => x.NomeFantasia).NotEmpty().WithMessage("NomeFantasia é de preenchimento obrigatório")
                .Length(3, 100).WithMessage("NomeFantasia deve ter entre 3 e 100 caracteres");

            RuleFor(x => x.Cnpj).NotEmpty().WithMessage("CNPJ é de preenchimento obrigatório")
                .Must(ValidarCnpj).WithMessage("CNPJ inválido");

            RuleFor(x => x.Email).NotEmpty().WithMessage("Email é de preenchimento obrigatório")
                .EmailAddress().WithMessage("Email inválido")
                .Length(5, 100).WithMessage("Email deve ter entre 5 e 100 caracteres");

            RuleFor(x => x.Telefone).Must(TelefoneValido)                
                .When(x => x.Telefone.NotIsNullOrEmpty()).WithMessage("Telefone inválido.");

        }

        private bool ValidarCnpj(string cnpj)
        {
            if(cnpj.IsNullOrEmpty())
                return false;

            return cnpj.IsValidCnpj();
        }

        private bool TelefoneValido(string? telefone)
        {
            var numeros = telefone.SomenteNumeros();

            if (numeros.Length != 10 && numeros.Length != 11)
                return false;

            if(numeros.StartsWith("0"))
                return true;

            return true;
        }

    }
}
