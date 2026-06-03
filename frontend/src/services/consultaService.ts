import api from './api';
import type { Consulta, CreateConsultaDto, UpdateConsultaDto } from '../types/consulta';

export const consultaService = {
  async list(pacienteId?: string) {
    const { data } = await api.get<Consulta[]>('/agendamentos', {
      params: pacienteId ? { pacienteId } : undefined,
    });
    return data;
  },
  async get(id: string) {
    const { data } = await api.get<Consulta>(`/agendamentos/${id}`);
    return data;
  },
  async create(payload: CreateConsultaDto) {
    const { data } = await api.post<Consulta>('/agendamentos', payload);
    return data;
  },
  async update(id: string, payload: UpdateConsultaDto) {
    await api.put(`/agendamentos/${id}`, payload);
  },
  async remove(id: string) {
    await api.delete(`/agendamentos/${id}`);
  },
};
