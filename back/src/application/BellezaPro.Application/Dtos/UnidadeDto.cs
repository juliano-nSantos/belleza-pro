namespace BellezaPro.Application.Dtos
{
    public record UnidadeDto
    {
        public int Id { get; init; }
        public string Nome { get; init; }
        public int SalaoId { get; init; }
        public string NomeSalao { get; init; }
        public int EnderecoId { get; init; }
        public bool Ativo { get; init; }
        public string CriadoEm { get; init; }
        public string? AtualizadoEm { get; init; }

        public string Logradouro { get; init; }
        public string? Numero { get; init; }
        public string? Complemento { get; init; }
        public string Bairro { get; init; }
        public string Cidade { get; init; }
        public string UF { get; init; }
        public string Cep { get; init; }
    }

    public record AddUnidadeDto
    {
        public string Nome { get; init; }
        public int SalaoId { get; init; }
        public string Logradouro { get; init; }
        public string? Numero { get; init; }
        public string? Complemento { get; init; }
        public string Bairro { get; init; }
        public string Cidade { get; init; }
        public string UF { get; init; }
        public string Cep { get; init; }
    }

    public record UpdateUnidadeDto
    {
        public string Nome { get; init; }
        public int SalaoId { get; init; }    
        public bool Ativo { get; init; }
        public string Logradouro { get; init; }
        public string? Numero { get; init; }
        public string? Complemento { get; init; }
        public string Bairro { get; init; }
        public string Cidade { get; init; }
        public string UF { get; init; }
        public string Cep { get; init; }
    }

    public record ListaUnidadeDto
    {
        public int Id { get; init; }
        public string Nome { get; init; }
        public string NomeSalao { get; init; }
        public bool Ativo { get; init; }
    }
}
