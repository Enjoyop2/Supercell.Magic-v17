export const $ = (selector, parent = document) => parent.querySelector(selector);
export const esc = value => String(value ?? '').replace(/[&<>"']/g, c =>
  ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' })[c]);
export const number = n => n == null ? '—' : n.toLocaleString();
export const pretty = s => s.replace(/_/g,' ').replace(/([a-z])([A-Z])/g,'$1 $2');
export const facts = pairs => '<dl class="facts">' + pairs.map(([key, value]) =>
  `<div><dt>${esc(key)}</dt><dd>${esc(value ?? '—')}</dd></div>`).join('') + '</dl>';
export const badge = (text, tone = '') => `<span class="badge ${tone}">${esc(text)}</span>`;
export const presence = online => online == null ? badge('Unknown') : online ? badge('Online','good') : badge('Offline');

const paths = {
  dashboard:'M3 3h7v9H3zM14 3h7v5h-7zM3 16h7v5H3zM14 12h7v9h-7z',
  players:'M15 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2M12.5 7a4 4 0 1 0-8 0 4 4 0 1 0 8 0M16 3.5a4 4 0 0 1 0 7.5M18 15a4 4 0 0 1 4 4v2',
  clans:'M12 2 3 5v6q0 7 9 11 9-4 9-11V5zM8 11l3 3 5-6',
  calendar:'M5 5h14q2 0 2 2v12q0 2-2 2H5q-2 0-2-2V7q0-2 2-2M7 3v4M17 3v4M3 10h18M8 15h3M15 15h1',
  maintenance:'M21 6a6 6 0 0 1-7 8L6 22l-4-4 8-8a6 6 0 0 1 8-7l-4 4 3 3z',
  online:'M3 12h4l3-9 4 18 3-9h4',
  lock:'M7 10V7a5 5 0 0 1 10 0v3M5 10h14q1 0 1 1v9q0 1-1 1H5q-1 0-1-1v-9q0-1 1-1M12 14v3',
  refresh:'M21 4v6h-6M3 20v-6h6M4 9a8.5 8.5 0 0 1 15-3l2 4M20 15a8.5 8.5 0 0 1-15 3l-2-4',
  search:'M17 10a7 7 0 1 0-14 0 7 7 0 1 0 14 0m-2 5 6 6',
  right:'m9 6 6 6-6 6', close:'m6 6 12 12M6 18 18 6',
  gift:'M3 8h18v4H3zM5 12v9h14v-9M12 8v13M12 8C2 9 4 1 8 3q2 0 4 5C22 9 20 1 16 3q-2 0-4 5'
};
export const icon = key => `<svg aria-hidden="true" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.1" stroke-linejoin="round" stroke-linecap="round"><path d="${paths[key]}"/></svg>`;
export const search = (label, id = 'search') => `<label class="search">${icon('search')}<input id="${id}" type="search" aria-label="${label}" placeholder="${label}" autocomplete="off"></label>`;
export const empty = (title, detail) => `<div class="empty"><img src="/crest.svg" alt="" width="52"><b>${esc(title)}</b><p>${esc(detail)}</p></div>`;

export async function api(path, body) {
  const response = await fetch('/api/admin/' + path, body === undefined ? {cache:'no-store'} : {
    method:'POST', headers:{'Content-Type':'application/json'}, body:JSON.stringify(body)
  });
  const result = await response.json().catch(() => null);
  if (!response.ok || !result) {
    const errors = result?.errors;
    throw new Error(result?.error || (errors && Object.values(errors).flat().join('\n')) || 'Admin request failed. Check the service logs.');
  }
  return result;
}

let timer;
export function toast(text, error = false) {
  const el = $('#toast');
  el.textContent = text;
  el.classList.toggle('error', error);
  el.showPopover();
  clearTimeout(timer);
  timer = setTimeout(() => el.hidePopover(), error ? 6500 : 3800);
}

export function confirmAction(title, detail) {
  const modal = $('#confirm');
  $('#question').textContent = title;
  $('p', modal).textContent = detail;
  modal.returnValue = '';
  modal.showModal();
  return new Promise(resolve => modal.addEventListener('close', () => resolve(modal.returnValue === 'ok'), {once:true}));
}

export async function action(button, run) {
  if (button.disabled) return;
  button.disabled = true;
  try { await run(); }
  catch (error) { toast(error.message, true); }
  finally { button.disabled = false; }
}

export function debounce(fn) {
  let timeout;
  return () => { clearTimeout(timeout); timeout = setTimeout(fn, 180); };
}
