namespace BellezaPro.Application.Dtos
{
    public record SalaoDto
    {
        public int Id { get; init; }
        public string Nome { get; init; }
        public string NomeFantasia { get; init; }
        public string Cnpj { get; init; }
        public string Email { get; init; }
        public string Telefone { get; init; }
        public bool Ativo { get; init; }
        public string CriadoEm { get; init; }
        public string? AtualizadoEm { get; init; }        
    }

    public record AddSalaoDto
    {
        public string Nome { get; init; }
        public string NomeFantasia { get; init; }
        public string Cnpj { get; init; }
        public string Email { get; init; }
        public string Telefone { get; init; }
    }

    public record UpdateSalaoDto
    {
        public string Nome { get; init; }
        public string NomeFantasia { get; init; }
        public string Cnpj { get; init; }
        public string Email { get; init; }
        public string Telefone { get; init; }
        public bool Ativo { get; init; }
    }

    public record ListaSalaoDto
    {
        public int Id { get; init; }
        public string NomeFantasia { get; init; }
        public string Cnpj { get; init; }
        public string Email { get; init; }
        public bool Ativo { get; init; }
    }
}
