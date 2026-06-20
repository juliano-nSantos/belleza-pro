namespace BellezaPro.Application.Dtos
{
    public record ClienteDto
    {
        public int Id { get; init; }
        public string Nome { get; init; }
        public string Celular { get; init; }
        public string Email { get; init; }
        public string Cpf { get; init; }
        public string DataNascimento { get; init; }
        public int SalaoId { get; init; }
        public string? NomeSalao { get; init; }
        public int? UsuarioId { get; init; }
        public string? Observacao { get; init; }
        public bool Ativo { get; init; }
        public string CriadoEm { get; init; }
        public string? AtualizadoEm { get; init; }
    }

    public record AddClienteDto
    {
        public string Nome { get; init; }
        public string Celular { get; init; }
        public string Email { get; init; }
        public string Cpf { get; init; }
        public string DataNascimento { get; init; }
        public int SalaoId { get; init; }
        public string? Observacao { get; init; }
    }

    public record UpdateClienteDto
    {
        public string Nome { get; init; }
        public string Celular { get; init; }
        public string Email { get; init; }
        public int SalaoId { get; init; }
        public string? Observacao { get; init; }
        public bool Ativo { get; init; }
    }

    public record ListaClienteDto
    {
        public int Id { get; init; }
        public string Nome { get; init; }
        public string Email { get; init; }
        public string? NomeSalao { get; init; }
        public bool Ativo { get; init; }
    }
}
