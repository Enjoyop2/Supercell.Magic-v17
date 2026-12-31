import { $, api, esc, number, badge, icon, empty, confirmAction } from './ui.js';
import { directory, handleDirectoryClicks, playerRow, refreshPlayer } from './directory.js';
import { calendar, dirty } from './events.js';
import { maintenance } from './maintenance.js';

const tabs = {
  dashboard: ['Dashboard','Dashboard'], players: ['Players','Players'], clans: ['Clans','Clans'],
  calendar: ['Calendar','Calendar & events'], maintenance: ['Maintenance','Maintenance & logs']
};
$('nav').innerHTML = Object.entries(tabs).map(([id,[label]]) =>
  `<a href="#${id}">${icon(id)}${label}</a>`).join('');
document.querySelectorAll('[data-icon]').forEach(el => el.innerHTML = icon(el.dataset.icon));
let view, reload, refreshing = false;

function uptime(seconds) {
  const days = Math.floor(seconds / 86400), hours = Math.floor(seconds / 3600) % 24;
  const minutes = Math.floor(seconds / 60) % 60;
  return days ? `${days}d ${hours}h` : hours ? `${hours}h ${minutes}m` : `${minutes}m ${seconds % 60}s`;
}

function dashboard(page, data) {
  const nodes = data.nodes.filter(n => n.status === 'ONLINE').length;
  const normal = data.status === 'NORMAL';
  const stats = [['online','Online now',data.online],['players','Total players',data.players],['clans','Total clans',data.clans]];
  page.innerHTML = `<div class="stack">
    <div class="hero"><b>Server status</b>
    <span class="${normal ? '' : 'paused'}">${normal ? 'Normal' : data.status === 'SHUTDOWN' ? 'Shutdown' : 'Maintenance'}</span>
    <p>${normal ? `${nodes} of ${data.nodes.length} nodes online` : esc(data.reason || 'Maintenance in progress') + (data.seconds ? ' · ' + data.seconds + 's' : '')}</p></div>
    <div class="stats">${stats.map(([key,label,value]) => `<div class="stat"><div class="art">${icon(key)}</div>
      <div><small>${label}</small><strong>${number(value)}</strong></div></div>`).join('')}</div>
    <div class="columns">
      <section class="card">
        <div class="heading"><h2>Online players <span class="count">${number(data.online)}</span></h2>
        <a class="link" href="#players">All players ${icon('right')}</a></div>
        <div class="list">${data.connected?.map(p=>playerRow(p,true)).join('') ||
          (data.online == null ? empty('Presence unavailable','Check the Game node connection.') :
           empty('No players online','Connected players will appear here.'))}</div>
      </section>
      <section class="card"><div class="heading"><h2>Cluster health</h2><span class="count">${nodes} / ${data.nodes.length} online</span></div>
        <div class="node labels"><span>Node / Socket</span><span>Status</span><span>Uptime</span></div>
        ${data.nodes.map(n => `<div class="node"><div><b>${esc(n.name)}${n.instance > 1 ? ' ' + n.instance : ''}</b>
        <small>${esc(n.socket)}</small></div>${n.status === 'ONLINE' ? badge('Online','good') : badge(n.status === 'OFFLINE' ? 'Offline' : 'Checking')}
        <span>${n.status === 'ONLINE' ? uptime(n.uptime) + '<small>' + n.ping + ' ms</small>' : '—'}</span></div>`).join('')}
      </section>
    </div></div>`;
}

async function refresh(manual = false) {
  if (refreshing && !manual) return;
  const page = $('#page');
  refreshing = true;
  try {
    const state = await api('dashboard');
    if (!page.isConnected) return;
    if (view === 'dashboard') dashboard(page,state);
    if (view === 'maintenance') reload ??= maintenance(page,state,refresh);
    if ($('#drawer').open && !manual) await refreshPlayer();
    else if (reload) await reload(state, manual);
    $('#warning').hidden = true;
    $('#activity').className = state.online == null ? 'badge gold' : 'badge good';
    $('#activity').textContent = state.online == null ? 'Game unavailable' : 'Live';
  } catch (error) {
    if (!page.isConnected) return;
    $('#warning').textContent = error.message;
    $('#warning').hidden = false;
    $('#activity').className = 'badge';
    $('#activity').textContent = 'Disconnected';
  } finally { refreshing = false; }
}

async function navigate() {
  if (dirty() && !await confirmAction('Discard calendar edits?', 'Your unsaved changes will be lost.')) {
    history.replaceState(null,'','#calendar');
    return;
  }
  $('#drawer').close();
  const hash = location.hash.slice(1);
  view = Object.hasOwn(tabs,hash) ? hash : 'dashboard';
  document.querySelectorAll('nav a').forEach(a => {
    if (a.hash === '#' + view) a.setAttribute('aria-current','page');
    else a.removeAttribute('aria-current');
  });
  $('h1').textContent = tabs[view][1];
  document.title = tabs[view][1] + ' · Magic Admin';
  const page = document.createElement('div');
  page.id = 'page';
  page.textContent = 'Loading…';
  $('#page').replaceWith(page);
  window.scrollTo(0,0);
  reload = null;
  try {
    if (view === 'calendar') await calendar(page);
    if (view === 'players' || view === 'clans') {
      const load = await directory(page,view);
      if (page.isConnected) reload = load;
    }
    if (page.isConnected) await refresh(true);
  } catch (error) { page.textContent = error.message; }
}

window.addEventListener('beforeunload', e => { if (dirty()) { e.preventDefault(); e.returnValue = true; } });
window.addEventListener('hashchange', navigate);
$('#refresh').onclick = () => view === 'calendar' || !reload && view !== 'dashboard' ? navigate() : refresh(true);
handleDirectoryClicks(() => refresh(true));
setInterval(() => { if (!document.hidden) refresh(); }, 5000);
navigate();
