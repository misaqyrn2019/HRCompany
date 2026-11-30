import React, { useState } from 'react';
import { api } from './api.js';
import { clockLabel, dateLabel, durationLabel, numberLabel, RequestForm, requestKinds, useWorkflowResource } from './Workflow.jsx';

const persianDay = new Intl.DateTimeFormat('en-u-ca-persian', { day: 'numeric', timeZone: 'UTC' });
const weekday = new Intl.DateTimeFormat('fa-IR', { weekday: 'long', timeZone: 'UTC' });
const asDate = value => new Date(`${value}T00:00:00Z`);

function monthStart(date) {
  const day = asDate(date);
  day.setUTCDate(day.getUTCDate() - Number(persianDay.format(day)) + 1);
  return day.toISOString().slice(0, 10);
}

function leaveLabel(value) {
  if (value == null) return '—';
  const days = Math.floor(Math.abs(value) / 480);
  return `${value < 0 ? 'منفی ' : ''}${days ? `${numberLabel(days)} روز و ` : ''}${durationLabel(Math.abs(value) % 480)}`;
}

function Balance({ token, date, onExpired }) {
  const { loading, error, data, reload } = useWorkflowResource(`worktime/balance?date=${date}`, token, onExpired);
  return <section className="worktime-balance" aria-label="مانده مرخصی و اضافه‌کاری" aria-busy={Boolean(loading)}>
    <h2>مانده مرخصی و اضافه‌کاری</h2>
    {error && <div className="notice error" role="alert">{error}<button onClick={reload}>تلاش دوباره</button></div>}
    <div className="attendance-metrics">
      <article className="summary-card"><div className="card-label">مانده مرخصی تا پایان ماه</div>
        <div className="summary-number">{leaveLabel(data?.monthBalanceMinutes)}</div>
        {data && <div className="summary-caption">تا {dateLabel(data.monthEnd)} · سهمیه این ماه {leaveLabel(data.monthlyLeaveMinutes)}</div>}
        {data && <div className="summary-caption">مصرف این ماه · {numberLabel(data.dailyLeaveCount)} روز و {durationLabel(data.hourlyLeaveMinutes)}</div>}
      </article>
      <article className="summary-card"><div className="card-label">مانده پیش‌بینی‌شده تا پایان سال</div>
        <div className="summary-number">{leaveLabel(data?.yearBalanceMinutes)}</div>
        {data && <div className="summary-caption">تا {dateLabel(data.yearEnd)} · پیش‌خور مرخصی {leaveLabel(data.advanceMinutes)}</div>}
      </article>
      <article className="summary-card"><div className="card-label">اضافه‌کاری قابل احتساب این ماه</div>
        <div className="summary-number">{durationLabel(data?.creditedOvertimeMinutes)}</div>
        {data && <div className="summary-caption">سقف ماهانه {durationLabel(data.overtimeLimitMinutes)} · کارکرد {durationLabel(data.earnedOvertimeMinutes)}</div>}
      </article>
    </div>
  </section>;
}

const approvedLabels = { DailyLeave: 'مرخصی روزانه', HourlyLeave: 'مرخصی ساعتی', DailyMission: 'مأموریت روزانه', HourlyMission: 'مأموریت ساعتی', AttendanceCorrection: 'اصلاح تردد' };

export function Workdays({ token, profile, onExpired }) {
  const today = profile.todayWorkDate.slice(0, 10);
  const maxDate = '2100-12-31';
  const [range, setRange] = useState({ from: monthStart(today), to: today });
  const [draft, setDraft] = useState(range);
  const [selectedDay, setSelectedDay] = useState(null);
  const [punching, setPunching] = useState(false);
  const [notice, setNotice] = useState('');
  const [error, setError] = useState('');
  const [balanceRevision, setBalanceRevision] = useState(0);
  const resource = useWorkflowResource(`worktime/days?${new URLSearchParams(range)}`, token, onExpired);
  const applyRange = event => {
    event.preventDefault();
    if (Date.parse(draft.to) - Date.parse(draft.from) > 92 * 86400000) {
      setError('بازه حداکثر ۹۳ روز است.');
      return;
    }
    setError('');
    setRange(draft);
  };
  const refresh = () => {
    resource.reload();
    setBalanceRevision(value => value + 1);
  };
  const punch = async () => {
    setPunching(true);
    setError('');
    setNotice('');
    try {
      const punch = await api('InOutTime', token, { method: 'POST', body: '{}' });
      setNotice(`${punch.type ? 'خروج' : 'ورود'} در ساعت ${clockLabel(punch.dateTime)} ثبت شد.`);
      refresh();
    } catch (reason) {
      if (reason.unauthorized) onExpired();
      else setError(reason.message);
    } finally {
      setPunching(false);
    }
  };
  return <>
    <section className="module-heading attendance-heading">
      <div><h2>{profile.name}</h2><p>{weekday.format(asDate(today))}، {dateLabel(today)}</p></div>
      <button className="punch-button" disabled={punching} onClick={punch}>{punching ? 'در حال ثبت…' : 'ثبت تردد اکنون'}</button>
    </section>
    {notice && <div className="notice success" role="status">{notice}</div>}
    {error && <div className="notice error" role="alert">{error}</div>}
    <Balance key={`${range.to}-${balanceRevision}`} date={range.to} token={token} onExpired={onExpired} />
    <form className="attendance-filters" onSubmit={applyRange}>
      <label>از تاریخ<input type="date" value={draft.from} min="1900-01-01" max={draft.to || maxDate} required onChange={event => setDraft({ ...draft, from: event.target.value })} /></label>
      <label>تا تاریخ<input type="date" value={draft.to} min={draft.from} max={maxDate} required onChange={event => setDraft({ ...draft, to: event.target.value })} /></label>
      <button className="secondary-button" type="submit">نمایش روزها</button>
    </form>
    <section className="table-card" aria-label="کارکرد روزانه" aria-busy={Boolean(resource.loading)}>
      <div className="table-heading"><div><h2>کارکرد روزانه</h2><p>{dateLabel(range.from)} تا {dateLabel(range.to)}</p></div>
        <button className="secondary-button" disabled={resource.loading} onClick={refresh}>تازه‌سازی</button>
      </div>
      {resource.loading && <div className="empty-state" role="status">در حال دریافت کارکرد…</div>}
      {resource.error && <div className="notice error attendance-error" role="alert">{resource.error}</div>}
      {resource.data && <div className="table-scroll"><table className="workday-table">
        <thead><tr><th>روز</th><th>ترددها</th><th>موظفی</th><th>کارکرد</th><th>کسری</th><th>وضعیت</th><th>درخواست</th></tr></thead>
        <tbody>{[...resource.data].sort((a, b) => b.workDate.localeCompare(a.workDate)).map(summary => {
          const day = { ...summary, workDate: summary.workDate.slice(0, 10) };
          const scheduled = day.requiredMinutes > 0;
          const incomplete = scheduled && !day.complete;
          const approved = day.approvedKinds.map(kind => approvedLabels[kind]).filter(Boolean);
          const actions = incomplete ? requestKinds(day, today) : [];
          return <tr key={day.workDate}>
            <td className="date-cell"><strong>{weekday.format(asDate(day.workDate))}</strong><br />{dateLabel(day.workDate)}</td>
            <td>{day.punches.length ? <div className="workday-punches">{day.punches.map(punch =>
              <span key={punch.id} className={`event-pill ${punch.type ? 'exit' : 'entry'}`}>{punch.type ? 'خروج' : 'ورود'} <bdi>{clockLabel(punch.dateTime)}</bdi></span>
            )}</div> : '—'}</td>
            <td>{durationLabel(day.requiredMinutes)}</td>
            <td>{durationLabel(day.workedMinutes)}{day.creditedMinutes !== day.workedMinutes && <small className="workday-credit">کارکرد قابل احتساب {durationLabel(day.creditedMinutes)}</small>}</td>
            <td>{day.missingMinutes ? durationLabel(day.missingMinutes) : '—'}</td>
            <td><span className={`event-pill ${incomplete ? 'exit' : 'entry'}`}>{incomplete ? 'ناقص' : scheduled ? 'کامل' : 'تعطیل'}</span>
              {approved.length > 0 && <small className="workday-credit">{approved.join('، ')}</small>}</td>
            <td>{actions.length > 0 && <button className="secondary-button" onClick={() => setSelectedDay({ ...day, requestKinds: actions })}>ثبت درخواست</button>}</td>
          </tr>;
        })}</tbody>
      </table></div>}
    </section>
    {selectedDay && <RequestForm selectedDay={selectedDay} token={token} onExpired={onExpired}
      onClose={() => setSelectedDay(null)} onSaved={() => setNotice('درخواست به سرپرست ارسال شد.')} />}
  </>;
}
