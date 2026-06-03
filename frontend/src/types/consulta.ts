export type Consulta = {
  id: string;
  pacienteId: string;
  diaSemana: number;
  horaInicio: string;
  horaFim: string;
  ativo: boolean;
  observacoes?: string | null;
};

export type CreateConsultaDto = {
  pacienteId: string;
  diaSemana: number;
  horaInicio: string;
  horaFim: string;
  ativo: boolean;
  observacoes?: string | null;
};

export type UpdateConsultaDto = CreateConsultaDto;
