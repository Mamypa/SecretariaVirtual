import { useEffect, useMemo, useState } from 'react';
import { AxiosError } from 'axios';
import { consultaService } from '../services/consultaService';
import { pacienteService } from '../services/pacienteService';
import type { Consulta, CreateConsultaDto } from '../types/consulta';
import type { Paciente } from '../types/paciente';

const emptyForm: CreateConsultaDto = {
  pacienteId: '',
  diaSemana: 1,
  horaInicio: '08:00',
  horaFim: '08:30',
  ativo: true,
  observacoes: '',
};

const diasSemana = [
  { value: 1, label: 'Segunda' },
  { value: 2, label: 'Terça' },
  { value: 3, label: 'Quarta' },
  { value: 4, label: 'Quinta' },
  { value: 5, label: 'Sexta' },
  { value: 6, label: 'Sábado' },
  { value: 7, label: 'Domingo' },
];

function formatarHora(valor: string) {
  return valor.slice(0, 5);
}

function getDiaLabel(dia: number) {
  return diasSemana.find((item) => item.value === dia)?.label ?? '-';
}

function getApiErrorMessage(error: unknown, fallback: string) {
  if (error instanceof AxiosError) {
    const message = (error.response?.data as { message?: string } | undefined)?.message;
    if (message) return message;
  }

  return fallback;
}

export function ConsultasPage() {
  const [consultas, setConsultas] = useState<Consulta[]>([]);
  const [pacientes, setPacientes] = useState<Paciente[]>([]);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  const [editingId, setEditingId] = useState<string | null>(null);
  const [search, setSearch] = useState('');
  const [status, setStatus] = useState('Todos');
  const [form, setForm] = useState<CreateConsultaDto>(emptyForm);
  const [error, setError] = useState<string | null>(null);

  const isEdit = Boolean(editingId);

  const pacientesMap = useMemo(
    () => new Map(pacientes.map((paciente) => [paciente.id, paciente])),
    [pacientes],
  );
  const pacientesAtivos = useMemo(() => pacientes.filter((paciente) => paciente.ativo), [pacientes]);

  async function load() {
    setLoading(true);
    const [consultasData, pacientesData] = await Promise.all([
      consultaService.list(),
      pacienteService.list(),
    ]);
    setConsultas(consultasData);
    setPacientes(pacientesData);
    setLoading(false);
  }

  useEffect(() => {
    load();
  }, []);

  const consultasFiltradas = useMemo(() => {
    const term = search.trim().toLowerCase();

    return consultas
      .filter((consulta) => {
        const paciente = pacientesMap.get(consulta.pacienteId);
        const faixaHorario = `${formatarHora(consulta.horaInicio)} ${formatarHora(consulta.horaFim)}`;
        const matchesSearch =
          term.length === 0 ||
          paciente?.nome.toLowerCase().includes(term) ||
          getDiaLabel(consulta.diaSemana).toLowerCase().includes(term) ||
          faixaHorario.includes(term);

        const matchesStatus =
          status === 'Todos' ||
          (status === 'Ativas' && consulta.ativo) ||
          (status === 'Inativas' && !consulta.ativo);

        return Boolean(matchesSearch && matchesStatus);
      })
      .sort((a, b) => {
        if (a.ativo !== b.ativo) return Number(b.ativo) - Number(a.ativo);
        if (a.diaSemana !== b.diaSemana) return a.diaSemana - b.diaSemana;
        return a.horaInicio.localeCompare(b.horaInicio);
      });
  }, [consultas, pacientesMap, search, status]);

  function openCreate() {
    setEditingId(null);
    setForm({
      ...emptyForm,
      pacienteId: pacientesAtivos[0]?.id ?? '',
    });
    setError(null);
    setShowModal(true);
  }

  function openEdit(consulta: Consulta) {
    setEditingId(consulta.id);
    setForm({
      pacienteId: consulta.pacienteId,
      diaSemana: consulta.diaSemana,
      horaInicio: formatarHora(consulta.horaInicio),
      horaFim: formatarHora(consulta.horaFim),
      ativo: consulta.ativo,
      observacoes: consulta.observacoes ?? '',
    });
    setError(null);
    setShowModal(true);
  }

  function closeModal() {
    setShowModal(false);
    setError(null);
  }

  function handleChange(field: keyof CreateConsultaDto, value: string | boolean | number) {
    setForm((prev) => ({
      ...prev,
      [field]: value,
    }));
  }

  async function handleSubmit(event: React.FormEvent) {
    event.preventDefault();
    setError(null);

    if (!form.pacienteId || !form.horaInicio || !form.horaFim) {
      setError('Paciente e horário são obrigatórios.');
      return;
    }

    if (form.horaFim <= form.horaInicio) {
      setError('Hora final deve ser maior que a hora inicial.');
      return;
    }

    const payload: CreateConsultaDto = {
      ...form,
      horaInicio: `${form.horaInicio}:00`,
      horaFim: `${form.horaFim}:00`,
      observacoes: form.observacoes?.trim() || null,
    };

    try {
      if (isEdit && editingId) {
        await consultaService.update(editingId, payload);
      } else {
        await consultaService.create(payload);
      }
      await load();
      closeModal();
    } catch (error) {
      setError(getApiErrorMessage(error, 'Não foi possível salvar a consulta.'));
    }
  }

  async function handleDelete(consulta: Consulta) {
    const confirmed = window.confirm(
      consulta.ativo
        ? 'Desativar este horário? Os dados permanecem salvos no sistema.'
        : 'Excluir definitivamente este horário inativo?'
    );
    if (!confirmed) {
      return;
    }

    await consultaService.remove(consulta.id);
    await load();
  }

  if (loading) {
    return <div>Carregando...</div>;
  }

  return (
    <div className="page">
      <div className="page-header">
        <div>
          <h1>Consultas</h1>
          <p className="muted">Horários semanais fixos associados aos pacientes cadastrados.</p>
        </div>
        <button className="btn" onClick={openCreate}>
          Novo Horário
        </button>
      </div>

      <div className="card controls">
        <div className="search">
          <span className="search-icon" aria-hidden="true">🔍</span>
          <input
            placeholder="Buscar por paciente, dia da semana ou horário"
            value={search}
            onChange={(event) => setSearch(event.target.value)}
          />
        </div>
        <select className="select" value={status} onChange={(event) => setStatus(event.target.value)}>
          <option>Todos</option>
          <option>Ativas</option>
          <option>Inativas</option>
        </select>
      </div>

      <div className="card table-card">
        <div className="table">
          <div className="table-row table-head table-consultas">
            <div>Paciente</div>
            <div>Dia da Semana</div>
            <div>Horário Fixo</div>
            <div>Status</div>
            <div>Ações</div>
          </div>
          {consultasFiltradas.map((consulta) => {
            const paciente = pacientesMap.get(consulta.pacienteId);
            return (
              <div className="table-row table-consultas" key={consulta.id}>
                <div className="consulta-paciente" data-label="Paciente">
                  <div className="patient-name">{paciente?.nome ?? 'Paciente não encontrado'}</div>
                  <div className="patient-email">{paciente?.telefone ?? 'Sem contato'}</div>
                </div>
                <div data-label="Dia da Semana">{getDiaLabel(consulta.diaSemana)}</div>
                <div data-label="Horário Fixo">
                  {formatarHora(consulta.horaInicio)} - {formatarHora(consulta.horaFim)}
                </div>
                <div data-label="Status">
                  <span className={`badge ${consulta.ativo ? 'active' : 'inactive'}`}>
                    {consulta.ativo ? 'Ativa' : 'Inativa'}
                  </span>
                </div>
                <div className="actions" data-label="Ações">
                  <button className="icon-button" onClick={() => openEdit(consulta)} aria-label="Editar">
                    ✎
                  </button>
                  <button
                    className="icon-button icon-danger"
                    onClick={() => handleDelete(consulta)}
                    aria-label={consulta.ativo ? 'Desativar' : 'Excluir definitivamente'}
                  >
                    🗑️
                  </button>
                </div>
              </div>
            );
          })}
          {consultasFiltradas.length === 0 && (
            <div className="empty-state">Nenhum horário encontrado.</div>
          )}
        </div>
      </div>

      {showModal && (
        <div className="modal-backdrop" onClick={closeModal}>
          <div className="modal" onClick={(event) => event.stopPropagation()}>
            <div className="modal-header">
              <h2>{isEdit ? 'Editar Horário Semanal' : 'Novo Horário Semanal'}</h2>
              <button className="link" onClick={closeModal}>
                Fechar
              </button>
            </div>
            <form className="form" onSubmit={handleSubmit}>
              <label>
                Paciente *
                <select
                  className="select"
                  value={form.pacienteId}
                  onChange={(event) => handleChange('pacienteId', event.target.value)}
                >
                  <option value="">Selecione</option>
                  {(isEdit ? pacientes : pacientesAtivos).map((paciente) => (
                    <option key={paciente.id} value={paciente.id}>
                      {paciente.nome}
                    </option>
                  ))}
                </select>
              </label>
              <label>
                Dia da semana *
                <select
                  className="select"
                  value={form.diaSemana}
                  onChange={(event) => handleChange('diaSemana', Number(event.target.value))}
                >
                  {diasSemana.map((dia) => (
                    <option key={dia.value} value={dia.value}>
                      {dia.label}
                    </option>
                  ))}
                </select>
              </label>
              <label>
                Hora inicial *
                <input
                  type="time"
                  value={form.horaInicio}
                  onChange={(event) => handleChange('horaInicio', event.target.value)}
                />
              </label>
              <label>
                Hora final *
                <input
                  type="time"
                  value={form.horaFim}
                  onChange={(event) => handleChange('horaFim', event.target.value)}
                />
              </label>
              <label>
                Observações
                <textarea
                  value={form.observacoes ?? ''}
                  onChange={(event) => handleChange('observacoes', event.target.value)}
                />
              </label>
              <label className="checkbox">
                <input
                  type="checkbox"
                  checked={form.ativo}
                  onChange={(event) => handleChange('ativo', event.target.checked)}
                />
                Horário ativo
              </label>
              {error && <div className="error">{error}</div>}
              <div className="form-actions">
                <button className="btn" type="submit">
                  Salvar
                </button>
                <button className="btn btn-secondary" type="button" onClick={closeModal}>
                  Cancelar
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
