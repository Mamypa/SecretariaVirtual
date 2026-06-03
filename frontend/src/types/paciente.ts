export type Paciente = {
  id: string;
  nome: string;
  cpf?: string | null;
  dataNascimento?: string | null;
  telefone: string;
  email?: string | null;
  observacoes?: string | null;
  ativo: boolean;
  dataCadastro: string;
};

export type CreatePacienteDto = {
  nome: string;
  cpf?: string | null;
  dataNascimento?: string | null;
  telefone: string;
  email?: string | null;
  observacoes?: string | null;
  ativo: boolean;
};

export type UpdatePacienteDto = CreatePacienteDto;
