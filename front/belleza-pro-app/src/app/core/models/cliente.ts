export interface Cliente {
    id: number;
    nome: string;
    celular: string;
    email: string;
    cpf: string;
    dataNascimento: string;
    salaoId: number;
    nomeSalao: string;
    observacao?: string;
    ativo: boolean;
    criadoEm: string;
    atualizadoEm?: string;
}
