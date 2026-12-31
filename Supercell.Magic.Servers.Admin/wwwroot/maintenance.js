import { $, api, esc, badge, toast, confirmAction, action, search, debounce } from './ui.js';

export function maintenance(page, data, refresh) {
  page.innerHTML = `<div class="stack">
    <form class="card stack" id="maintenance">
      <div class="row"><h2>Service controls</h2><div id="mode"></div></div>
      <p id="reason"></p>
      <div class="row end" id="settings">
        <label class="grow">Maintenance reason<input name="reason" required maxlength="200" placeholder="Scheduled update"></label>
        <label>Countdown (seconds)<input name="seconds" type="number" required min="0" max="86400" value="60"></label>
      </div>
      <div class="actions"><button id="toggle"></button>
        <button class="quiet" type="button" id="kick-all">Kick all players</button></div>
    </form>
    <section class="card stack"><div class="row"><h2 class="grow">Live logs</h2>
      <label class="check"><input type="checkbox" id="auto" checked>Auto-refresh</label></div>
      <div class="row"><select aria-label="Service" id="service"><option value="">All services</option>
        ${[...new Set(data.nodes.map(n => n.name))].map(n => `<option>${esc(n)}</option>`).join('')}</select>
      <select aria-label="Severity" id="severity"><option value="">All severities</option><option>Error</option><option>Warning</option><option>Info</option></select>
      ${search('Search logs')}</div>
      <div class="logs" tabindex="0" aria-label="Log entries"></div>
    </section></div>`;
  const form = $('#maintenance',page);
  let logRequest = 0;
  async function logs() {
    const seq = ++logRequest;
    const params = new URLSearchParams({ q:$('#search',page).value, service:$('#service',page).value, severity:$('#severity',page).value });
    const lines = await api('logs?' + params);
    if (seq !== logRequest) return;
    $('.logs',page).innerHTML = lines.map(l => `<div class="${l.severity.toLowerCase()}">[${esc(l.service)}] ${esc(l.text)}</div>`).join('') || 'No matching log entries.';
  }
  const filter = () => logs().catch(e => toast(e.message,true));
  $('#search',page).oninput = debounce(filter);
  $('#service',page).onchange = $('#severity',page).onchange = filter;
  function update(state) {
    const normal = state.status === 'NORMAL';
    $('#mode',page).innerHTML = badge(state.status,normal ? 'good' : 'gold');
    $('#reason',page).textContent = normal ? 'A countdown warns connected players before the server disconnects them.' :
      (state.reason ?? '') + (state.seconds ? ' · ' + state.seconds + ' seconds remaining' : '');
    $('#settings',page).hidden = !normal;
    form.elements.reason.disabled = form.elements.seconds.disabled = !normal;
    $('#toggle',page).textContent = normal ? 'Start maintenance' : 'End maintenance';
    form.onsubmit = e => {
      e.preventDefault();
      const body = {action: normal ? 'start' : 'end', seconds:Number(form.elements.seconds.value), reason:form.elements.reason.value};
      action(e.submitter, async () => {
        if (!await confirmAction(e.submitter.textContent + '?',normal ? `Disconnect all players in ${body.seconds} seconds. ${body.reason}` : 'Allow normal logins again.')) return;
        toast((await api('maintenance',body)).message);
        await refresh(true);
      });
    };
  }
  $('#kick-all',page).onclick = e => action(e.currentTarget, async () => {
    if (await confirmAction('Kick all players?', 'Every active session will be disconnected immediately.'))
      toast((await api('maintenance',{action:'kickAll'})).message);
  });
  return async (state, manual) => {
    update(state);
    if ($('#auto',page).checked || manual) await logs();
  };
}
