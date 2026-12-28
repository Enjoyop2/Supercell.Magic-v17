import { $, api, badge, confirmAction, empty, esc, icon, pretty, search, toast } from './ui.js';

const types = {
  0:'Gameplay', 1:'Offer', 4:'Duel loot limit', 5:'Clan Games', 7:'Trader', 8:'War League',
  9:'Gem donation', 11:'Prize Shop', 12:'Task', 13:'Gold Pass', 16:'Hero skin', 17:'NPC challenge',
  18:'Scenery', 19:'Super Troop discount', 20:'Super Troop unlock', 21:'Skin offer', 22:'Scenery offer',
  24:'Esports tournament', 26:'Anniversary', 28:'Capital raid', 29:'Returning players', 30:'Reward track',
  32:'Daily login', 33:'Temporary builder', 34:'Temporary researcher', 36:'Streak', 37:'Test',
  38:'Challenge campaign', 40:'Return hub', 42:'Unlimited Heroes', 43:'Hidden treasure', 45:'Starter Pass',
  47:'Special building', 48:'Clan progress', 49:'Seasonal defense', 50:'Hero loot', 51:'Army recipe',
  52:'Army recipe unlock', 54:'Resource Fest', 55:'Upgrade discount'
};
const dateFormat = new Intl.DateTimeFormat('en-GB', { dateStyle:'medium', timeStyle:'short', timeZone:'UTC' });

function eventTime(value) {
  const iso = String(value).replace(/^(\d{4})(\d\d)(\d\d)T(\d\d)(\d\d)(\d\d)/, '$1-$2-$3T$4:$5:$6');
  return Date.parse(iso);
}

function describe(event, index, names, presets) {
  const start = eventTime(event.startTime), end = eventTime(event.endTime), now = Date.now();
  const status = !(start < end) ? 'Invalid' : now < start ? 'Scheduled' : now >= end ? 'Expired' : 'Active';
  const dates = [start, end].map(t => Number.isFinite(t) ? dateFormat.format(t) : 'Unknown').join(' – ');
  const functions = Array.isArray(event.functions) ? event.functions.map(f =>
    `${f?.name}(${Array.isArray(f?.parameters) ? f.parameters.join(', ') : ''})`) : [];
  const type = Number.isInteger(event.type) ? types[event.type] ?? 'Event' : 'Event';
  const preset = Object.keys(presets).find(name => Object.entries(presets[name]).every(
    ([key, value]) => JSON.stringify(event[key]) === JSON.stringify(value)));
  const item = names.get(String(event.skin ?? event.villageBackground ?? event.background));
  const title = event.name || event.title || preset || item || (event.tid && String(event.tid).replace(/^TID_(EVENT_TITLE_)?/, '').replaceAll('_', ' ')) ||
    (event.eventEntryName !== 'CustomSCLoading' && event.eventEntryName) ||
    (event.functions?.[0]?.name && pretty(String(event.functions[0].name))) || type;
  return { index, id:String(event.id ?? '?'), title:String(title), status, dates, type, functions, code:String(event.type ?? '?') };
}

function entry(row, errors) {
  const { title, index, id, dates, type, status, functions, code } = row;
  return `<article class="entry">
    <div class="row">
      <h3 class="grow clip">${esc(title)}</h3>
      ${badge(status, status === 'Active' ? 'good' : status === 'Scheduled' ? 'gold' : '')}
      <button class="secondary" data-edit="${index}" aria-label="Edit event ${esc(id)}">Edit</button>
    </div>
    <div class="row"><span class="count">${esc(type)} · ${esc(code)}</span><small class="clip">#${esc(id)} · ${esc(dates)} UTC</small></div>
    ${functions.length ? `<details><summary>Functions (${functions.length})</summary>
      <div class="clip">${functions.map(f => `<p>${esc(f)}</p>`).join('')}</div></details>` : ''}
    ${errors.length ? `<details class="error-text"><summary>${errors.length} validation ${errors.length === 1 ? 'issue' : 'issues'}</summary>${esc(errors.join('\n'))}</details>` : ''}
  </article>`;
}

let hasChanges = () => false;
export function dirty() { return hasChanges(); }

export async function calendar(page) {
  const [{json, version, presets}, catalog] = await Promise.all([api('calendar'), api('catalog')]);
  const names = new Map([...catalog.skins, ...catalog.village_backgrounds].map(d => [String(d.id), pretty(d.name)]));
  const presetNames = Object.keys(presets);
  const initialDate = days => new Date(Date.now() + days * 86400000).toISOString().slice(0, 16);
  page.innerHTML = `
    <div class="card stack">
      <div class="row"><span class="icon">${icon('calendar')}</span><h2 class="grow">Event presets</h2>
        <span id="draft-state" role="status"></span></div>
      <form class="row end">
        <label class="grow">Preset<select name="preset">${presetNames.map(n => `<option>${esc(n)}</option>`).join('')}</select></label>
        <label>Starts · UTC<input name="start" type="datetime-local" required min="1970-01-01T00:00" max="2038-01-19T03:14" value="${initialDate(0)}"></label>
        <label>Ends · UTC<input name="end" type="datetime-local" required min="1970-01-01T00:00" max="2038-01-19T03:14" value="${initialDate(7)}"></label>
        <button>Add preset</button>
      </form>
      <details id="raw"><summary>Edit calendar JSON</summary>
        <textarea aria-label="Calendar JSON" spellcheck="false" autocapitalize="off"></textarea>
      </details>
      <div class="actions">
        <button id="validate" class="secondary">Validate</button>
        <button id="save">Save calendar</button>
        <button id="reload" class="secondary">${icon('refresh')} Hot reload</button>
      </div>
      <p id="next-step">Hot reload applies the saved calendar to online players.</p>
      <div id="issues" role="alert" hidden></div>
    </div>
    <div class="card">
      <div class="heading">
        <h2>Events <span class="count" id="total"></span></h2>
        ${search('Search events, IDs or functions', 'event-query')}
        <select id="status" aria-label="Event status"><option value="">All events</option>
          <option>Active</option><option>Scheduled</option><option>Expired</option><option>Invalid</option>
        </select>
      </div>
      <div id="events-list"></div>
    </div>
    <dialog aria-labelledby="edit-title">
      <div class="stack">
        <h2 id="edit-title"></h2>
        <div id="event-errors" hidden></div>
        <textarea aria-label="Event JSON" spellcheck="false" autocapitalize="off"></textarea>
        <div class="actions">
          <button id="remove" class="quiet">Remove</button><button id="cancel" class="secondary">Cancel</button>
          <button id="apply">Apply to draft</button>
        </div>
      </div>
    </dialog>`;

  const get = selector => $(selector, page);
  const raw = get('#raw textarea'), form = get('form'), issues = get('#issues');
  const status = get('#status'), query = get('#event-query'), list = get('#events-list');
  const dialog = get('dialog'), single = get('dialog textarea');
  raw.value = json;
  let saved = raw.value, revision = version, documentData, rows, editing, original, busy = false;
  const diagnostics = new Map();
  hasChanges = () => raw.isConnected && (raw.value !== saved || (dialog.open && original !== single.value));

  function render() {
    const term = query.value.toLowerCase().trim().replace(/^#/, '');
    const shown = rows.filter(r => {
      const invalid = r.status === 'Invalid' || diagnostics.has(r.id);
      return (!status.value || (status.value === 'Invalid' ? invalid : r.status === status.value)) &&
        [r.title, r.type, r.id, r.code, ...r.functions].join(' ').toLowerCase().includes(term);
    });
    get('#total').textContent = shown.length;
    list.innerHTML = shown.map(row => entry(row, diagnostics.get(row.id) ?? [])).join('') ||
      (rows.length ? empty('No matching events', 'Try another search or status.') : empty('No events', 'Add a preset or edit the calendar JSON.'));
  }

  function sync() {
    const changed = raw.value !== saved;
    get('#draft-state').innerHTML = changed ? badge('Unsaved changes', 'gold') : badge('Saved', 'good');
    get('#save').disabled = busy || !changed;
    get('#reload').disabled = busy || changed;
    get('#validate').disabled = busy;
    raw.readOnly = busy;
    $('button', form).disabled = busy || !documentData;
    get('#next-step').textContent = changed ? 'Save your changes before hot reload.' : 'Hot reload applies the saved calendar to online players.';
  }

  function update(preserve = false) {
    if (!preserve) diagnostics.clear();
    issues.hidden = true;
    if (!diagnostics.size && status.value === 'Invalid') status.value = '';
    try {
      documentData = JSON.parse(raw.value);
      if (!Array.isArray(documentData?.events)) throw new Error('The calendar needs an events array.');
      rows = documentData.events.map((event, i) => describe(event ?? {}, i, names, presets));
    } catch (e) {
      rows = [];
      documentData = null;
      issues.className = 'error-text';
      issues.textContent = e.message;
      issues.hidden = false;
    }
    sync();
    render();
  }

  function put(change) {
    if (dialog.open) diagnostics.delete(rows[editing].id);
    change(documentData.events);
    raw.value = JSON.stringify(documentData, null, 2);
    update(true);
  }

  form.onsubmit = event => {
    event.preventDefault();
    if (!documentData || busy) return;
    const { preset, start, end } = form.elements;
    if (start.value >= end.value) return toast('Choose an end time after the start.', true);
    const format = input => new Date(input.value + 'Z').toISOString().replace(/[-:]/g, '');
    const used = new Set(rows.map(row => Number(row.id)));
    let id = 1;
    while (used.has(id)) id++;
    query.value = status.value = '';
    put(events => events.unshift({id, version:1, ...presets[preset.value],
      startTime:format(start), endTime:format(end), visibleTime:format(start)}));
    toast(`${preset.value} added to the draft as #${id}`);
  };

  list.onclick = event => {
    const edit = event.target.closest('[data-edit]');
    if (!edit || busy) return;
    editing = Number(edit.dataset.edit);
    const row = rows[editing];
    get('#edit-title').textContent = `Edit event #${row.id}`;
    const errors = diagnostics.get(row.id);
    const note = get('#event-errors');
    note.hidden = !errors;
    note.innerHTML = errors ? `<details class="error-text"><summary>Validation issues</summary>${esc(errors.join('\n'))}</details>` : '';
    original = single.value = JSON.stringify(documentData.events[editing], null, 2);
    single.setSelectionRange(0, 0);
    dialog.showModal();
    single.scrollTop = 0;
  };

  get('#apply').onclick = () => {
    try {
      const value = JSON.parse(single.value);
      if (!value || typeof value !== 'object' || Array.isArray(value)) throw new Error('Enter a single event object.');
      put(events => { events[editing] = value; });
      dialog.close();
      toast('Event updated in the draft');
    } catch (e) { toast(e.message, true); }
  };
  get('#remove').onclick = async () => {
    if (!await confirmAction(`Remove event #${rows[editing].id}?`, 'Saving this draft will remove the event from the calendar.')) return;
    put(events => events.splice(editing, 1));
    dialog.close();
    toast('Event removed from the draft');
  };
  get('#cancel').onclick = async () => {
    if (original === single.value || await confirmAction('Discard this edit?', 'Your other calendar changes will stay in the draft.')) dialog.close();
  };
  dialog.oncancel = e => { e.preventDefault(); get('#cancel').click(); };

  function showErrors(message) {
    diagnostics.clear();
    const general = [];
    for (const line of message.split('\n')) {
      const match = line.match(/^(?:Error in calendar event|Event) (\d+)(?:,| )/);
      if (!match || !rows.some(row => row.id === match[1])) { general.push(line); continue; }
      if (!diagnostics.has(match[1])) diagnostics.set(match[1], []);
      diagnostics.get(match[1]).push(line);
    }
    issues.hidden = false;
    issues.className = 'error-text';
    issues.textContent = general.length ? general.join('\n') + '\n' : '';
    if (diagnostics.size) {
      const [first] = diagnostics.values();
      issues.textContent += `${diagnostics.size} ${diagnostics.size === 1 ? 'event needs' : 'events need'} attention.\n${first[0]}`;
      status.value = 'Invalid';
      query.value = '';
    }
    render();
  }

  async function submit(path) {
    if (busy) return;
    const reload = path === 'calendar/reload', save = path === 'calendar';
    if (save && !await confirmAction('Save calendar?', 'The server will validate the draft before replacing calendar.json. Use Hot reload to apply it to online players.')) return;
    if (reload && !await confirmAction('Reload live events?', 'Online players will receive the saved calendar immediately.')) return;
    const text = raw.value;
    busy = true;
    sync();
    try {
      const result = await api(path, reload ? {} : {json:text, version:revision});
      if (save) {
        saved = text;
        revision = result.version;
      }
      if (raw.value === text) {
        update();
        toast(result.message);
      }
    } catch (error) {
      if (raw.value === text) showErrors(error.message);
    } finally {
      busy = false;
      sync();
    }
  }

  raw.oninput = () => update();
  query.oninput = status.onchange = render;
  get('#validate').onclick = () => submit('calendar/validate');
  get('#save').onclick = () => submit('calendar');
  get('#reload').onclick = () => submit('calendar/reload');
  update();
}
