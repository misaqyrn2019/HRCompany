import React, { useState } from 'react';
import { api } from './api.js';
import { dateLabel, numberLabel, useWorkflowResource, WorkflowDialog } from './Workflow.jsx';

export function Personnel({ token, onExpired }) {
  const resource = useWorkflowResource('workflow/personnel', token, onExpired);
  const [editor, setEditor] = useState(null);
  const [notice, setNotice] = useState('');
  const people = resource.data ?? [];
  const names = new Map(people.map(person => [person.id, person.name]));
  const save = async values => {
    const managerId = values.managerId ? Number(values.managerId) : null;
    const editing = Boolean(editor.id);
    const body = editing ? { managerId } : {
      name: values.name.trim(), family: values.family.trim(), userName: values.userName.trim(), password: values.password, managerId,
    };
    await api(editing ? `workflow/personnel/${editor.id}/manager` : 'workflow/personnel', token, {
      method: editing ? 'PUT' : 'POST', body: JSON.stringify(body),
    });
    setNotice(editing ? 'سرپرست ذخیره شد.' : 'حساب کارمند ایجاد شد.');
    resource.reload();
  };
  return <>
    <section className="module-heading attendance-heading"><div><h2>حساب‌ها و سرپرستان</h2></div>
      <button className="primary-button" onClick={() => setEditor({})} disabled={!resource.data}>ایجاد حساب کارمند</button>
    </section>
    {notice && <div className="notice success" role="status">{notice}</div>}
    <section className="table-card" aria-label="پرسنل" aria-busy={Boolean(resource.loading)}>
      {resource.loading && <div className="empty-state" role="status">در حال دریافت پرسنل…</div>}
      {resource.error && <div className="notice error attendance-error" role="alert">{resource.error}<button onClick={resource.reload}>تلاش دوباره</button></div>}
      {resource.data && <div className="table-scroll"><table className="workflow-table">
        <thead><tr><th>نام</th><th>نام کاربری</th><th>نقش</th><th>سرپرست</th><th>عملیات</th></tr></thead>
        <tbody>{people.map(person => <tr key={person.id}>
          <td>{person.name}{!person.enable && <small className="workday-credit">غیرفعال</small>}</td>
          <td><bdi>{person.userName}</bdi></td><td>{person.isAdmin ? 'مدیر سامانه' : 'کارمند'}</td>
          <td>{person.managerId ? names.get(person.managerId) || numberLabel(person.managerId) : '—'}</td>
          <td><div className="row-actions"><button onClick={() => setEditor(person)}>تغییر سرپرست</button></div></td>
        </tr>)}</tbody>
      </table></div>}
    </section>
    {editor && <WorkflowDialog title={editor.id ? `سرپرست ${editor.name}` : 'ایجاد حساب کارمند'} action="ذخیره"
      onSubmit={save} onClose={() => setEditor(null)} onExpired={onExpired}>
      {!editor.id && <>
        <label>نام<input name="name" maxLength={50} required /></label>
        <label>نام خانوادگی<input name="family" maxLength={50} required /></label>
        <label>نام کاربری<input name="userName" maxLength={50} autoComplete="off" required /></label>
        <label>رمز عبور<input type="password" name="password" maxLength={128} autoComplete="new-password" required /></label>
      </>}
      <label className="form-field wide">سرپرست<select name="managerId" defaultValue={editor.managerId ?? ''}>
        <option value="">بدون سرپرست</option>
        {people.filter(person => person.id !== editor.id && (person.enable || person.id === editor.managerId))
          .map(person => <option key={person.id} value={person.id}>{person.name}</option>)}
      </select></label>
    </WorkflowDialog>}
  </>;
}

const policyDurations = [
  { name: 'monthlyLeaveMinutes', label: 'سهمیه مرخصی', min: 0, max: 44640, days: true },
  { name: 'overtimeLimitMinutes', label: 'سقف اضافه‌کاری', min: 0, max: 44640 },
  { name: 'dailyWorkMinutes', label: 'مدت روز پیش‌فرض', min: 1, max: 1439 },
  { name: 'wednesdayWorkMinutes', label: 'موظفی چهارشنبه', min: 1, max: 1439 },
  { name: 'monthlyRegularMinutes', label: 'سقف کارکرد عادی', min: 0, max: 44640 },
];

function PolicyDuration({ field, minutes, disabled }) {
  return <fieldset className="policy-duration" disabled={disabled}>
    <legend>{field.label}</legend>
    {field.days && <label>روز<input type="number" name={`${field.name}Days`} min="0" max={Math.floor(field.max / 480)}
      required defaultValue={Math.floor(minutes / 480)} /></label>}
    <label>ساعت<input type="number" name={`${field.name}Hours`} min="0" max={field.days ? 7 : Math.floor(field.max / 60)}
      required defaultValue={Math.floor((field.days ? minutes % 480 : minutes) / 60)} /></label>
    <label>دقیقه<input type="number" name={`${field.name}Remainder`} min="0" max="59"
      required defaultValue={minutes % 60} /></label>
  </fieldset>;
}

function PolicyForm({ data, token, path, onExpired, onSaved }) {
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState('');
  const save = async event => {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    const body = { flexMinutes: Number(form.get('flexMinutes')) };
    for (const field of policyDurations) {
      const minutes = Number(form.get(`${field.name}Days`)) * 480
        + Number(form.get(`${field.name}Hours`)) * 60 + Number(form.get(`${field.name}Remainder`));
      if (minutes < field.min || minutes > field.max) {
        setError(`مقدار «${field.label}» باید بین ${numberLabel(field.min)} و ${numberLabel(field.max)} دقیقه باشد.`);
        return;
      }
      body[field.name] = minutes;
    }
    setBusy(true);
    setError('');
    try {
      await api(path, token, { method: 'PUT', body: JSON.stringify(body) });
      onSaved();
    } catch (reason) {
      if (reason.unauthorized) onExpired();
      else setError(reason.message);
    } finally {
      setBusy(false);
    }
  };
  return <form className="attendance-filters worktime-policy-form" onSubmit={save}>
    <h3>ماه شمسی از {dateLabel(data.monthStart)}</h3>
    <div className="policy-duration-grid">
      {policyDurations.map(field => <PolicyDuration key={field.name} field={field} minutes={data[field.name]} disabled={busy} />)}
      <fieldset className="policy-duration" disabled={busy}><legend>شناوری</legend>
        <label>دقیقه<input type="number" name="flexMinutes" min="0" max="720" required defaultValue={data.flexMinutes} /></label>
      </fieldset>
    </div>
    <button className="primary-button" disabled={busy}>{busy ? 'در حال ذخیره…' : 'ذخیره سیاست ماهانه'}</button>
    {error && <p className="error-message" role="alert">{error}</p>}
  </form>;
}

export function WorktimePolicy({ token, profile, onExpired }) {
  const [date, setDate] = useState(profile.today.slice(0, 10));
  const [draft, setDraft] = useState(date);
  const [notice, setNotice] = useState('');
  const path = `worktime/policy?date=${date}`;
  const resource = useWorkflowResource(path, token, onExpired);
  return <>
    <section className="module-heading attendance-heading"><div><h2>سیاست ماهانه کارکرد</h2>
      <p>برای انتخاب ماه شمسی، یک تاریخ از همان ماه انتخاب کنید.</p></div></section>
    {notice && <div className="notice success" role="status">{notice}</div>}
    <form className="attendance-filters" onSubmit={event => { event.preventDefault(); setNotice(''); setDate(draft); }}>
      <label>تاریخ در ماه مورد نظر<input type="date" min="1900-01-01" max="2100-12-31" value={draft} onChange={event => setDraft(event.target.value)} required /></label>
      <button className="secondary-button">نمایش سیاست</button>
    </form>
    {resource.loading && <div className="empty-state" role="status">در حال دریافت سیاست ماهانه…</div>}
    {resource.error && <div className="notice error" role="alert">{resource.error}<button onClick={resource.reload}>تلاش دوباره</button></div>}
    {resource.data && <PolicyForm key={date} data={resource.data} token={token} path={path} onExpired={onExpired}
      onSaved={() => { setNotice('سیاست ماهانه ذخیره شد.'); resource.reload(); }} />}
  </>;
}
