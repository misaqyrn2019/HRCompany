import React, { useEffect, useRef, useState } from 'react';
import { api } from './api.js';

export const dateLabel = value => value ? new Intl.DateTimeFormat('fa-IR', {
  dateStyle: 'medium', timeZone: 'UTC',
}).format(new Date(`${value.slice(0, 10)}T00:00:00Z`)) : '—';

export const numberLabel = value => new Intl.NumberFormat('fa-IR').format(value);
export const durationLabel = value => value == null ? '—' :
  `${value < 0 ? 'منفی ' : ''}${numberLabel(Math.floor(Math.abs(value) / 60))} ساعت و ${numberLabel(Math.abs(value) % 60)} دقیقه`;

const kinds = {
  1: 'اصلاح تردد', 2: 'مرخصی استحقاقی روزانه', 3: 'مرخصی استحقاقی ساعتی',
  4: 'مأموریت روزانه', 5: 'مأموریت ساعتی', 6: 'افزایش سهمیه مرخصی',
};
const statuses = {
  1: 'در انتظار تأیید سرپرست', 2: 'در انتظار تأیید منابع انسانی', 3: 'تأیید نهایی',
  4: 'رد شده توسط سرپرست', 5: 'رد شده توسط منابع انسانی',
};

export function useWorkflowResource(path, token, onExpired) {
  const [revision, setRevision] = useState(0);
  const [resource, setResource] = useState({ loading: true });
  useEffect(() => {
    const controller = new AbortController();
    setResource({ loading: true });
    api(path, token, { signal: controller.signal }).then(data => {
      if (!controller.signal.aborted) setResource({ data });
    }).catch(error => {
      if (controller.signal.aborted) return;
      if (error.unauthorized) onExpired();
      else setResource({ error: error.message });
    });
    return () => controller.abort();
  }, [path, token, onExpired, revision]);
  return { ...resource, reload: () => setRevision(value => value + 1) };
}

export function WorkflowDialog({ title, onClose, action, onSubmit, children, onExpired }) {
  const dialog = useRef(null);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState('');
  useEffect(() => {
    const element = dialog.current;
    element.showModal();
    return () => element.close();
  }, []);
  const submit = async event => {
    event.preventDefault();
    const values = Object.fromEntries(new FormData(event.currentTarget));
    setBusy(true);
    setError('');
    try {
      await onSubmit(values);
      onClose();
    } catch (reason) {
      if (reason.unauthorized) onExpired();
      else setError(reason.message);
    } finally {
      setBusy(false);
    }
  };
  return <dialog ref={dialog} className="edit-modal workflow-dialog" aria-label={title}
    onCancel={event => { event.preventDefault(); if (!busy) onClose(); }}>
    <form onSubmit={submit}>
      <h2>{title}</h2>
      <fieldset className="form-grid workflow-fields" disabled={busy}>{children}</fieldset>
      {error && <p role="alert" className="error-message">{error}</p>}
      <div className="modal-actions">
        <button type="submit" className="primary-button" disabled={busy}>{busy ? 'در حال ثبت…' : action}</button>
        <button type="button" className="secondary-button" onClick={onClose} disabled={busy}>انصراف</button>
      </div>
    </form>
  </dialog>;
}

export function requestKinds(day, today) {
  const allowed = [];
  if (day.canRequestHourly) allowed.push(3, 5);
  if (day.canRequestDaily) allowed.push(2, 4);
  if (day.workDate <= today) allowed.push(1);
  return allowed;
}

export function RequestForm({ selectedDay, date, token, onClose, onSaved, onExpired }) {
  const allowed = selectedDay?.requestKinds ?? [6];
  const [kind, setKind] = useState(allowed[0]);
  const startDate = selectedDay?.workDate ?? date;
  const fromTime = clockLabel(selectedDay?.gapStart) || '08:00';
  const toTime = clockLabel(selectedDay?.gapEnd) || '16:00';
  const daily = kind === 2 || kind === 4;
  const hourly = kind === 3 || kind === 5;
  const correction = kind === 1;
  const overnight = hourly && selectedDay?.gapEnd?.slice(0, 10) > (selectedDay.gapStart?.slice(0, 10) ?? startDate);
  const punchIsExit = correction && selectedDay.punches.at(-1)?.type === false;
  const defaultDate = (hourly ? selectedDay.gapStart : correction ? (punchIsExit ? selectedDay.gapEnd : selectedDay.gapStart) : null)?.slice(0, 10) || startDate;
  const submit = async values => {
    const startAt = `${values.date}T${hourly || correction ? values.fromTime : '00:00'}:00`;
    const endAt = daily ? startAt : hourly ? `${values.endDate || values.date}T${values.toTime}:00` : null;
    if (hourly && endAt <= startAt) throw new Error('پایان بازه باید پس از شروع باشد.');
    const minutes = kind === 6 ? Number(values.days) * 480 + Number(values.hours) * 60 + Number(values.minutes) : null;
    if (kind === 6 && (minutes < 1 || minutes > 44640)) throw new Error('مقدار درخواست باید بین ۱ دقیقه و ۹۳ روز باشد.');
    await api('workflow/requests', token, { method: 'POST', body: JSON.stringify({
      kind, startAt, endAt, description: values.description.trim(),
      minutes,
      workDate: correction ? selectedDay.workDate : null,
    }) });
    onSaved();
  };
  return <WorkflowDialog title={selectedDay ? 'ثبت درخواست کارکرد' : kinds[6]} action="ارسال به سرپرست" onClose={onClose} onSubmit={submit} onExpired={onExpired}>
    {selectedDay && <label className="form-field wide">نوع درخواست<select value={kind} onChange={event => setKind(Number(event.target.value))}>
      {allowed.map(id => <option key={id} value={id}>{kinds[id]}</option>)}
    </select></label>}
    <label>تاریخ<input key={`date-${kind}`} name="date" type="date" min="1900-01-01" max="2100-12-31" defaultValue={defaultDate} readOnly={daily} required /></label>
    {(hourly || correction) && <label>ساعت {hourly ? 'شروع' : 'تردد'}<input key={`time-${kind}`} name="fromTime" type="time"
      defaultValue={punchIsExit ? toTime : fromTime} required /></label>}
    {overnight && <label>تاریخ پایان<input name="endDate" type="date" defaultValue={selectedDay.gapEnd.slice(0, 10)} required /></label>}
    {hourly && <label>ساعت پایان<input name="toTime" type="time" defaultValue={toTime} required /></label>}
    {kind === 6 && <fieldset className="policy-duration form-field wide"><legend>مقدار درخواست</legend>
      <label>روز<input name="days" type="number" min="0" max="93" defaultValue="0" required /></label>
      <label>ساعت<input name="hours" type="number" min="0" max="7" defaultValue="0" required /></label>
      <label>دقیقه<input name="minutes" type="number" min="0" max="59" defaultValue="0" required /></label>
    </fieldset>}
    <label className="form-field wide">توضیحات<textarea name="description" required maxLength={1000} /></label>
  </WorkflowDialog>;
}

export const clockLabel = value => value ? (value.includes('T') ? value.slice(11, 16) : value.slice(0, 5)) : '';

function requestRange(request) {
  if (request.kind === 6) return `${dateLabel(request.startAt)} · ${durationLabel(request.minutes)}`;
  if (request.kind === 2 || request.kind === 4) return dateLabel(request.startAt);
  const start = `${dateLabel(request.startAt)} · ${clockLabel(request.startAt)}`;
  if (!request.endAt) return start;
  const endDate = request.startAt.slice(0, 10) !== request.endAt.slice(0, 10) ? `${dateLabel(request.endAt)} · ` : '';
  return `${start} تا ${endDate}${clockLabel(request.endAt)}`;
}

export function Requests({ token, profile, mode = 'mine', onExpired }) {
  const mine = mode === 'mine';
  const resource = useWorkflowResource(`workflow/${mine ? 'mine' : 'inbox'}`, token, onExpired);
  const [review, setReview] = useState(null);
  const [extraRequest, setExtraRequest] = useState(false);
  const [notice, setNotice] = useState('');
  const rows = resource.data ?? [];
  const visibleRows = mine ? rows : rows.filter(row => mode === 'admin' ? [2, 3, 5].includes(row.status) : row.managerId === profile.id);
  const canReview = row => mode === 'admin' ? row.status === 2 && row.managerId !== profile.id : row.status === 1;
  const saveReview = async values => {
    await api(`workflow/requests/${review.id}/${mode}-review`, token, {
      method: 'POST', body: JSON.stringify({ approved: review.approved, description: values.description.trim() }),
    });
    setNotice('نتیجه بررسی ثبت شد.');
    resource.reload();
  };
  const title = mine ? 'درخواست‌های من' : mode === 'admin' ? 'تأیید نهایی درخواست‌ها' : 'درخواست‌های تیم';
  return <>
    <section className="module-heading attendance-heading"><div><h2>{title}</h2></div>
      {mine && <button className="primary-button" onClick={() => setExtraRequest(true)}>درخواست افزایش سهمیه مرخصی</button>}
    </section>
    {notice && <div className="notice success" role="status">{notice}</div>}
    <section className="table-card" aria-label={title} aria-busy={Boolean(resource.loading)}>
      {resource.loading && <div className="empty-state" role="status">در حال دریافت درخواست‌ها…</div>}
      {resource.error && <div className="notice error attendance-error" role="alert">{resource.error}<button onClick={resource.reload}>تلاش دوباره</button></div>}
      {!resource.loading && !resource.error && visibleRows.length === 0 && <div className="empty-state">درخواستی برای نمایش وجود ندارد.</div>}
      {visibleRows.length > 0 && <div className="table-scroll"><table className="workflow-table">
        <thead><tr>{!mine && <th>کارمند</th>}<th>درخواست</th><th>بازه</th><th>توضیحات</th><th>وضعیت</th>{!mine && <th>بررسی</th>}</tr></thead>
        <tbody>{visibleRows.map(row => <tr key={row.id}>
          {!mine && <td>{row.personnelName || numberLabel(row.personnelId)}</td>}
          <td>{kinds[row.kind]}</td><td>{requestRange(row)}</td>
          <td className="workflow-description"><span>{row.description || '—'}</span>
            {row.managerDescription && <small>نظر سرپرست · {row.managerDescription}</small>}
            {row.adminDescription && <small>نظر منابع انسانی · {row.adminDescription}</small>}
          </td>
          <td><span className={`event-pill ${row.status === 3 ? 'entry' : 'exit'}`}>{statuses[row.status]}</span></td>
          {!mine && <td>{canReview(row) ? <div className="row-actions">
            <button onClick={() => setReview({ ...row, approved: true })}>تأیید</button>
            <button className="delete-action" onClick={() => setReview({ ...row, approved: false })}>رد</button>
          </div> : mode === 'admin' && row.status === 2 ? 'در انتظار مدیر دیگر' : '—'}</td>}
        </tr>)}</tbody>
      </table></div>}
    </section>
    {review && <WorkflowDialog title={`${review.approved ? 'تأیید' : 'رد'} ${kinds[review.kind]}`} action="ثبت نتیجه"
      onClose={() => setReview(null)} onSubmit={saveReview} onExpired={onExpired}>
      <label className="form-field wide">توضیحات بررسی<textarea name="description" required maxLength={1000} /></label>
    </WorkflowDialog>}
    {extraRequest && <RequestForm date={profile.todayWorkDate?.slice(0, 10)} token={token} onExpired={onExpired}
      onClose={() => setExtraRequest(false)} onSaved={() => { setNotice('درخواست به سرپرست ارسال شد.'); resource.reload(); }} />}
  </>;
}
