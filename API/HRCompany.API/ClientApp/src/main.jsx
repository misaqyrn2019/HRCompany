import React, { useCallback, useEffect, useRef, useState } from 'react';
import { createRoot } from 'react-dom/client';
import { api } from './api.js';
import { Attendance, workdaysPath } from './Attendance.jsx';
import { Workdays } from './Workdays.jsx';
import { Requests } from './Workflow.jsx';
import { Personnel, WorktimePolicy } from './WorktimeAdmin.jsx';
import './styles.css';

function Login({ onLogin }) {
  const [userName, setUserName] = useState('');
  const [password, setPassword] = useState('');
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState('');

  const submit = async (event) => {
    event.preventDefault();
    setBusy(true);
    setError('');
    try {
      const result = await api('LoginServices/AccessToken', null, {
        method: 'POST', body: JSON.stringify({ userName, password }),
      });
      onLogin(result.accessToken);
    } catch (reason) {
      setError(reason.message);
    } finally {
      setBusy(false);
    }
  };

  return <main className="login-layout">
    <section className="login-card">
      <div className="brand-mark">ح</div>
      <p className="eyebrow">منابع انسانی</p>
      <h1>سامانه مدیریت تردد</h1>
      <p className="muted">برای ثبت یا مشاهده تردد وارد حساب خود شوید.</p>
      <form onSubmit={submit} className="login-form">
        <label>نام کاربری<input autoComplete="username" value={userName} onChange={e => setUserName(e.target.value)} required /></label>
        <label>رمز عبور<input type="password" autoComplete="current-password" value={password} onChange={e => setPassword(e.target.value)} required /></label>
        {error && <p className="error-message" role="alert">{error}</p>}
        <button className="primary-button" disabled={busy}>{busy ? 'در حال ورود…' : 'ورود به سامانه'}</button>
      </form>
      <p className="login-footnote">زمان هر تردد به‌صورت خودکار توسط سرور ثبت می‌شود.</p>
    </section>
  </main>;
}

const adminViews = [
  { id: 'dashboard', title: 'نمای کلی', icon: '◫' },
  { id: 'finalReview', title: 'تأیید نهایی درخواست‌ها', icon: '✓' },
  { id: 'personnel', title: 'حساب‌ها و سرپرستان', icon: '♙' },
  { id: 'monthlyPolicy', title: 'سیاست ماهانه کارکرد', icon: '◉' },
  { id: 'attendance', title: 'مدیریت تردد', icon: '◷' },
  { id: 'rules', title: 'قوانین و شیفت‌ها', icon: '◉' },
  { id: 'calendar', title: 'تقویم کاری', icon: '▦' },
  { id: 'periods', title: 'بازه‌های کاری', icon: '↔' },
  { id: 'organization', title: 'ساختار سازمانی', icon: '⌂' },
  { id: 'leaveTypes', title: 'انواع مرخصی', icon: '▤' },
  { id: 'approvals', title: 'گردش تأیید', icon: '✓' },
];

const resources = {
  rules: {
    title: 'قوانین و شیفت‌ها', route: 'RuleUser', load: 'RuleUser', id: 'id', name: 'ruleName',
    description: 'ساعت کاری، تأخیر و اضافه‌کاری را مدیریت کنید. قانون Admin سیستمی است و قابل ویرایش نیست.',
    fields: [
      { key: 'ruleName', label: 'نام قانون', type: 'text', required: true, maxLength: 50 },
      { key: 'timeStart', label: 'شروع شیفت', type: 'time', required: true },
      { key: 'timeEnd', label: 'پایان شیفت', type: 'time', required: true },
      { key: 'hourDifferently', label: 'ساعت شناوری', type: 'time' },
      { key: 'minutesDifferently', label: 'دقیقه شناوری', type: 'time' },
      { key: 'minutesLeave', label: 'مدت مرخصی', type: 'time' },
      { key: 'time', label: 'مدت کار روزانه', type: 'time' },
      { key: 'overTime', label: 'اضافه‌کاری', type: 'checkbox' },
      { key: 'thursdayOverTime', label: 'اضافه‌کاری پنجشنبه', type: 'checkbox' },
      { key: 'fridayOverTime', label: 'اضافه‌کاری جمعه', type: 'checkbox' },
      { key: 'attendanceonThursday', label: 'حضور پنجشنبه', type: 'checkbox' },
      { key: 'attendanceonFriday', label: 'حضور جمعه', type: 'checkbox' },
      { key: 'isHolidayIfMission', label: 'تعطیل در مأموریت', type: 'boolean' },
      { key: 'isHolidayIfMissionFromDate', label: 'شروع بازه مأموریت', type: 'date' },
      { key: 'isHolidayIfMissionToDate', label: 'پایان بازه مأموریت', type: 'date' },
      { key: 'isTransportaion', label: 'مشمول سرویس', type: 'boolean' },
      { key: 'isTransportaionFromDate', label: 'شروع سرویس', type: 'date' },
      { key: 'isTransportationToDate', label: 'پایان سرویس', type: 'date' },
    ], columns: ['ruleName', 'timeStart', 'timeEnd'],
  },
  calendar: {
    title: 'تقویم کاری', route: 'Calendar', id: 'id', name: 'title',
    description: 'تعطیلات، روزهای کاری ویژه و اضافه‌کاری تقویم را ثبت کنید.',
    fields: [
      { key: 'dateTime', label: 'تاریخ', type: 'date', required: true },
      { key: 'title', label: 'عنوان مناسبت', type: 'text', required: true },
      { key: 'message', label: 'توضیحات', type: 'textarea' },
      { key: 'isHoliday', label: 'روز تعطیل', type: 'boolean' },
      { key: 'isOvertime', label: 'روز اضافه‌کاری', type: 'boolean' },
    ], columns: ['dateTime', 'title', 'isHoliday', 'isOvertime'],
  },
  periods: {
    title: 'بازه‌های کاری', route: 'PeriodeDate', load: 'PeriodeDate/Api/GetAll', id: 'id', name: 'name', deleteQuery: true,
    description: 'دوره‌های کاری سامانه را برای گزارش‌گیری و محاسبات تنظیم کنید.',
    fields: [
      { key: 'name', label: 'نام بازه', type: 'text', required: true },
      { key: 'dateStart', label: 'شروع بازه', type: 'date', required: true },
      { key: 'dateEnd', label: 'پایان بازه', type: 'date', required: true },
      { key: 'message', label: 'توضیحات', type: 'textarea' },
    ], columns: ['name', 'dateStart', 'dateEnd', 'message'],
  },
  provinces: {
    title: 'استان‌ها', route: 'Province', id: 'id', name: 'name',
    fields: [{ key: 'name', label: 'نام استان', type: 'text', required: true }], columns: ['name'],
  },
  cities: {
    title: 'شهرها', route: 'City', id: 'id', name: 'name',
    fields: [
      { key: 'name', label: 'نام شهر', type: 'text', required: true },
      { key: 'idProvince', label: 'استان', type: 'select', options: 'Province', optionId: 'id', optionName: 'name', required: true },
    ], columns: ['name', 'idProvinceNavigation.name'], columnLabels: { 'idProvinceNavigation.name': 'استان' },
  },
  groups: {
    title: 'واحدها و گروه‌ها', route: 'Group', id: 'id', name: 'name',
    fields: [{ key: 'name', label: 'نام واحد', type: 'text', required: true }], columns: ['name'],
  },
  leaveTypes: {
    title: 'انواع مرخصی', route: 'TypeLeaveRequest', id: 'id', name: 'title',
    description: 'عنوان‌های قابل انتخاب در فرم درخواست مرخصی را نگهداری کنید.',
    fields: [{ key: 'title', label: 'عنوان نوع مرخصی', type: 'text', required: true }], columns: ['title'],
  },
  approvals: {
    title: 'گردش تأیید', route: 'Verify', id: 'id', name: 'title',
    description: 'تعداد مرحله‌ها و عنوان گردش تأیید را پیکربندی کنید.',
    fields: [
      { key: 'title', label: 'عنوان گردش', type: 'text', required: true },
      { key: 'levels', label: 'تعداد مرحله‌ها', type: 'number', required: true, min: 1 },
    ], columns: ['title', 'levels'],
  },
};

const fieldValue = (value, field) => {
  if (value == null) return '';
  if (field.type === 'time') return String(value).slice(0, 8);
  if (field.type === 'date') return String(value).slice(0, 10);
  if (field.type === 'boolean') return String(value);
  return value;
};

function Dashboard({ token, profile, onNavigate }) {
  const [counts, setCounts] = useState(null);
  const [error, setError] = useState('');
  useEffect(() => {
    let active = true;
    const today = profile.today.slice(0, 10);
    Promise.allSettled([
      api(workdaysPath(today, today, true), token), api('RuleUser', token), api('Calendar', token),
      api('TypeLeaveRequest', token), api('Group', token), api('Verify', token),
    ]).then(results => {
      if (!active) return;
      const values = results.map(result => result.status === 'fulfilled' && Array.isArray(result.value) ? result.value.length : null);
      setCounts({ attendance: values[0], rules: values[1], calendar: values[2], leaveTypes: values[3], groups: values[4], approvals: values[5] });
      if (values.some(value => value == null)) setError('بخشی از اطلاعات نمای کلی در دسترس نیست.');
    });
    return () => { active = false; };
  }, [token, profile.today]);

  const cards = [
    ['رویدادهای روز کاری امروز', counts?.attendance, 'ثبت و اصلاح سوابق', 'attendance'],
    ['قوانین شیفت', counts?.rules, 'تنظیم ساعت کاری', 'rules'],
    ['روزهای تقویم', counts?.calendar, 'تعطیلات و اضافه‌کاری', 'calendar'],
    ['انواع مرخصی', counts?.leaveTypes, 'تنظیم فهرست مرخصی', 'leaveTypes'],
    ['واحدهای سازمانی', counts?.groups, 'مدیریت گروه‌ها', 'organization'],
    ['گردش تأیید', counts?.approvals, 'تنظیم مرحله‌های تأیید', 'approvals'],
  ];
  return <>
    <section className="welcome-row"><div><h2>نمای کلی سامانه</h2><p>وضعیت داده‌ها و دسترسی سریع به ماژول‌های منابع انسانی</p></div><div className="today-chip"><span className="status-dot" />{new Date().toLocaleDateString('fa-IR', { weekday: 'long', day: 'numeric', month: 'long' })}</div></section>
    {error && <div className="notice error">{error}</div>}
    <section className="admin-stat-grid">{cards.map(([label, value, note, target]) => <button className="admin-stat-card" key={label} onClick={() => target && onNavigate(target)}><span>{label}</span><strong>{value == null ? '—' : value.toLocaleString('fa-IR')}</strong><small>{note}</small></button>)}</section>
    <section className="dashboard-panel">
      <h2>دسترسی سریع</h2>
      <div className="quick-links">
        {adminViews.slice(1).map(view => <button key={view.id} onClick={() => onNavigate(view.id)}>
          <span aria-hidden="true">{view.icon}</span>{view.title}<b aria-hidden="true">←</b>
        </button>)}
      </div>
    </section>
  </>;
}

function CrudPanel({ section, token, onNotice }) {
  const config = resources[section];
  const [rows, setRows] = useState([]);
  const [options, setOptions] = useState({});
  const [editor, setEditor] = useState(null);
  const [search, setSearch] = useState('');
  const [loading, setLoading] = useState(true);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState('');
  const [editorError, setEditorError] = useState('');

  const load = useCallback(async signal => {
    setLoading(true);
    setError('');
    try {
      setRows(await api(config.load || config.route, token, { signal }));
    } catch (reason) {
      if (reason.name !== 'AbortError') setError(reason.message);
    } finally {
      if (!signal?.aborted) setLoading(false);
    }
  }, [config, token]);

  useEffect(() => {
    const controller = new AbortController();
    load(controller.signal);
    const endpoints = [...new Set(config.fields.map(field => field.options).filter(Boolean))];
    Promise.all(endpoints.map(async route => [route, await api(route, token, { signal: controller.signal })]))
      .then(pairs => setOptions(Object.fromEntries(pairs)))
      .catch(reason => { if (reason.name !== 'AbortError') setError(reason.message); });
    return () => controller.abort();
  }, [config, token, load]);

  const openEditor = (row = null) => {
    const values = Object.fromEntries(config.fields.map(field => [field.key, fieldValue(row?.[field.key], field)]));
    setEditorError('');
    setEditor({ row, values });
  };

  const save = async event => {
    event.preventDefault();
    setBusy(true);
    setEditorError('');
    try {
      const body = Object.fromEntries(config.fields.map(field => [field.key, serializeField(editor.values[field.key], field)]));
      if (body.dateStart && body.dateEnd && body.dateStart > body.dateEnd) {
        throw new Error('تاریخ پایان باید بعد از تاریخ شروع یا برابر آن باشد.');
      }
      if (editor.row) body.id = editor.row[config.id];
      await api(config.route, token, { method: editor.row ? 'PUT' : 'POST', body: JSON.stringify(body) });
      setEditor(null);
      onNotice({ type: 'success', text: editor.row ? 'تغییرات ذخیره شد.' : 'رکورد اضافه شد.' });
      await load();
    } catch (reason) {
      setEditorError(reason.message);
    } finally {
      setBusy(false);
    }
  };

  const remove = async row => {
    if (!window.confirm(`«${row[config.name] ?? row[config.id]}» حذف شود؟`)) return;
    setBusy(true);
    setError('');
    try {
      const id = row[config.id];
      const path = config.deleteQuery ? `${config.route}?Id=${id}` : config.route;
      await api(path, token, { method: 'DELETE', body: config.deleteQuery ? undefined : JSON.stringify({ id }) });
      onNotice({ type: 'success', text: 'رکورد حذف شد.' });
      await load();
    } catch (reason) {
      setError(reason.message);
    } finally {
      setBusy(false);
    }
  };

  const query = search.trim().toLowerCase();
  const filtered = rows.filter(row => config.columns.some(key => String(columnValue(row, key) ?? '').toLowerCase().includes(query)));
  const labelFor = key => config.columnLabels?.[key] || config.fields.find(field => field.key === key)?.label;

  return <>
    <section className="module-heading">
      <div>
        <h2>{config.title}</h2>
        {config.description && <p>{config.description}</p>}
      </div>
      <button className="primary-button" disabled={busy || (section === 'cities' && !options.Province?.length)}
        onClick={() => openEditor()}>افزودن مورد</button>
    </section>
    {section === 'cities' && options.Province?.length === 0 && <p className="notice" role="status">برای افزودن شهر، ابتدا یک استان ثبت کنید.</p>}
    {error && <div className="notice error" role="alert">
      <span>{error}</span><button aria-label="بستن پیام" onClick={() => setError('')}>×</button>
    </div>}
    <section className="table-card admin-table-card" aria-label={config.title} aria-busy={loading}>
      <div className="admin-table-toolbar">
        <div><strong>{loading || error ? '—' : rows.length.toLocaleString('fa-IR')}</strong><span>رکورد</span></div>
        <input aria-label="جستجو" type="search" placeholder="جستجو در فهرست" value={search} onChange={event => setSearch(event.target.value)} />
        <button className="secondary-button" onClick={() => load()} disabled={loading || busy}>تازه‌سازی</button>
      </div>
      {loading ? <div className="empty-state" role="status">در حال دریافت اطلاعات…</div> :
        filtered.length === 0 ? <div className="empty-state">{error ? 'فهرست در دسترس نیست.' : rows.length ? 'نتیجه‌ای پیدا نشد.' : 'هنوز موردی ثبت نشده است.'}</div> :
        <div className="table-scroll">
          <table className="admin-table">
            <thead><tr>{config.columns.map(key => <th key={key}>{labelFor(key)}</th>)}<th>عملیات</th></tr></thead>
            <tbody>{filtered.map(row => <tr key={row[config.id]}>
              {config.columns.map(key => <td key={key}>{formatCell(columnValue(row, key), config.fields.find(field => field.key === key))}</td>)}
              <td>{section === 'rules' && row.ruleName?.trim().toLowerCase() === 'admin'
                ? <span className="system-badge">قانون سیستمی</span>
                : <div className="row-actions">
                  <button disabled={busy} onClick={() => openEditor(row)}>ویرایش</button>
                  <button className="delete-action" disabled={busy} onClick={() => remove(row)}>حذف</button>
                </div>}
              </td>
            </tr>)}</tbody>
          </table>
        </div>}
    </section>
    {editor && <ResourceEditor config={config} editor={editor} options={options} busy={busy}
      error={editorError} onClose={() => setEditor(null)} onSave={save}
      onChange={(key, value) => setEditor({ ...editor, values: { ...editor.values, [key]: value } })} />}
  </>;
}

const columnValue = (row, key) => key.split('.').reduce((value, part) => value?.[part], row);

function serializeField(value, field) {
  if (field.type === 'checkbox') return Boolean(value);
  if (field.type === 'boolean') return value === '' ? null : value === 'true';
  if (field.type === 'number' || field.type === 'select') return value === '' ? null : Number(value);
  if (field.type === 'time') return value ? `2000-01-01T${value.length === 5 ? value + ':00' : value}` : null;
  return value?.trim() || null;
}

function formatCell(value, field) {
  if (value == null) return '—';
  if (typeof value === 'boolean') return value ? 'بله' : 'خیر';
  if (field?.type === 'date') return new Date(value.slice(0, 10) + 'T00:00:00').toLocaleDateString('fa-IR');
  return value;
}

function ResourceEditor({ config, editor, options, error, busy, onClose, onChange, onSave }) {
  const modal = useRef(null);
  useEffect(() => { modal.current.showModal(); }, []);
  return <dialog ref={modal} className="edit-modal admin-editor" aria-labelledby="resource-editor-title"
      onCancel={event => { event.preventDefault(); if (!busy) onClose(); }}>
    <form onSubmit={onSave}>
      <h2 id="resource-editor-title">{editor.row ? 'ویرایش رکورد' : 'افزودن رکورد'}</h2>
      <div className="form-grid">
        {config.fields.map(field => <ResourceField key={field.key} field={field}
          value={editor.values[field.key]} options={options[field.options] ?? []}
          onChange={value => onChange(field.key, value)} />)}
      </div>
      {error && <p className="error-message" role="alert">{error}</p>}
      <div className="modal-actions">
        <button className="primary-button" disabled={busy}>{busy ? 'در حال ذخیره…' : 'ذخیره تغییرات'}</button>
        <button type="button" className="secondary-button" onClick={onClose} disabled={busy}>انصراف</button>
      </div>
    </form>
  </dialog>;
}

function ResourceField({ field, value, options, onChange }) {
  if (field.type === 'checkbox') return <label className="form-field checkbox-field">
    <input type="checkbox" checked={Boolean(value)} onChange={event => onChange(event.target.checked)} />{field.label}
  </label>;

  const props = { value, onChange: event => onChange(event.target.value), required: field.required };
  let input;
  if (field.type === 'select') {
    input = <select {...props}>
      <option value="">انتخاب کنید</option>
      {options.map(option => <option key={option[field.optionId]} value={option[field.optionId]}>{option[field.optionName]}</option>)}
    </select>;
  } else if (field.type === 'boolean') {
    input = <select {...props}><option value="">تعیین نشده</option><option value="true">بله</option><option value="false">خیر</option></select>;
  } else if (field.type === 'textarea') {
    input = <textarea {...props} />;
  } else {
    input = <input {...props} type={field.type} min={field.min} maxLength={field.maxLength}
      step={field.type === 'time' ? '1' : undefined} />;
  }
  return <label className={field.type === 'textarea' ? 'form-field wide' : 'form-field'}>{field.label}{input}</label>;
}

function OrganizationPanel({ token, onNotice }) {
  const [section, setSection] = useState('groups');
  const tabs = [
    ['groups', 'واحدها و گروه‌ها'], ['provinces', 'استان‌ها'], ['cities', 'شهرها'],
  ];
  return <>
    <section className="module-heading"><div><p className="eyebrow">مدیریت منابع انسانی</p><h2>ساختار سازمانی</h2><p>واحدها، استان‌ها و شهرهای مورد استفاده در اطلاعات پرسنل را سامان دهید.</p></div></section>
    <div className="section-tabs" role="tablist">{tabs.map(([id, title]) => <button role="tab" aria-selected={section === id} className={section === id ? 'selected' : ''} key={id} onClick={() => setSection(id)}>{title}</button>)}</div>
    <CrudPanel key={section} section={section} token={token} onNotice={onNotice} />
  </>;
}

function Workspace({ token, profile, signOut }) {
  const [activeView, setActiveView] = useState(profile.isAdmin ? 'dashboard' : 'myAttendance');
  const [notice, setNotice] = useState(null);
  const navigate = view => {
    setActiveView(view);
    setNotice(null);
  };
  const myViews = [
    { id: 'myAttendance', title: 'داشبورد کارکرد من', icon: '◷' },
    { id: 'myRequests', title: 'درخواست‌های من', icon: '▤' },
  ];
  const managerViews = profile.isManager ? [{ id: 'teamReview', title: 'درخواست‌های تیم', icon: '✓' }] : [];
  const views = [...(profile.isAdmin ? adminViews : []), ...myViews, ...managerViews];
  const activeTitle = views.find(view => view.id === activeView).title;

  return <div className="app-shell">
    <aside className="sidebar">
      <div className="sidebar-brand">
        <span className="brand-mark small" aria-hidden="true">ح</span>
        <span>همراه منابع انسانی<small>سامانه حضور و غیاب</small></span>
      </div>
      <nav className="main-nav" aria-label="منوی اصلی">
        {views.map(view => <button key={view.id} type="button"
          className={`nav-item ${activeView === view.id ? 'active' : ''}`}
          aria-current={activeView === view.id ? 'page' : undefined}
          onClick={() => navigate(view.id)}>
          <span className="nav-icon" aria-hidden="true">{view.icon}</span>{view.title}
        </button>)}
      </nav>
      <div className="sidebar-user">
        <div className="avatar" aria-hidden="true">{profile.name?.slice(0, 1) || 'ک'}</div>
        <div><strong>{profile.name}</strong><small>{profile.isAdmin ? 'مدیر سامانه' : profile.isManager ? 'سرپرست' : 'کارمند'}</small></div>
      </div>
    </aside>
    <main className="main-content">
      <header className="topbar">
        <h1>{activeTitle}</h1>
        <button className="text-button" onClick={signOut}>خروج از حساب</button>
      </header>
      {notice && <div className={`notice ${notice.type}`} role="status">
        <span>{notice.text}</span>
        <button aria-label="بستن پیام" onClick={() => setNotice(null)}>×</button>
      </div>}
      {activeView === 'myAttendance' && <Workdays token={token} profile={profile} onExpired={signOut} />}
      {activeView === 'myRequests' && <Requests key="mine" token={token} profile={profile} onExpired={signOut} />}
      {profile.isManager && activeView === 'teamReview' && <Requests key="manager" mode="manager" token={token} profile={profile} onExpired={signOut} />}
      {profile.isAdmin && activeView === 'finalReview' && <Requests key="admin" mode="admin" token={token} profile={profile} onExpired={signOut} />}
      {profile.isAdmin && activeView === 'personnel' && <Personnel token={token} onExpired={signOut} />}
      {profile.isAdmin && activeView === 'monthlyPolicy' && <WorktimePolicy token={token} profile={profile} onExpired={signOut} />}
      {profile.isAdmin && activeView === 'attendance' && <Attendance key="team" token={token} profile={profile} team onExpired={signOut} />}
      {profile.isAdmin && activeView === 'dashboard' && <Dashboard token={token} profile={profile} onNavigate={navigate} />}
      {profile.isAdmin && activeView === 'organization' && <OrganizationPanel token={token} onNotice={setNotice} />}
      {profile.isAdmin && resources[activeView] && <CrudPanel key={activeView} section={activeView} token={token} onNotice={setNotice} />}
    </main>
  </div>;
}

function Session({ token, signOut }) {
  const [profile, setProfile] = useState(null);
  const [error, setError] = useState('');
  const [attempt, setAttempt] = useState(0);

  useEffect(() => {
    const controller = new AbortController();
    setError('');
    api('InOutTime/me', token, { signal: controller.signal }).then(setProfile).catch(reason => {
      if (reason.name === 'AbortError') return;
      if (reason.unauthorized) signOut();
      else setError(reason.message);
    });
    return () => controller.abort();
  }, [token, signOut, attempt]);

  if (error) return <main className="login-layout">
    <section className="login-card">
      <h1>ورود به پنل کامل نشد</h1>
      <p className="error-message" role="alert">{error}</p>
      <div className="modal-actions">
        <button className="primary-button" onClick={() => setAttempt(value => value + 1)}>تلاش دوباره</button>
        <button className="secondary-button" onClick={signOut}>بازگشت به ورود</button>
      </div>
    </section>
  </main>;
  if (!profile) return <main className="loading" role="status">در حال دریافت اطلاعات حساب…</main>;
  return <Workspace token={token} profile={profile} signOut={signOut} />;
}

function App() {
  const [token, setToken] = useState(() => localStorage.getItem('hrcompany_token'));
  const signOut = useCallback(() => {
    localStorage.removeItem('hrcompany_token');
    setToken(null);
  }, []);
  const login = accessToken => {
    localStorage.setItem('hrcompany_token', accessToken);
    setToken(accessToken);
  };
  return token ? <Session key={token} token={token} signOut={signOut} /> : <Login onLogin={login} />;
}

createRoot(document.getElementById('root')).render(<App />);
