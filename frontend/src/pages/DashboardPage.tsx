import { useEffect, useMemo, useState } from 'react';
import { consultaService } from '../services/consultaService';
import { pacienteService } from '../services/pacienteService';
import type { Consulta } from '../types/consulta';
import type { Paciente } from '../types/paciente';

const MONTH_NAMES = [
  'Janeiro',
  'Fevereiro',
  'Março',
  'Abril',
  'Maio',
  'Junho',
  'Julho',
  'Agosto',
  'Setembro',
  'Outubro',
  'Novembro',
  'Dezembro',
];

const WEEKDAY_NAMES = ['Dom', 'Seg', 'Ter', 'Qua', 'Qui', 'Sex', 'Sáb'];
const WEEKDAY_FULL_NAMES = ['Domingo', 'Segunda', 'Terça', 'Quarta', 'Quinta', 'Sexta', 'Sábado'];

const YEAR_OPTIONS_RANGE = 5;

type CalendarEvent = {
  id: string;
  consulta: Consulta;
  paciente?: Paciente;
};

type MonthCell = {
  date: Date | null;
  isToday: boolean;
  events: CalendarEvent[];
};

function getGreeting(date: Date) {
  const hour = date.getHours();
  if (hour < 12) return 'Bom dia';
  if (hour < 18) return 'Boa tarde';
  return 'Boa noite';
}

function formatDatePtBr(date: Date) {
  return `${date.getDate()} de ${MONTH_NAMES[date.getMonth()]} de ${date.getFullYear()}`;
}

function formatShortDate(date: Date) {
  return date.toLocaleDateString('pt-BR', { day: '2-digit', month: '2-digit' });
}

function formatarHora(valor: string) {
  return valor.slice(0, 5);
}

function getStartOfMonth(date: Date) {
  return new Date(date.getFullYear(), date.getMonth(), 1);
}

function getDomainDay(date: Date) {
  const day = date.getDay();
  return day === 0 ? 7 : day;
}

function isSameDate(left: Date, right: Date) {
  return (
    left.getDate() === right.getDate() &&
    left.getMonth() === right.getMonth() &&
    left.getFullYear() === right.getFullYear()
  );
}

function getEventsForDate(date: Date, consultas: Consulta[], pacientesMap: Map<string, Paciente>) {
  const diaSemana = getDomainDay(date);

  return consultas
    .filter((consulta) => consulta.ativo && consulta.diaSemana === diaSemana)
    .sort((a, b) => a.horaInicio.localeCompare(b.horaInicio))
    .map((consulta) => ({
      id: `${consulta.id}-${date.toISOString()}`,
      consulta,
      paciente: pacientesMap.get(consulta.pacienteId),
    }));
}

function getMonthMatrix(date: Date, consultas: Consulta[], pacientesMap: Map<string, Paciente>) {
  const year = date.getFullYear();
  const month = date.getMonth();
  const firstDay = new Date(year, month, 1);
  const startOffset = firstDay.getDay();
  const daysInMonth = new Date(year, month + 1, 0).getDate();
  const today = new Date();

  const cells: MonthCell[] = [];
  for (let i = 0; i < startOffset; i += 1) {
    cells.push({ date: null, isToday: false, events: [] });
  }

  for (let day = 1; day <= daysInMonth; day += 1) {
    const cellDate = new Date(year, month, day);
    cells.push({
      date: cellDate,
      isToday: isSameDate(cellDate, today),
      events: getEventsForDate(cellDate, consultas, pacientesMap),
    });
  }

  while (cells.length % 7 !== 0) {
    cells.push({ date: null, isToday: false, events: [] });
  }

  return cells;
}

function getWeekDays(date: Date, consultas: Consulta[], pacientesMap: Map<string, Paciente>) {
  const start = new Date(date);
  start.setDate(date.getDate() - date.getDay());
  const today = new Date();

  return Array.from({ length: 7 }).map((_, index) => {
    const day = new Date(start);
    day.setDate(start.getDate() + index);
    return {
      date: day,
      isToday: isSameDate(day, today),
      events: getEventsForDate(day, consultas, pacientesMap),
    };
  });
}

export function DashboardPage() {
  const now = useMemo(() => new Date(), []);
  const userName = 'Usuário';
  const [consultas, setConsultas] = useState<Consulta[]>([]);
  const [pacientes, setPacientes] = useState<Paciente[]>([]);
  const [selectedMonth, setSelectedMonth] = useState(() => getStartOfMonth(new Date()));
  const [selectedDay, setSelectedDay] = useState<MonthCell | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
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

    load();
  }, []);

  const pacientesMap = useMemo(
    () => new Map(pacientes.map((paciente) => [paciente.id, paciente])),
    [pacientes]
  );
  const activeConsultas = useMemo(() => consultas.filter((consulta) => consulta.ativo), [consultas]);
  const monthCells = useMemo(
    () => getMonthMatrix(selectedMonth, activeConsultas, pacientesMap),
    [activeConsultas, pacientesMap, selectedMonth]
  );
  const weekDays = useMemo(
    () => getWeekDays(now, activeConsultas, pacientesMap),
    [activeConsultas, pacientesMap, now]
  );
  const greeting = `${getGreeting(now)} ${userName}!`;
  const formattedDate = formatDatePtBr(now);
  const yearOptions = useMemo(() => {
    const currentYear = selectedMonth.getFullYear();
    return Array.from({ length: YEAR_OPTIONS_RANGE * 2 + 1 }, (_, index) => {
      return currentYear - YEAR_OPTIONS_RANGE + index;
    });
  }, [selectedMonth]);

  function handlePreviousMonth() {
    setSelectedMonth((current) => new Date(current.getFullYear(), current.getMonth() - 1, 1));
  }

  function handleNextMonth() {
    setSelectedMonth((current) => new Date(current.getFullYear(), current.getMonth() + 1, 1));
  }

  function handleMonthChange(value: string) {
    setSelectedMonth((current) => new Date(current.getFullYear(), Number(value), 1));
  }

  function handleYearChange(value: string) {
    setSelectedMonth((current) => new Date(Number(value), current.getMonth(), 1));
  }

  function handleTodayClick() {
    const today = new Date(now.getFullYear(), now.getMonth(), now.getDate());
    setSelectedMonth(getStartOfMonth(today));
    setSelectedDay({
      date: today,
      isToday: true,
      events: getEventsForDate(today, activeConsultas, pacientesMap),
    });
  }

  function handleDayClick(cell: MonthCell) {
    if (!cell.date) return;
    setSelectedDay(cell);
  }

  function handleCloseDayModal() {
    setSelectedDay(null);
  }

  if (loading) {
    return <div>Carregando...</div>;
  }

  return (
    <div className="dashboard-page">
      <div className="greeting">
        <h1>{greeting}</h1>
        <p>{formattedDate}</p>
      </div>

      <div className="dashboard-calendar-layout">
        <section className="calendar-month card">
          <header className="calendar-header">
            <div>
              <h2>Consultas do mês</h2>
              <p className="muted">
                {MONTH_NAMES[selectedMonth.getMonth()]} {selectedMonth.getFullYear()}
              </p>
            </div>
            <div className="calendar-actions" aria-label="Escolher mês do calendário">
              <div className="calendar-picker-row">
                <button
                  className="calendar-nav-button"
                  type="button"
                  onClick={handlePreviousMonth}
                  aria-label="Mês anterior"
                >
                  &lt;
                </button>
                <select
                  className="calendar-select"
                  aria-label="Mês"
                  value={selectedMonth.getMonth()}
                  onChange={(event) => handleMonthChange(event.target.value)}
                >
                  {MONTH_NAMES.map((name, index) => (
                    <option key={name} value={index}>
                      {name}
                    </option>
                  ))}
                </select>
                <select
                  className="calendar-select calendar-year-select"
                  aria-label="Ano"
                  value={selectedMonth.getFullYear()}
                  onChange={(event) => handleYearChange(event.target.value)}
                >
                  {yearOptions.map((year) => (
                    <option key={year} value={year}>
                      {year}
                    </option>
                  ))}
                </select>
                <button
                  className="calendar-nav-button"
                  type="button"
                  onClick={handleNextMonth}
                  aria-label="Próximo mês"
                >
                  &gt;
                </button>
              </div>
              <button className="calendar-today-button" type="button" onClick={handleTodayClick}>
                Dia de Hoje
              </button>
            </div>
          </header>
          <span className="calendar-count">{activeConsultas.length} horários ativos</span>

          <div className="calendar-weekdays">
            {WEEKDAY_NAMES.map((name) => (
              <div key={name}>{name}</div>
            ))}
          </div>

          <div className="calendar-days">
            {monthCells.map((cell, index) => (
              <button
                key={`${cell.date?.toISOString() ?? 'empty'}-${index}`}
                type="button"
                disabled={!cell.date}
                onClick={() => handleDayClick(cell)}
                className={`calendar-day${cell.isToday ? ' is-today' : ''}${
                  cell.date ? '' : ' is-empty'
                }`}
                aria-label={
                  cell.date
                    ? `Ver consultas de ${formatDatePtBr(cell.date)}`
                    : undefined
                }
              >
                {cell.date && (
                  <>
                    <div className="calendar-day-number">{cell.date.getDate()}</div>
                    <div className="calendar-events">
                      {cell.events.slice(0, 2).map((event) => (
                        <div className="calendar-event" key={event.id}>
                          <span>{formatarHora(event.consulta.horaInicio)}</span>
                          <strong>{event.paciente?.nome ?? 'Paciente'}</strong>
                        </div>
                      ))}
                      {cell.events.length > 2 && (
                        <div className="calendar-more">+{cell.events.length - 2}</div>
                      )}
                    </div>
                  </>
                )}
              </button>
            ))}
          </div>
        </section>

        <section className="calendar-week card">
          <header className="calendar-header">
            <div>
              <h2>Consultas semanais</h2>
              <p className="muted">
                Semana de {formatShortDate(weekDays[0].date)} a {formatShortDate(weekDays[6].date)}
              </p>
            </div>
          </header>

          <div className="week-list">
            {weekDays.map((day) => (
              <div key={day.date.toISOString()} className={`week-day${day.isToday ? ' is-today' : ''}`}>
                <div className="week-day-header">
                  <div>
                    <div className="week-day-name">{WEEKDAY_FULL_NAMES[day.date.getDay()]}</div>
                    <div className="week-day-date">{formatShortDate(day.date)}</div>
                  </div>
                  <span>{day.events.length}</span>
                </div>

                <div className="week-day-events">
                  {day.events.length === 0 && <div className="week-empty">Sem consultas</div>}
                  {day.events.map((event) => (
                    <div className="week-event" key={event.id}>
                      <div className="week-event-time">
                        {formatarHora(event.consulta.horaInicio)} - {formatarHora(event.consulta.horaFim)}
                      </div>
                      <div>
                        <div className="patient-name">{event.paciente?.nome ?? 'Paciente não encontrado'}</div>
                        <div className="patient-email">{event.paciente?.telefone ?? 'Sem contato'}</div>
                      </div>
                    </div>
                  ))}
                </div>
              </div>
            ))}
          </div>
        </section>
      </div>

      {selectedDay?.date && (
        <div className="modal-backdrop" onClick={handleCloseDayModal}>
          <div
            className="modal day-modal"
            role="dialog"
            aria-modal="true"
            onClick={(event) => event.stopPropagation()}
          >
            <header className="modal-header">
              <div>
                <h2>Consultas do dia</h2>
                <p className="muted">{formatDatePtBr(selectedDay.date)}</p>
              </div>
              <button
                className="day-modal-close"
                type="button"
                onClick={handleCloseDayModal}
                aria-label="Fechar"
              >
                X
              </button>
            </header>

            <div className="day-modal-list">
              {selectedDay.events.length === 0 && (
                <div className="day-modal-empty">Sem consultas para este dia.</div>
              )}
              {selectedDay.events.map((event) => (
                <div className="day-modal-event" key={event.id}>
                  <div className="day-modal-time">
                    {formatarHora(event.consulta.horaInicio)} - {formatarHora(event.consulta.horaFim)}
                  </div>
                  <div>
                    <div className="patient-name">{event.paciente?.nome ?? 'Paciente não encontrado'}</div>
                    <div className="patient-email">{event.paciente?.telefone ?? 'Sem contato'}</div>
                  </div>
                </div>
              ))}
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
