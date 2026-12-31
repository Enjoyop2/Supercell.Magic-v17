import { $, api, esc, facts, presence, icon, toast, number, pretty, confirmAction, action, search, empty, debounce } from './ui.js';

const drawer = $('#drawer');
const categories = {
  gems: 'Gems', resources: 'Resources & ores', boosters: 'Magic items', character_items: 'Hero equipment',
  skins: 'Hero skins', village_backgrounds: 'Village sceneries', decos: 'Decorations', passes: 'Passes', apprentices: 'Apprentices'
};
const passes = [{id:'goldPass',name:'Gold Pass'}, {id:'eventPass',name:'Event Pass'}, {id:'starterPass',name:'Starter Pass'}];
let catalog;

function identity(p, clan) {
  const art = clan ? '<img class="avatar clan" src="crest.svg" alt="">' : `<span class="avatar">${esc([...p.name][0] || '·')}</span>`;
  return `<button class="identity" data-${clan ? 'clan' : 'player'}="${esc(p.id)}">${art}
    <div>${esc(p.name)}<small>${esc(p.tag)} · ID ${esc(p.id)}</small></div></button>`;
}

export function playerRow(p, quick = false) {
  return `<div class="row player-row">${identity(p, false)}<div><b>TH ${p.th}</b><small>${esc(p.clan || 'No clan')}</small></div>
    ${quick ? `<button class="quiet" data-kick="${p.id}" data-name="${esc(p.name)}">Kick</button>` : presence(p.online)}
    <button class="circle" aria-label="Open ${esc(p.name)}" data-player="${p.id}">${icon('right')}</button></div>`;
}

function clanRow(c) {
  return `<div class="row clan-row">${identity(c,true)}
    <div>Level ${c.level}<small>${number(c.xp)} XP</small></div>
    <div>${c.members}/50<small>Members</small></div><div>${c.capital || '—'}<small>Capital</small></div>
    <div>${c.wins} / ${c.losses} / ${c.ties}<small>Wins / Losses / Ties</small></div>
    <button class="circle" aria-label="Open ${esc(c.name)}" data-clan="${c.id}">${icon('right')}</button></div>`;
}

export async function directory(page, section) {
  const clan = section === 'clans';
  page.innerHTML = `<section class="card">
    <div class="heading"><h2>${clan ? 'Clan directory' : 'Player directory'}</h2>${search('Search name, tag or ID')}</div>
    <div class="list"></div><div class="actions pager"></div></section>`;
  const field = $('#search',page);
  let offset = 0, seq = 0;
  async function load() {
    const n = ++seq;
    const data = await api(`${section}?offset=${offset}&q=${encodeURIComponent(field.value)}`);
    if (n !== seq) return;
    $('.list',page).innerHTML = data.items.map(p => clan ? clanRow(p) : playerRow(p)).join('') ||
      empty(`No ${section} found`, field.value ? 'Try a different name, tag or ID.' :
        clan ? 'Clans will appear here once players create them.' : 'Players will appear here after their first login.');
    $('.pager',page).innerHTML = (offset ? '<button class="secondary" data-step="-50">Previous</button>' : '') +
      (data.more ? '<button data-step="50">Next</button>' : '');
  }
  field.oninput = debounce(() => { offset = 0; load().catch(e => toast(e.message, true)); });
  $('.pager',page).onclick = e => {
    if (e.target.dataset.step) { offset += Number(e.target.dataset.step); load().catch(err => toast(err.message,true)); }
  };
  await load();
  return load;
}

function openDrawer(record, html) {
  drawer.innerHTML = `<div class="heading"><h2 id="detail">${esc(record.name)}<small>${esc(record.tag)} · ID ${record.id}</small></h2>
    <button class="circle" aria-label="Close" id="close">${icon('close')}</button></div><div class="stack">${html}</div>`;
  $('#close').onclick = () => drawer.close();
  drawer.scrollTop = 0;
  if (!drawer.open) drawer.showModal();
}

async function clanDetail(id, refresh) {
  const c = await api('clans/' + id);
  openDrawer(c, `${facts([['Clan level',c.level],['Clan XP',number(c.xp)],['Capital',c.capital || '—'],
    ['Wins',c.wins],['Losses',c.losses],['Ties',c.ties]])}
    <form class="delivery stack"><h3>Clan progress</h3>
    <div class="row end"><label class="grow">Clan level<input name="level" value="${c.level}" type="number" min="1" max="${c.maxLevel}" required></label>
    <label class="grow">Award XP<input name="xp" type="number" value="0" min="0" max="2147483647" required></label></div>
    <small>Changing level resets current progress before the XP award.</small><button>Update clan</button></form>
    <section class="list"><h3>Members · ${c.members}/50</h3>
    ${c.roster.map(m => `<div class="row">${identity(m,false)}<b>${esc(pretty(m.role))}</b></div>`).join('')}</section>`);
  $('form',drawer).onsubmit = e => {
    e.preventDefault();
    const { level, xp } = e.target.elements;
    const body = { level: Number(level.value), xp: Number(xp.value) };
    action(e.submitter, async () => {
      if (!await confirmAction('Update clan progress?', `Set ${c.name} to level ${body.level} and add ${number(body.xp)} XP. This syncs all members.`)) return;
      toast((await api('clans/' + id, body)).message);
      if (drawer.open) await clanDetail(id, refresh);
      await refresh();
    });
  };
}

const dispatchHint = p => p.online === false ? 'Offline · queued for next login' : 'Sent at home or queued until the next village session';

function deliveryForm(p) {
  return `<form class="delivery stack" id="delivery">
    <h3>${icon('gift')} Live delivery</h3>
    <label>Category<select id="category">${Object.entries(categories).map(([key,label]) =>
      `<option value="${key}">${label}${catalog[key] ? ' · ' + catalog[key].length : ''}</option>`).join('')}</select></label>
    <div id="options" class="stack"></div>
    <small id="dispatch">${dispatchHint(p)}</small>
    <button id="send">Send delivery</button></form>`;
}

function wireDelivery(p, send) {
  const category = $('#category'), options = $('#options');
  function showOptions() {
    const kind = category.value;
    const items = kind === 'passes' ? passes : catalog[kind];
    const quantity = ['resources','boosters','gems','apprentices'].includes(kind);
    const filter = items?.length > 5;
    options.innerHTML = (filter ? search('Filter items by name or ID','filter') : '') +
      (items ? `<label>Item<select id="item" required ${filter ? 'size="5"' : ''}></select></label>` : '') +
      (quantity ? `<label>${kind === 'apprentices' ? 'Helper level' : kind === 'gems' ? 'Gem adjustment' : 'Quantity'}
        <input type="number" id="amount" required step="1" min="${kind === 'gems' ? -2147483648 : 1}" max="2147483647" value="${kind === 'gems' ? 100 : 1}"></label>` : '') +
      (kind === 'gems' ? '<small>Use a negative amount to deduct gems. The balance stays between 0 and 2,147,483,647.</small>' : '') +
      (kind === 'passes' ? '<small>The corresponding in-game season or event must be active.</small>' : '');
    const item = $('#item');
    $('#send').disabled = false;
    if (!items) return;
    item.onchange = () => {
      if (kind === 'apprentices') $('#amount').max = items.find(i => i.id === Number(item.value))?.levels ?? 1;
    };
    const normalize = value => String(value ?? '').toLowerCase().replace(/[\s_’']+/g, '');
    const display = entry => entry.label || pretty(entry.name);
    const counts = new Map();
    for (const entry of items) counts.set(display(entry), (counts.get(display(entry)) || 0) + 1);
    function filterOptions() {
      const term = normalize($('#filter')?.value);
      const list = items.filter(i => [i.name, i.label, i.id].some(value => normalize(value).includes(term)));
      item.replaceChildren(...list.map(i => {
        const name = display(i);
        const option = new Option(counts.get(name) > 1 ? name + ' · ' + pretty(i.name) : name, i.id);
        option.title = i.name + ' · ' + i.id;
        return option;
      }));
      item.selectedIndex = 0;
      if (!list.length) item.add(new Option('No matching items',''));
      $('#send').disabled = !list.length;
      item.onchange();
    }
    if (filter) $('#filter').oninput = filterOptions;
    filterOptions();
  }
  category.onchange = showOptions;
  showOptions();
  $('#delivery').onsubmit = e => {
    e.preventDefault();
    const item = $('#item'), amount = Number($('#amount')?.value ?? 1);
    if (!amount) return toast('Enter a nonzero amount.', true);
    const body = category.value === 'passes' ? { kind:item.value } :
      { kind:category.value, item:Number(item?.value ?? 0), amount };
    const text = item?.selectedOptions[0]?.text ?? 'gems';
    const quantity = category.value === 'apprentices' ? 'Level ' + amount : number(Math.abs(amount));
    action($('#send'), () => send(body, `${amount < 0 ? 'Deduct' : 'Send'} ${quantity} ${text} ${amount < 0 ? 'from' : 'to'} ${p.name} (${p.tag})?`));
  };
}

function playerInfo(p, banned) {
  return `<div class="row">${presence(p.online)}${banned ? '<b>Banned</b>' : ''}<small>${p.queued} pending command${p.queued === 1 ? '' : 's'}</small></div>
    ${facts([['Town Hall',p.th],['Builder Hall',p.bh],['XP',`Lv ${p.level} · ${number(p.xp)}`],['Trophies',number(p.trophies)],
      ['Gems',number(p.gems)],['Clan',p.clan ? `${p.clan} · ${p.role}` : 'None']])}
    <details><summary>Resources & ores</summary>${facts(Object.entries(p.resources).map(([name,n]) => [pretty(name),number(n)]))}</details>
  `;
}

// The Game checkpoint arrives after the client's turn. Keep the selected
// catalog item and any edits intact while polling the committed balance.
export async function refreshPlayer() {
  const info = $('#player-info',drawer);
  if (!drawer.open || !info) return;
  const {player, banned} = await api('players/' + info.dataset.id);
  if (!drawer.open || !info.isConnected) return;
  const expanded = $('details',info).open;
  info.innerHTML = playerInfo(player,banned);
  $('details',info).open = expanded;
  $('#detail',drawer).firstChild.textContent = player.name;
  $('#dispatch',drawer).textContent = dispatchHint(player);
  $('[data-command="kick"]',drawer).hidden = !player.online;
}

async function playerDetail(id, refresh) {
  const { player:p, banned } = await api('players/' + id);
  catalog ??= await api('catalog');
  openDrawer(p, `<div class="stack" id="player-info" data-id="${p.id}">${playerInfo(p,banned)}</div>
    ${deliveryForm(p)}
    <section class="stack"><h3>Account moderation</h3>
    <form id="rename" class="row end"><label class="grow">New name<input required maxlength="15" autocomplete="off" name="alias"></label>
    <button class="secondary">Rename</button></form>
    <div class="actions"><button class="secondary" data-command="reset">Reset name cooldown</button>
    <button class="quiet" data-command="${banned ? 'unban' : 'ban'}">${banned ? 'Unban' : 'Ban'}</button>
    <button class="danger" data-command="kick" ${p.online ? '' : 'hidden'}>Kick</button></div></section>`);

  async function send(body, question) {
    if (!await confirmAction(question, body.kind === 'ban' ? 'This blocks future logins. Kick separately to end the current session.' :
        'The server will apply this action to the selected player.')) return;
    const result = await api(`players/${id}/deliver`, body);
    toast(result.message + (result.gemDelta ? ` · ${number(result.gemDelta)} gems` : ''));
    if (drawer.open) await playerDetail(id, refresh);
    await refresh();
  }
  wireDelivery(p, send);
  $('#rename').onsubmit = e => {
    e.preventDefault();
    const name = e.target.elements.alias.value.trim();
    action(e.submitter, () => send({kind:'rename',name}, `Rename ${p.name} to ${name}?`));
  };
  drawer.querySelectorAll('[data-command]').forEach(button => {
    button.onclick = () => action(button, () => send({kind:button.dataset.command}, `${button.textContent} · ${p.name}?`));
  });
}

export function handleDirectoryClicks(refresh) {
  document.addEventListener('click', e => {
    const button = e.target.closest('[data-clan],[data-player],[data-kick]');
    if (!button) return;
    action(button, async () => {
      const {clan, player, kick, name} = button.dataset;
      if (player) await playerDetail(player, refresh);
      if (clan) await clanDetail(clan, refresh);
      if (kick && await confirmAction(`Kick ${name}?`, 'This disconnects the current session.')) {
        toast((await api(`players/${kick}/deliver`, {kind:'kick'})).message);
        await refresh();
      }
    });
  });
}
