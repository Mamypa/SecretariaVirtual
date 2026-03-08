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

const WEEKDAY_NAMES = ['Dom', 'Seg', 'Ter', 'Qua', 'Qui', 'Sex', 'Sab'];

function getGreeting(date: Date) {
  const hour = date.getHours();
  if (hour < 12) return 'Bom dia';
  if (hour < 18) return 'Boa tarde';
  return 'Boa noite';
}

function formatDatePtBr(date: Date) {
  return `${date.getDate()} de ${MONTH_NAMES[date.getMonth()]} de ${date.getFullYear()}`;
}

function getMonthMatrix(date: Date) {
  const year = date.getFullYear();
  const month = date.getMonth();
  const firstDay = new Date(year, month, 1);
  const startOffset = firstDay.getDay();
  const daysInMonth = new Date(year, month + 1, 0).getDate();

  const cells: Array<{ day: number | null; isToday: boolean }> = [];
  for (let i = 0; i < startOffset; i += 1) {
    cells.push({ day: null, isToday: false });
  }
  for (let day = 1; day <= daysInMonth; day += 1) {
    const isToday =
      day === date.getDate() &&
      month === new Date().getMonth() &&
      year === new Date().getFullYear();
    cells.push({ day, isToday });
  }
  while (cells.length % 7 !== 0) {
    cells.push({ day: null, isToday: false });
  }
  return cells;
}

function getWeekDays(date: Date) {
  const start = new Date(date);
  start.setDate(date.getDate() - date.getDay());
  return Array.from({ length: 7 }).map((_, index) => {
    const day = new Date(start);
    day.setDate(start.getDate() + index);
    const isToday =
      day.getDate() === new Date().getDate() &&
      day.getMonth() === new Date().getMonth() &&
      day.getFullYear() === new Date().getFullYear();
    return { date: day, isToday };
  });
}

export function DashboardPage() {
  const now = new Date();
  const userName = 'Usuário';
  const greeting = `${getGreeting(now)} ${userName}!`;
  const formattedDate = formatDatePtBr(now);
  const monthCells = getMonthMatrix(now);
  const weekDays = getWeekDays(now);

  return (
    <div>
      <div className="greeting">
        <h1>{greeting}</h1>
        <p>{formattedDate}</p>
      </div>

      <div className="calendar-grid">
        <section className="calendar card">
          <header className="calendar-header">
            <h2>Calendário mensal</h2>
            <span>
              {MONTH_NAMES[now.getMonth()]} {now.getFullYear()}
            </span>
          </header>
          <div className="calendar-weekdays">
            {WEEKDAY_NAMES.map((name) => (
              <div key={name}>{name}</div>
            ))}
          </div>
          <div className="calendar-days">
            {monthCells.map((cell, index) => (
              <div
                key={`${cell.day ?? 'empty'}-${index}`}
                className={`calendar-day${cell.isToday ? ' is-today' : ''}${
                  cell.day ? '' : ' is-empty'
                }`}
              >
                {cell.day ?? ''}
              </div>
            ))}
          </div>
        </section>

        <section className="calendar card">
          <header className="calendar-header">
            <h2>Calendário semanal</h2>
            <span>
              Semana de {weekDays[0].date.getDate()} de {MONTH_NAMES[weekDays[0].date.getMonth()]}
            </span>
          </header>
          <div className="week-list">
            {weekDays.map((day) => (
              <div key={day.date.toISOString()} className={`week-day${day.isToday ? ' is-today' : ''}`}>
                <div className="week-day-name">{WEEKDAY_NAMES[day.date.getDay()]}</div>
                <div className="week-day-number">{day.date.getDate()}</div>
              </div>
            ))}
          </div>
        </section>
      </div>
    </div>
  );
}
