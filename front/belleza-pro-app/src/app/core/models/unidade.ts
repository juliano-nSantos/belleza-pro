export interface Unidade {
    id: number;
    nome:string;
    salaoId: number;
    nomeSalao: string;
    enderecoId: number;
    ativo: boolean;
    criadoEm: string;
    atualizadoEm?: string;

    logradouro: string;
    numero: string;
    complemento?: string;
    bairro: string;
    cidade: string;
    uf: string;
    cep: string;
}
