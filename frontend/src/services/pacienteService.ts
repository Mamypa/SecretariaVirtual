import api from './api';
import type { CreatePacienteDto, Paciente, UpdatePacienteDto } from '../types/paciente';

export const pacienteService = {
  async list() {
    const { data } = await api.get<Paciente[]>('/pacientes');
    return data;
  },
  async get(id: string) {
    const { data } = await api.get<Paciente>(`/pacientes/${id}`);
    return data;
  },
  async create(payload: CreatePacienteDto) {
    const { data } = await api.post<Paciente>('/pacientes', payload);
    return data;
  },
  async update(id: string, payload: UpdatePacienteDto) {
    await api.put(`/pacientes/${id}`, payload);
  },
  async remove(id: string) {
    await api.delete(`/pacientes/${id}`);
  },
};
