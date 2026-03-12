using FluentValidation.Results;

namespace BellezaPro.Application.ApplicationServices.Base
{
    public abstract class Service
    {
        protected ValidationResult _validationResult;

        protected Service()
        {
            _validationResult = new ValidationResult();
        }

        protected void AddError(string errorMessage)
        {
            _validationResult.Errors.Add(new ValidationFailure(string.Empty, errorMessage));
        }        
    }
}
