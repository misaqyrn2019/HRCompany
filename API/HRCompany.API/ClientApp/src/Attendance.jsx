import React, { useCallback, useEffect, useMemo, useRef, useState } from 'react';
import { api } from './api.js';

const dayFormatter = new Intl.DateTimeFormat('fa-IR', { dateStyle: 'medium' });
const timeFormatter = new Intl.DateTimeFormat('fa-IR', { timeStyle: 'medium' });
const numberFormatter = new Intl.NumberFormat('fa-IR');
const isoDay = value => value.slice(0, 10);
const formatDay = value => dayFormatter.format(new Date(`${isoDay(value)}T00:00:00`));
const typeLabel = type => type ? 'خروج' : 'ورود';

export function workdaysPath(from, to, team, personnelId) {
  const query = new URLSearchParams({ from, to });
  if (team) query.set('allPersonnel', 'true');
  if (team && personnelId) query.set('personnelId', personnelId);
  return `InOutTime/workdays?${query}`;
}

function summarize(records) {
  const sorted = [...records].sort((a, b) => a.dateTime.localeCompare(b.dateTime) || a.id - b.id);
  const days = new Map();
  sorted.forEach(record => {
    const key = `${record.idPersonnel}/${isoDay(record.workDate)}`;
    if (!days.has(key)) days.set(key, []);
    days.get(key).push(record);
  });
  const rows = [];
  let incomplete = 0;
  let elapsed = 0;
  for (const [key, day] of days.entries()) {
    const missingEntry = day[0].type;
    const missingExit = !day.at(-1).type;
    if (missingEntry || missingExit) incomplete++;
    const status = missingEntry && missingExit ? 'ورود و خروج ناقص' :
      missingEntry ? 'ورود ثبت نشده' : missingExit ? 'خروج ثبت نشده' : '';
    day.forEach((record, index) => {
      const next = day[index + 1];
      if (!record.type && next?.type) elapsed += new Date(next.dateTime) - new Date(record.dateTime);
    });
    rows.push({ key, punches: day, status, ...day[0] });
  }
  return { rows: rows.reverse(), sorted: sorted.reverse(), incomplete, minutes: Math.floor(elapsed / 60000) };
}

function CorrectionDialog({ editor, people, maxDate, onClose, onSave }) {
  const dialog = useRef(null);
  const [personnelId, setPersonnelId] = useState(editor.personnelId);
  const [dateTime, setDateTime] = useState(editor.dateTime);
  const [error, setError] = useState('');
  const [busy, setBusy] = useState(false);
  useEffect(() => { dialog.current.showModal(); }, []);

  const submit = async event => {
    event.preventDefault();
    setError('');
    setBusy(true);
    try {
      await onSave(editor.id, Number(personnelId), dateTime);
    } catch (reason) {
      setError(reason.message);
      setBusy(false);
    }
  };

  return <dialog ref={dialog} className="edit-modal attendance-dialog" aria-labelledby="correction-title"
      onCancel={event => { event.preventDefault(); if (!busy) onClose(); }}>
    <form onSubmit={submit}>
      <h2 id="correction-title">{editor.id ? 'ویرایش تردد' : 'افزودن تردد اصلاحی'}</h2>
      <div className="form-grid">
        <label>پرسنل{editor.id
          ? <input value={editor.personnelName || personnelId} readOnly />
          : <select value={personnelId} required onChange={event => setPersonnelId(event.target.value)}>
              <option value="">انتخاب پرسنل</option>
              {people.map(person => <option key={person.id} value={person.id}>{personLabel(person)}</option>)}
            </select>}
        </label>
        <label>تاریخ و ساعت<input type="datetime-local" step="1" required
          min="1753-01-01T00:00" max={`${maxDate}T23:59:59`} value={dateTime}
          onChange={event => setDateTime(event.target.value)} /></label>
      </div>
      {error && <p className="error-message" role="alert">{error}</p>}
      <div className="modal-actions">
        <button type="submit" className="primary-button" disabled={busy}>{busy ? 'در حال ذخیره…' : 'ذخیره تردد'}</button>
        <button type="button" className="secondary-button" disabled={busy} onClick={onClose}>انصراف</button>
      </div>
    </form>
  </dialog>;
}

function personLabel(person) {
  const name = person.name.trim() || person.userName || `#${person.id}`;
  return person.enabled ? name : `${name} (غیرفعال)`;
}

export function Attendance({ token, profile, team = false, onExpired }) {
  const today = isoDay(team ? profile.today : profile.todayWorkDate);
  const maxDate = isoDay(profile.today);
  const [filters, setFilters] = useState({ from: today, to: today, personnelId: '' });
  const [draft, setDraft] = useState(filters);
  const [people, setPeople] = useState([]);
  const [peopleError, setPeopleError] = useState('');
  const [records, setRecords] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [filterError, setFilterError] = useState('');
  const [notice, setNotice] = useState('');
  const [busy, setBusy] = useState(false);
  const [editor, setEditor] = useState(null);
  const [revision, setRevision] = useState(0);

  useEffect(() => {
    if (!team) return;
    const controller = new AbortController();
    api('InOutTime/personnel', token, { signal: controller.signal }).then(setPeople).catch(reason => {
      if (reason.name === 'AbortError') return;
      if (reason.unauthorized) onExpired();
      else setPeopleError(reason.message);
    });
    return () => controller.abort();
  }, [team, token, onExpired]);

  useEffect(() => {
    const controller = new AbortController();
    setLoading(true);
    setError('');
    setRecords([]);
    api(workdaysPath(filters.from, filters.to, team, filters.personnelId), token, {
      signal: controller.signal,
    }).then(setRecords).catch(reason => {
      if (reason.name === 'AbortError') return;
      if (reason.unauthorized) onExpired();
      else setError(reason.message);
    }).finally(() => {
      if (!controller.signal.aborted) setLoading(false);
    });
    return () => controller.abort();
  }, [filters, team, token, revision, onExpired]);

  const handleError = useCallback(reason => {
    if (reason.unauthorized) onExpired();
    else setError(reason.message);
  }, [onExpired]);

  const applyFilters = event => {
    event.preventDefault();
    const days = (Date.parse(draft.to) - Date.parse(draft.from)) / 86400000;
    if (days < 0 || days > 92) {
      setFilterError('پایان بازه باید پس از شروع و فاصله حداکثر ۹۳ روز باشد.');
      return;
    }
    setFilterError('');
    setNotice('');
    setFilters({ ...draft });
  };

  const punch = async () => {
    setBusy(true);
    setNotice('');
    setError('');
    try {
      const saved = await api('InOutTime', token, { method: 'POST', body: '{}' });
      const timestamp = new Date(saved.dateTime);
      setNotice(`${typeLabel(saved.type)} در ساعت ${timeFormatter.format(timestamp)} ثبت شد.`);
      setRevision(value => value + 1);
    } catch (reason) {
      handleError(reason);
    } finally {
      setBusy(false);
    }
  };

  const saveCorrection = async (id, idPersonnel, dateTime) => {
    try {
      await api(id ? 'InOutTime' : 'InOutTime/admin', token, {
        method: id ? 'PUT' : 'POST',
        body: JSON.stringify({ id, idPersonnel, dateTime }),
      });
    } catch (reason) {
      if (reason.unauthorized) onExpired();
      throw reason;
    }
    setEditor(null);
    setNotice('اصلاح تردد ذخیره شد.');
    setRevision(value => value + 1);
  };

  const remove = async record => {
    if (!window.confirm(`${typeLabel(record.type)} در ${formatDay(record.dateTime)} حذف شود؟`)) return;
    setBusy(true);
    setNotice('');
    setError('');
    try {
      await api('InOutTime', token, { method: 'DELETE', body: JSON.stringify({ id: record.id }) });
      setNotice('تردد حذف شد و سوابق روز به‌روز شدند.');
      setRevision(value => value + 1);
    } catch (reason) {
      handleError(reason);
    } finally {
      setBusy(false);
    }
  };

  const { rows, sorted, incomplete, minutes } = useMemo(() => summarize(records), [records]);
  const displayMetric = value => loading || error ? '—' : numberFormatter.format(value);
  const latest = sorted.find(record => isoDay(record.workDate) === today);

  return <>
    <section className="module-heading attendance-heading">
      <div>
        <h2>{team ? 'سوابق تردد پرسنل' : 'سوابق حضور و غیاب'}</h2>
        <p>{team ? 'ترددها را بر اساس پرسنل و روز کاری پیدا و اصلاح کنید.' :
          latest ? `آخرین تردد امروز: ${typeLabel(latest.type)}، ${timeFormatter.format(new Date(latest.dateTime))}` : 'زمان تردد هنگام ثبت از سرور دریافت می‌شود.'}</p>
      </div>
      {team
        ? <button className="primary-button" disabled={busy || people.length === 0}
            onClick={() => setEditor({ personnelId: filters.personnelId, dateTime: `${filters.from}T08:00` })}>افزودن تردد اصلاحی</button>
        : <button className="punch-button" disabled={busy} onClick={punch}>{busy ? 'در حال ثبت…' : 'ثبت تردد اکنون'}</button>}
    </section>

    {notice && <div className="notice success" role="status">{notice}</div>}
    {peopleError && <div className="notice error" role="alert">فهرست پرسنل دریافت نشد. {peopleError}</div>}

    <form className="attendance-filters" onSubmit={applyFilters}>
      {team && <label>پرسنل<select value={draft.personnelId} onChange={event => setDraft({ ...draft, personnelId: event.target.value })}>
        <option value="">همهٔ پرسنل</option>
        {people.map(person => <option key={person.id} value={person.id}>{personLabel(person)}</option>)}
      </select></label>}
      <label>از روز کاری<input type="date" value={draft.from} min="1753-01-01" max={maxDate} required
        onChange={event => setDraft({ ...draft, from: event.target.value })} /></label>
      <label>تا روز کاری<input type="date" value={draft.to} min="1753-01-01" max={maxDate} required
        onChange={event => setDraft({ ...draft, to: event.target.value })} /></label>
      <button className="secondary-button" type="submit">نمایش سوابق</button>
      {filterError && <p className="error-message" role="alert">{filterError}</p>}
    </form>

    <section className="attendance-metrics" aria-label="خلاصه سوابق">
      <article className="summary-card"><div className="card-label">ترددهای بازه</div><div className="summary-number">{displayMetric(records.length)}</div></article>
      <article className="summary-card"><div className="card-label">روزهای دارای تردد جفت‌نشده</div><div className="summary-number">{displayMetric(incomplete)}</div></article>
      <article className="summary-card"><div className="card-label">مدت بین ورود و خروج‌های جفت‌شده</div>
        <div className="summary-number">{loading || error ? '—' : `${numberFormatter.format(Math.floor(minutes / 60))} ساعت و ${numberFormatter.format(minutes % 60)} دقیقه`}</div></article>
    </section>

    <section className="table-card" aria-label="جدول سوابق تردد" aria-busy={loading}>
      <div className="table-heading">
        <h2>{formatDay(filters.from)} تا {formatDay(filters.to)}</h2>
        <button className="secondary-button" onClick={() => setRevision(value => value + 1)} disabled={loading}>تازه‌سازی</button>
      </div>
      {error && <div className="notice error attendance-error" role="alert">{error}</div>}
      {loading ? <div className="empty-state" role="status">در حال دریافت سوابق…</div> :
        rows.length === 0 ? <div className="empty-state">{error ? 'سوابق قابل نمایش نیست.' : 'ترددی در این بازه پیدا نشد.'}</div> :
        <div className="table-scroll"><table className="team-attendance-table">
          <thead><tr>
            {team && <th>پرسنل</th>}<th>روز کاری</th><th>ترددها</th><th>وضعیت</th>
          </tr></thead>
          <tbody>{rows.map(day => <tr key={day.key}>
            {team && <td>{day.personnelName || (day.idPersonnel ? `#${day.idPersonnel}` : '—')}</td>}
            <td>{formatDay(day.workDate)}</td>
            <td><details className="team-punch-details">
              <summary>{numberFormatter.format(day.punches.length)} تردد</summary>
              <ul>{day.punches.map(record => <li key={record.id}>
                <span className={`event-pill ${record.type ? 'exit' : 'entry'}`}>{typeLabel(record.type)}</span>
                <span>{formatDay(record.dateTime)}، {timeFormatter.format(new Date(record.dateTime))}</span>
                <span className="source-label">{record.source === 'Admin' ? 'اصلاح مدیر' : record.source === 'Web' ? 'وب' : record.source || 'قدیمی'}</span>
                {team && <div className="row-actions">
                  <button disabled={busy || !record.idPersonnel} onClick={() => setEditor({
                    id: record.id, personnelId: record.idPersonnel, personnelName: record.personnelName,
                    dateTime: record.dateTime.slice(0, 19),
                  })}>ویرایش</button>
                  <button className="delete-action" disabled={busy} onClick={() => remove(record)}>حذف</button>
                </div>}
              </li>)}</ul>
            </details></td>
            <td className={day.status ? 'incomplete-label' : 'complete-label'}>{day.status || 'جفت‌شده'}</td>
          </tr>)}</tbody>
        </table></div>}
    </section>
    {editor && <CorrectionDialog editor={editor} people={people} maxDate={maxDate}
      onClose={() => setEditor(null)} onSave={saveCorrection} />}
  </>;
}
