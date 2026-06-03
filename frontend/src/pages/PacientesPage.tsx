import { useEffect, useMemo, useState } from 'react';
import axios from 'axios';
import { pacienteService } from '../services/pacienteService';
import type { CreatePacienteDto, Paciente } from '../types/paciente';

const emptyForm: CreatePacienteDto = {
  nome: '',
  cpf: '',
  dataNascimento: null,
  telefone: '',
  email: '',
  observacoes: '',
  ativo: true,
};

function calcularIdade(dataNascimento?: string | null) {
  if (!dataNascimento) return null;
  const [ano, mes, dia] = dataNascimento.split('-').map(Number);
  if (!ano || !mes || !dia) return null;
  const hoje = new Date();
  let idade = hoje.getFullYear() - ano;
  const mesAtual = hoje.getMonth() + 1;
  const diaAtual = hoje.getDate();
  if (mesAtual < mes || (mesAtual === mes && diaAtual < dia)) {
    idade -= 1;
  }
  return idade;
}

function formatarTelefone(valor?: string | null) {
  if (!valor) return '—';
  const apenasDigitos = valor.replace(/\D/g, '');
  const normalizado = apenasDigitos.startsWith('55') ? apenasDigitos.slice(2) : apenasDigitos;
  if (normalizado.length < 10) return valor;

  const ddd = normalizado.slice(0, 2);
  const prefixo = normalizado.length >= 11 ? normalizado.slice(2, 7) : normalizado.slice(2, 6);
  const sufixo = normalizado.length >= 11 ? normalizado.slice(7, 11) : normalizado.slice(6, 10);
  return `(${ddd}) ${prefixo}-${sufixo}`;
}

function getApiErrorMessage(err: unknown) {
  if (!axios.isAxiosError(err)) {
    return 'Não foi possível salvar o paciente.';
  }

  const data = err.response?.data;
  if (typeof data?.message === 'string') {
    return data.message;
  }

  if (data?.errors && typeof data.errors === 'object') {
    const messages = Object.values(data.errors).flat();
    const firstMessage = messages.find((message) => typeof message === 'string');
    if (typeof firstMessage === 'string') {
      return firstMessage;
    }
  }

  return 'Não foi possível salvar o paciente.';
}

export function PacientesPage() {
  const [pacientes, setPacientes] = useState<Paciente[]>([]);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  const [editingId, setEditingId] = useState<string | null>(null);
  const [form, setForm] = useState<CreatePacienteDto>(emptyForm);
  const [error, setError] = useState<string | null>(null);
  const [searchTerm, setSearchTerm] = useState('');
  const [statusFilter, setStatusFilter] = useState<'todos' | 'ativo' | 'inativo'>('todos');

  const isEdit = Boolean(editingId);

  const load = async () => {
    setLoading(true);
    const data = await pacienteService.list();
    setPacientes(data);
    setLoading(false);
  };

  useEffect(() => {
    load();
  }, []);

  const title = useMemo(() => (isEdit ? 'Editar Paciente' : 'Novo Paciente'), [isEdit]);
  const filteredPacientes = useMemo(() => {
    const normalizedSearch = searchTerm.trim().toLowerCase();

    return pacientes.filter((paciente) => {
      const matchesStatus =
        statusFilter === 'todos' ||
        (statusFilter === 'ativo' && paciente.ativo) ||
        (statusFilter === 'inativo' && !paciente.ativo);

      const matchesSearch =
        !normalizedSearch ||
        [paciente.nome, paciente.cpf, paciente.telefone, paciente.email]
          .filter(Boolean)
          .some((value) => value!.toLowerCase().includes(normalizedSearch));

      return matchesStatus && matchesSearch;
    });
  }, [pacientes, searchTerm, statusFilter]);

  const openCreate = () => {
    setEditingId(null);
    setForm(emptyForm);
    setError(null);
    setShowModal(true);
  };

  const openEdit = (paciente: Paciente) => {
    setEditingId(paciente.id);
    setForm({
      nome: paciente.nome,
      cpf: paciente.cpf ?? '',
      dataNascimento: paciente.dataNascimento ?? null,
      telefone: paciente.telefone,
      email: paciente.email ?? '',
      observacoes: paciente.observacoes ?? '',
      ativo: paciente.ativo,
    });
    setError(null);
    setShowModal(true);
  };

  const closeModal = () => {
    setShowModal(false);
    setError(null);
  };

  const handleChange = (field: keyof CreatePacienteDto, value: string | boolean) => {
    setForm((prev) => ({
      ...prev,
      [field]: value,
    }));
  };

  const handleSubmit = async (event: React.FormEvent) => {
    event.preventDefault();
    setError(null);

    if (!form.nome.trim() || !form.telefone.trim()) {
      setError('Nome e telefone são obrigatórios.');
      return;
    }

    const payload: CreatePacienteDto = {
      ...form,
      nome: form.nome.trim(),
      cpf: form.cpf?.trim() || null,
      telefone: form.telefone.trim(),
      email: form.email?.trim() || null,
      observacoes: form.observacoes?.trim() || null,
      dataNascimento: form.dataNascimento || null,
    };

    try {
      if (isEdit && editingId) {
        await pacienteService.update(editingId, payload);
      } else {
        await pacienteService.create(payload);
      }
      await load();
      closeModal();
    } catch (err) {
      setError(getApiErrorMessage(err));
    }
  };

  const handleDelete = async (id: string) => {
    const confirmed = window.confirm('Desativar este paciente? Os horários relacionados serão excluídos.');
    if (!confirmed) {
      return;
    }

    await pacienteService.remove(id);
    await load();
  };

  if (loading) {
    return <div>Carregando...</div>;
  }

  return (
    <div className="page">
      <div className="page-header">
        <div>
          <h1>Pacientes</h1>
          <p className="muted">Gestão centralizada de pacientes cadastrados.</p>
        </div>
        <button className="btn" onClick={openCreate}>
          Novo Paciente
        </button>
      </div>

      <div className="card controls">
        <div className="search">
          <span className="search-icon" aria-hidden="true">🔍</span>
          <input
            placeholder="Buscar por nome, CPF ou telefone"
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
          />
        </div>
        <select
          className="select"
          value={statusFilter}
          onChange={(e) => setStatusFilter(e.target.value as 'todos' | 'ativo' | 'inativo')}
        >
          <option value="todos">Status: Todos</option>
          <option value="ativo">Ativo</option>
          <option value="inativo">Inativo</option>
        </select>
      </div>

      <div className="card table-card">
        <div className="table">
        <div className="table-row table-head table-pacientes">
          <div>Paciente</div>
          <div>Idade</div>
          <div>CPF</div>
          <div>Contato</div>
          <div>Status</div>
          <div>Ações</div>
        </div>
        {filteredPacientes.map((paciente) => {
          const idade = calcularIdade(paciente.dataNascimento);
          return (
            <div className="table-row table-pacientes" key={paciente.id}>
              <div className="patient" data-label="Paciente">
                <div>
                  <div className="patient-name">{paciente.nome}</div>
                  <div className="patient-email">{paciente.email ?? 'Sem email'}</div>
                </div>
              </div>
              <div data-label="Idade">{idade ?? '—'}</div>
              <div data-label="CPF">{paciente.cpf ?? '—'}</div>
              <div data-label="Contato">{formatarTelefone(paciente.telefone)}</div>
              <div data-label="Status">
                <span className={`badge ${paciente.ativo ? 'active' : 'inactive'}`}>
                  {paciente.ativo ? 'Ativo' : 'Inativo'}
                </span>
              </div>
              <div className="actions" data-label="Ações">
                <button className="icon-button" onClick={() => openEdit(paciente)} aria-label="Editar">
                  ✎
                </button>
                <button className="icon-button icon-danger" onClick={() => handleDelete(paciente.id)} aria-label="Desativar">
                  🗑️
                </button>
              </div>
            </div>
          );
        })}
        {filteredPacientes.length === 0 && (
          <div className="empty-state">Nenhum paciente encontrado.</div>
        )}
        </div>
      </div>

      {showModal && (
        <div className="modal-backdrop" onClick={closeModal}>
          <div className="modal" onClick={(e) => e.stopPropagation()}>
            <div className="modal-header">
              <h2>{title}</h2>
              <button className="link" onClick={closeModal}>
                Fechar
              </button>
            </div>
            <form className="form" onSubmit={handleSubmit}>
              <label>
                Nome *
                <input value={form.nome} onChange={(e) => handleChange('nome', e.target.value)} />
              </label>
              <label>
                CPF
                <input value={form.cpf ?? ''} onChange={(e) => handleChange('cpf', e.target.value)} />
              </label>
              <label>
                Data de Nascimento
                <input
                  type="date"
                  value={form.dataNascimento ?? ''}
                  onChange={(e) => handleChange('dataNascimento', e.target.value)}
                />
              </label>
              <label>
                Telefone *
                <input value={form.telefone} onChange={(e) => handleChange('telefone', e.target.value)} />
              </label>
              <label>
                Email
                <input value={form.email ?? ''} onChange={(e) => handleChange('email', e.target.value)} />
              </label>
              <label>
                Observações
                <textarea value={form.observacoes ?? ''} onChange={(e) => handleChange('observacoes', e.target.value)} />
              </label>
              <label className="checkbox">
                <input
                  type="checkbox"
                  checked={form.ativo}
                  onChange={(e) => handleChange('ativo', e.target.checked)}
                />
                Ativo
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
