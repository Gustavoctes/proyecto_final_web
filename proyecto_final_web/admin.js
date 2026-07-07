const CONFIG = {
  USE_MOCK_API: false,
  BASE_URL:     'https://localhost:7123',
  MOCK_DELAY:   500,
};

const _estadios = [
  {id:1,nombre:"MetLife Stadium",       ciudad:"East Rutherford, NJ",pais:"USA",capacidad:82500,totalPartidos:2},
  {id:2,nombre:"Estadio Azteca",        ciudad:"Ciudad de México",   pais:"MEX",capacidad:87523,totalPartidos:1},
  {id:3,nombre:"SoFi Stadium",          ciudad:"Inglewood, CA",      pais:"USA",capacidad:70240,totalPartidos:1},
  {id:4,nombre:"Estadio Akron",         ciudad:"Guadalajara",        pais:"MEX",capacidad:45000,totalPartidos:1},
  {id:5,nombre:"BC Place",              ciudad:"Vancouver",          pais:"CAN",capacidad:54500,totalPartidos:1},
  {id:6,nombre:"BMO Field",             ciudad:"Toronto",            pais:"CAN",capacidad:30000,totalPartidos:1},
  {id:7,nombre:"AT&T Stadium",          ciudad:"Arlington, TX",      pais:"USA",capacidad:80000,totalPartidos:1},
  {id:8,nombre:"Gillette Stadium",      ciudad:"Foxborough, MA",     pais:"USA",capacidad:65878,totalPartidos:1},
  {id:9,nombre:"Levi's Stadium",        ciudad:"Santa Clara, CA",    pais:"USA",capacidad:68500,totalPartidos:1},
  {id:10,nombre:"Hard Rock Stadium",    ciudad:"Miami, FL",          pais:"USA",capacidad:64767,totalPartidos:1},
  {id:11,nombre:"Mercedes-Benz Stadium",ciudad:"Atlanta, GA",        pais:"USA",capacidad:71000,totalPartidos:1},
];
const _partidos = [
  {id:1, phase:"Grupo",    group:"A",teamA:"Argentina",  flagA:"🇦🇷",teamB:"Marruecos",   flagB:"🇲🇦",scoreA:null,scoreB:null,date:"2026-06-12",time:"18:00",estadioId:1,stadium:"MetLife Stadium",       city:"East Rutherford, NJ",country:"USA",capacity:82500,ticketsAvailable:"available",totalTickets:0},
  {id:2, phase:"Grupo",    group:"B",teamA:"Brasil",     flagA:"🇧🇷",teamB:"España",      flagB:"🇪🇸",scoreA:null,scoreB:null,date:"2026-06-13",time:"15:00",estadioId:2,stadium:"Estadio Azteca",        city:"Ciudad de México",   country:"MEX",capacity:87523,ticketsAvailable:"limited",  totalTickets:3},
  {id:3, phase:"Grupo",    group:"C",teamA:"Francia",    flagA:"🇫🇷",teamB:"Alemania",    flagB:"🇩🇪",scoreA:null,scoreB:null,date:"2026-06-14",time:"21:00",estadioId:3,stadium:"SoFi Stadium",          city:"Inglewood, CA",      country:"USA",capacity:70240,ticketsAvailable:"soldout",  totalTickets:8},
  {id:4, phase:"Grupo",    group:"D",teamA:"Portugal",   flagA:"🇵🇹",teamB:"México",      flagB:"🇲🇽",scoreA:null,scoreB:null,date:"2026-06-15",time:"18:00",estadioId:4,stadium:"Estadio Akron",         city:"Guadalajara",        country:"MEX",capacity:45000,ticketsAvailable:"available",totalTickets:1},
  {id:5, phase:"Semifinal",group:null,teamA:"Por definir",flagA:"🔢",teamB:"Por definir",flagB:"🔢",scoreA:null,scoreB:null,date:"2026-07-14",time:"20:00",estadioId:11,stadium:"Mercedes-Benz Stadium",city:"Atlanta, GA",        country:"USA",capacity:71000,ticketsAvailable:"available",totalTickets:0},
  {id:6, phase:"Final",    group:null,teamA:"Por definir",flagA:"🏆",teamB:"Por definir",flagB:"🏆",scoreA:null,scoreB:null,date:"2026-07-19",time:"18:00",estadioId:1, stadium:"MetLife Stadium",       city:"East Rutherford, NJ",country:"USA",capacity:82500,ticketsAvailable:"limited",  totalTickets:2},
];
const _usuarios = [
  {id:1,nombre:"Administrador",email:"admin@tuinc.com",dni:"00000001",rol:"Admin", activo:true, fechaRegistro:"2026-01-01",totalTickets:0},
  {id:2,nombre:"María García",  email:"maria@gmail.com", dni:"28123456",rol:"Usuario",activo:true, fechaRegistro:"2026-05-10",totalTickets:3},
  {id:3,nombre:"Carlos López",  email:"carlos@hotmail.com",dni:"32654789",rol:"Usuario",activo:true, fechaRegistro:"2026-05-22",totalTickets:5},
  {id:4,nombre:"Ana Martínez",  email:"ana@yahoo.com",  dni:"41234567",rol:"Usuario",activo:false,fechaRegistro:"2026-06-01",totalTickets:1},
];
const _tickets = [
  {id:101,partidoId:2,partidoDesc:"Brasil vs España",   fecha:"2026-06-13 15:00",estadio:"Estadio Azteca",  nombreComprador:"María García", email:"maria@gmail.com", usuarioId:2,sector:"VIP",    fila:"A",asiento:"5", precio:800,estado:"Confirmado",codigoQR:"ABCD1234EFGH5678",fechaCompra:"2026-06-01T10:00:00Z"},
  {id:102,partidoId:2,partidoDesc:"Brasil vs España",   fecha:"2026-06-13 15:00",estadio:"Estadio Azteca",  nombreComprador:"Carlos López",  email:"carlos@hotmail.com",usuarioId:3,sector:"PLATEA",fila:"C",asiento:"12",precio:400,estado:"Confirmado",codigoQR:"WXYZ9876MNOP3210",fechaCompra:"2026-06-01T11:00:00Z"},
  {id:103,partidoId:3,partidoDesc:"Francia vs Alemania",fecha:"2026-06-14 21:00",estadio:"SoFi Stadium",    nombreComprador:"Carlos López",  email:"carlos@hotmail.com",usuarioId:3,sector:"POPULAR",fila:"G",asiento:"44",precio:150,estado:"Cancelado", codigoQR:"QRST1111UVWX2222",fechaCompra:"2026-06-02T09:00:00Z"},
  {id:104,partidoId:6,partidoDesc:"Final",              fecha:"2026-07-19 18:00",estadio:"MetLife Stadium", nombreComprador:"María García", email:"maria@gmail.com",  usuarioId:2,sector:"VIP",    fila:"A",asiento:"1", precio:800,estado:"Confirmado",codigoQR:"FIFA2026FINAL0001",fechaCompra:"2026-06-05T14:00:00Z"},
];
let _mockId = 200;

const session = {
  save(r)  { sessionStorage.setItem('adm_tok',r.token); sessionStorage.setItem('adm_usr',JSON.stringify({nombre:r.nombre,email:r.email,rol:r.rol,exp:r.expira})); },
  clear()  { sessionStorage.removeItem('adm_tok'); sessionStorage.removeItem('adm_usr'); },
  token()  { return sessionStorage.getItem('adm_tok'); },
  user()   { const r=sessionStorage.getItem('adm_usr'); return r?JSON.parse(r):null; },
  valid()  { const u=this.user(); return !!this.token() && !!u && new Date(u.exp)>new Date(); },
  isAdmin(){ const u=this.user(); return u?.rol==='Admin'; },
};

const api = {
  h(auth=true){ const h={'Content-Type':'application/json'}; if(auth&&session.token()) h['Authorization']=`Bearer ${session.token()}`; return h; },

  async login(email,pwd){
    if(CONFIG.USE_MOCK_API){
      const u=email==='admin@tuinc.com'&&pwd==='Admin123!'
        ?{token:btoa('admin'),nombre:'Administrador',email,rol:'Admin',expira:new Date(Date.now()+7200000).toISOString()}
        :null;
      if(!u) return this._mock(null, new Error('Email o contraseña incorrectos.'));
      return this._mock(u);
    }
    const r=await fetch(`${CONFIG.BASE_URL}/api/auth/login`,{method:'POST',headers:this.h(false),body:JSON.stringify({email,password:pwd})});
    const d=await r.json(); if(!r.ok) throw new Error(d.message||`HTTP ${r.status}`); return d;
  },

  async get(path){ if(CONFIG.USE_MOCK_API) return this._mockGet(path); const r=await fetch(`${CONFIG.BASE_URL}${path}`,{headers:this.h()}); const d=await r.json(); if(!r.ok) throw new Error(d.message||`HTTP ${r.status}`); return d; },
  async post(path,body){ if(CONFIG.USE_MOCK_API) return this._mockPost(path,body); const r=await fetch(`${CONFIG.BASE_URL}${path}`,{method:'POST',headers:this.h(),body:JSON.stringify(body)}); const d=await r.json(); if(!r.ok) throw new Error(d.message||`HTTP ${r.status}`); return d; },
  async put(path,body){ if(CONFIG.USE_MOCK_API) return this._mockPut(path,body); const r=await fetch(`${CONFIG.BASE_URL}${path}`,{method:'PUT',headers:this.h(),body:JSON.stringify(body)}); const d=await r.json(); if(!r.ok) throw new Error(d.message||`HTTP ${r.status}`); return d; },
  async del(path){ if(CONFIG.USE_MOCK_API) return this._mockDel(path); const r=await fetch(`${CONFIG.BASE_URL}${path}`,{method:'DELETE',headers:this.h()}); const d=await r.json(); if(!r.ok) throw new Error(d.message||`HTTP ${r.status}`); return d; },

  _mock(data,err){ return new Promise((res,rej)=>setTimeout(()=>err?rej(err):res(JSON.parse(JSON.stringify(data))),CONFIG.MOCK_DELAY)); },
  _mockGet(path){
    if(path==='/api/admin/dashboard') return this._mock(buildMockDashboard());
    if(path==='/api/estadios')  return this._mock(_estadios);
    if(path==='/api/partidos')  return this._mock(_partidos);
    if(path==='/api/usuarios')  return this._mock(_usuarios);
    if(path.startsWith('/api/tickets?')||path==='/api/tickets') return this._mock(_tickets);
    const m=path.match(/\/api\/(\w+)\/(\d+)/);
    if(m){
      const [,col,id]=m; const map={estadios:_estadios,partidos:_partidos,usuarios:_usuarios,tickets:_tickets};
      const item=map[col]?.find(x=>x.id===+id);
      return item?this._mock(item):this._mock(null,new Error('No encontrado.'));
    }
    return this._mock([]);
  },
  _mockPost(path,body){
    if(path==='/api/estadios'){ const e={...body,id:++_mockId,totalPartidos:0}; _estadios.push(e); return this._mock(e); }
    if(path==='/api/partidos'){ const est=_estadios.find(e=>e.id===body.estadioId); const p={...body,id:++_mockId,scoreA:null,scoreB:null,totalTickets:0,ticketsAvailable:'available',stadium:est?.nombre||'',city:est?.ciudad||'',country:est?.pais||'',capacity:est?.capacidad||0,date:body.matchDate?.slice(0,10)||'',time:body.matchDate?.slice(11,16)||''}; _partidos.push(p); return this._mock(p); }
    return this._mock({id:++_mockId,...body});
  },
  _mockPut(path,body){
    const m=path.match(/\/api\/(\w+)\/(\d+)/); if(!m) return this._mock(body);
    const [,col,id]=m; const map={estadios:_estadios,partidos:_partidos,usuarios:_usuarios};
    const arr=map[col]; if(!arr) return this._mock(body);
    const idx=arr.findIndex(x=>x.id===+id); if(idx<0) return this._mock(null,new Error('No encontrado.'));
    arr[idx]={...arr[idx],...body}; return this._mock(arr[idx]);
  },
  _mockDel(path){
    const m=path.match(/\/api\/(\w+)\/(\d+)/); if(!m) return this._mock({ok:true});
    const [,col,id]=m; const map={estadios:_estadios,partidos:_partidos,usuarios:_usuarios,tickets:_tickets};
    const arr=map[col]; if(!arr) return this._mock({ok:true});
    const idx=arr.findIndex(x=>x.id===+id);
    if(col==='usuarios'){ arr[idx].activo=false; return this._mock({message:'Usuario desactivado.',id:+id}); }
    if(col==='tickets'){ arr[idx].estado='Cancelado'; return this._mock({message:'Cancelado.',id:+id}); }
    if(idx>=0) arr.splice(idx,1);
    return this._mock({message:'Eliminado.',id:+id});
  },
};

function buildMockDashboard(){
  const active=_tickets.filter(t=>t.estado!=='Cancelado');
  return {
    totalPartidos:_partidos.length, totalUsuarios:_usuarios.filter(u=>u.activo).length,
    totalTickets:_tickets.length,   recaudacionTotal:active.reduce((s,t)=>s+t.precio,0),
    ticketsPendientes:0, ticketsConfirmados:_tickets.filter(t=>t.estado==='Confirmado').length,
    ticketsCancelados: _tickets.filter(t=>t.estado==='Cancelado').length,
    ventasPorFase:[{phase:'Grupo',tickets:3,monto:1350},{phase:'Final',tickets:1,monto:800}],
    ventasPorEstadio:[{estadio:'MetLife Stadium',tickets:1,monto:800},{estadio:'Estadio Azteca',tickets:2,monto:1200}],
  };
}

async function tryLogin(){
  const email=document.getElementById('g-email').value.trim();
  const pwd  =document.getElementById('g-password').value;
  const err  =document.getElementById('g-error');
  const btn  =document.getElementById('g-submit');
  err.classList.add('hidden');
  btn.disabled=true;
  document.getElementById('g-text').classList.add('hidden');
  document.getElementById('g-loading').classList.remove('hidden');
  try {
    const res=await api.login(email,pwd);
    if(res.rol!=='Admin') throw new Error('Solo administradores pueden acceder a este panel.');
    session.save(res);
    document.getElementById('login-guard').classList.add('hidden');
    document.getElementById('admin-shell').classList.remove('hidden');
    document.getElementById('admin-name').textContent=res.nombre;
    loadDashboard();
  } catch(e){
    err.textContent=e.message; err.classList.remove('hidden');
  } finally {
    btn.disabled=false;
    document.getElementById('g-text').classList.remove('hidden');
    document.getElementById('g-loading').classList.add('hidden');
  }
}

function logout(){ session.clear(); location.reload(); }

function switchSection(name){
  document.querySelectorAll('.admin-section').forEach(s=>s.classList.add('hidden'));
  document.getElementById(`section-${name}`).classList.remove('hidden');
  document.querySelectorAll('.nav-item').forEach(b=>b.classList.toggle('active',b.dataset.section===name));
  const loaders={dashboard:loadDashboard,partidos:loadPartidos,estadios:loadEstadios,usuarios:loadUsuarios,tickets:loadTickets};
  loaders[name]?.();
}

async function loadDashboard(){
  document.getElementById('dash-loading').classList.remove('hidden');
  document.getElementById('dash-content').classList.add('hidden');
  try {
    const d=await api.get('/api/admin/dashboard');
    document.getElementById('d-partidos').textContent    = d.totalPartidos;
    document.getElementById('d-usuarios').textContent    = d.totalUsuarios;
    document.getElementById('d-tickets').textContent     = d.totalTickets;
    document.getElementById('d-recaudacion').textContent = `$${d.recaudacionTotal.toLocaleString('es-AR')}`;

    const total=Math.max(d.totalTickets,1);
    document.getElementById('d-estados').innerHTML=`
      <div class="estado-row"><span class="estado-label">Confirmados</span>
        <div class="estado-bar-wrap"><div class="estado-bar bar-green" style="width:${d.ticketsConfirmados/total*100}%"></div></div>
        <span class="estado-count">${d.ticketsConfirmados}</span></div>
      <div class="estado-row"><span class="estado-label">Cancelados</span>
        <div class="estado-bar-wrap"><div class="estado-bar bar-red"   style="width:${d.ticketsCancelados/total*100}%"></div></div>
        <span class="estado-count">${d.ticketsCancelados}</span></div>`;

    const renderMini=(rows,cols)=>`<table><thead><tr>${cols.map(c=>`<th>${c}</th>`).join('')}</tr></thead><tbody>${rows.map(r=>`<tr>${Object.values(r).map((v,i)=>`<td>${i===Object.values(r).length-1?'$'+Number(v).toLocaleString('es-AR'):v}</td>`).join('')}</tr>`).join('')}</tbody></table>`;
    document.getElementById('d-fases').innerHTML     = renderMini(d.ventasPorFase,    ['Fase','Tickets','Monto']);
    document.getElementById('d-estadios-tabla').innerHTML = renderMini(d.ventasPorEstadio,['Estadio','Tickets','Monto']);

    document.getElementById('dash-loading').classList.add('hidden');
    document.getElementById('dash-content').classList.remove('hidden');
  } catch(e){ document.getElementById('dash-loading').innerHTML=`<p style="color:var(--red)">${e.message}</p>`; }
}

let _allPartidos=[];
async function loadPartidos(){
  setTableLoading('partidos',true);
  try { const data=await api.get('/api/partidos?pageSize=200'); _allPartidos=data.resultados??data; renderPartidos(_allPartidos); }
  catch(e){ showTableError('partidos',e.message); }
}
function renderPartidos(list){
  setTableLoading('partidos',false);
  document.getElementById('partidos-tbody').innerHTML=list.map(p=>`
    <tr>
      <td>${p.id}</td>
      <td><span class="badge badge-usuario">${p.phase}${p.group?` ${p.group}`:''}</span></td>
      <td>${p.flagA??''} ${p.teamA} <span style="color:var(--muted)">vs</span> ${p.flagB??''} ${p.teamB}</td>
      <td>${p.date} ${p.time}hs</td>
      <td>${p.stadium}<br><small style="color:var(--muted)">${p.city}</small></td>
      <td><span class="badge ${p.ticketsAvailable==='soldout'?'badge-cancel':p.ticketsAvailable==='limited'?'badge-pending':'badge-confirm'}">${p.totalTickets??0} 🎟</span></td>
      <td class="actions">
        <button class="btn-icon" onclick="openPartidoForm(${p.id})">✏️</button>
        <button class="btn-icon btn-del" onclick="confirmDelete('partidos',${p.id},'partido','${p.teamA} vs ${p.teamB}')">🗑</button>
      </td>
    </tr>`).join('');
}

async function openPartidoForm(id=null){
  const estadios=await api.get('/api/estadios');
  const p=id?_allPartidos.find(x=>x.id===id):null;
  const optEst=estadios.map(e=>`<option value="${e.id}"${p?.estadioId===e.id?' selected':''}>${e.nombre} — ${e.ciudad}</option>`).join('');
  document.getElementById('modal-title').textContent = id?'Editar Partido':'Nuevo Partido';
  document.getElementById('modal-body').innerHTML=`
    <div class="form-grid-2">
      <div class="form-group"><label>Fase *</label>
        <select id="mf-phase"><option value="Grupo"${p?.phase==='Grupo'?' selected':''}>Fase de Grupos</option><option value="Octavos"${p?.phase==='Octavos'?' selected':''}>Octavos</option><option value="Cuartos"${p?.phase==='Cuartos'?' selected':''}>Cuartos</option><option value="Semifinal"${p?.phase==='Semifinal'?' selected':''}>Semifinal</option><option value="Final"${p?.phase==='Final'?' selected':''}>Final</option></select></div>
      <div class="form-group"><label>Grupo (opcional)</label><input id="mf-group" value="${p?.group??''}" placeholder="A, B, C…"/></div>
      <div class="form-group"><label>Equipo A *</label><input id="mf-teamA" value="${p?.teamA??''}" placeholder="Argentina"/></div>
      <div class="form-group"><label>Bandera A *</label><input id="mf-flagA" value="${p?.flagA??''}" placeholder="🇦🇷"/></div>
      <div class="form-group"><label>Equipo B *</label><input id="mf-teamB" value="${p?.teamB??''}" placeholder="Brasil"/></div>
      <div class="form-group"><label>Bandera B *</label><input id="mf-flagB" value="${p?.flagB??''}" placeholder="🇧🇷"/></div>
      <div class="form-group"><label>Fecha y hora *</label><input type="datetime-local" id="mf-date" value="${p?`${p.date}T${p.time}`:''}"/></div>
      <div class="form-group"><label>Score A</label><input type="number" id="mf-scoreA" value="${p?.scoreA??''}" placeholder="–" min="0"/></div>
      <div class="form-group"><label>Score B</label><input type="number" id="mf-scoreB" value="${p?.scoreB??''}" placeholder="–" min="0"/></div>
      <div class="form-group form-full"><label>Estadio *</label><select id="mf-estadio"><option value="">Seleccionar…</option>${optEst}</select></div>
    </div>`;
  document.getElementById('modal-submit').onclick=async()=>{
    const body={phase:v('mf-phase'),group:v('mf-group')||null,teamA:v('mf-teamA'),flagA:v('mf-flagA'),
      teamB:v('mf-teamB'),flagB:v('mf-flagB'),matchDate:v('mf-date'),estadioId:+v('mf-estadio'),
      scoreA:v('mf-scoreA')!==''?+v('mf-scoreA'):null,scoreB:v('mf-scoreB')!==''?+v('mf-scoreB'):null};
    if(!body.teamA||!body.teamB||!body.matchDate||!body.estadioId){ showModalError('Completá los campos obligatorios.'); return; }
    try { id?await api.put(`/api/partidos/${id}`,body):await api.post('/api/partidos',body); closeModal(); loadPartidos(); }
    catch(e){ showModalError(e.message); }
  };
  openModal();
}

let _allEstadios=[];
async function loadEstadios(){
  setTableLoading('estadios',true);
  try { _allEstadios=await api.get('/api/estadios'); renderEstadios(_allEstadios); }
  catch(e){ showTableError('estadios',e.message); }
}
function renderEstadios(list){
  setTableLoading('estadios',false);
  document.getElementById('estadios-tbody').innerHTML=list.map(e=>`
    <tr>
      <td>${e.id}</td><td>${e.nombre}</td><td>${e.ciudad}</td>
      <td>${e.pais}</td><td>${(e.capacidad||0).toLocaleString('es-AR')}</td>
      <td>${e.totalPartidos??0}</td>
      <td class="actions">
        <button class="btn-icon" onclick="openEstadioForm(${e.id})">✏️</button>
        <button class="btn-icon btn-del" onclick="confirmDelete('estadios',${e.id},'estadio','${e.nombre}')">🗑</button>
      </td>
    </tr>`).join('');
}
function openEstadioForm(id=null){
  const e=id?_allEstadios.find(x=>x.id===id):null;
  document.getElementById('modal-title').textContent=id?'Editar Estadio':'Nuevo Estadio';
  document.getElementById('modal-body').innerHTML=`
    <div class="form-group form-full"><label>Nombre *</label><input id="me-nombre" value="${e?.nombre??''}"/></div>
    <div class="form-grid-2">
      <div class="form-group"><label>Ciudad *</label><input id="me-ciudad" value="${e?.ciudad??''}"/></div>
      <div class="form-group"><label>País *</label>
        <select id="me-pais"><option value="USA"${e?.pais==='USA'?' selected':''}>Estados Unidos</option><option value="CAN"${e?.pais==='CAN'?' selected':''}>Canadá</option><option value="MEX"${e?.pais==='MEX'?' selected':''}>México</option></select></div>
      <div class="form-group"><label>Capacidad *</label><input type="number" id="me-cap" value="${e?.capacidad??''}" min="1000"/></div>
      <div class="form-group"><label>URL imagen (opcional)</label><input id="me-img" value="${e?.imagenUrl??''}" placeholder="https://…"/></div>
    </div>`;
  document.getElementById('modal-submit').onclick=async()=>{
    const body={nombre:v('me-nombre'),ciudad:v('me-ciudad'),pais:v('me-pais'),capacidad:+v('me-cap'),imagenUrl:v('me-img')||null};
    if(!body.nombre||!body.ciudad||!body.capacidad){ showModalError('Completá los campos obligatorios.'); return; }
    try { id?await api.put(`/api/estadios/${id}`,body):await api.post('/api/estadios',body); closeModal(); loadEstadios(); }
    catch(e){ showModalError(e.message); }
  };
  openModal();
}

let _allUsuarios=[];
async function loadUsuarios(){
  setTableLoading('usuarios',true);
  try { _allUsuarios=await api.get('/api/usuarios'); renderUsuarios(_allUsuarios); }
  catch(e){ showTableError('usuarios',e.message); }
}
function filterUsuarios(){
  const q=document.getElementById('u-search').value.toLowerCase();
  const rol=document.getElementById('u-rol').value;
  renderUsuarios(_allUsuarios.filter(u=>
    (!q||(u.nombre+u.email+u.dni).toLowerCase().includes(q))&&
    (!rol||u.rol===rol)));
}
function renderUsuarios(list){
  setTableLoading('usuarios',false);
  document.getElementById('usuarios-tbody').innerHTML=list.map(u=>`
    <tr>
      <td>${u.id}</td><td>${u.nombre}</td><td>${u.email}</td><td>${u.dni}</td>
      <td><span class="badge ${u.rol==='Admin'?'badge-admin':'badge-usuario'}">${u.rol}</span></td>
      <td>${u.totalTickets??0}</td>
      <td>${fmtDate(u.fechaRegistro)}</td>
      <td><span class="badge ${u.activo?'badge-active':'badge-inactive'}">${u.activo?'Activo':'Inactivo'}</span></td>
      <td class="actions">
        <button class="btn-icon" onclick="openUsuarioForm(${u.id})">✏️</button>
        <button class="btn-icon btn-del" onclick="confirmDelete('usuarios',${u.id},'usuario','${u.nombre}')">🗑</button>
      </td>
    </tr>`).join('');
}
function openUsuarioForm(id){
  const u=_allUsuarios.find(x=>x.id===id);
  if(!u) return;
  document.getElementById('modal-title').textContent='Editar Usuario';
  document.getElementById('modal-body').innerHTML=`
    <div class="form-group"><label>Nombre *</label><input id="mu-nombre" value="${u.nombre}"/></div>
    <div class="form-grid-2">
      <div class="form-group"><label>Email *</label><input type="email" id="mu-email" value="${u.email}"/></div>
      <div class="form-group"><label>DNI *</label><input id="mu-dni" value="${u.dni}"/></div>
      <div class="form-group"><label>Rol *</label>
        <select id="mu-rol"><option value="Usuario"${u.rol==='Usuario'?' selected':''}>Usuario</option><option value="Admin"${u.rol==='Admin'?' selected':''}>Admin</option></select></div>
      <div class="form-group"><label>Estado</label>
        <select id="mu-activo"><option value="true"${u.activo?' selected':''}>Activo</option><option value="false"${!u.activo?' selected':''}>Inactivo</option></select></div>
    </div>`;
  document.getElementById('modal-submit').onclick=async()=>{
    const body={nombre:v('mu-nombre'),email:v('mu-email'),dni:v('mu-dni'),rol:v('mu-rol'),activo:v('mu-activo')==='true'};
    if(!body.nombre||!body.email){ showModalError('Completá los campos obligatorios.'); return; }
    try { await api.put(`/api/usuarios/${id}`,body); closeModal(); loadUsuarios(); }
    catch(e){ showModalError(e.message); }
  };
  openModal();
}

async function loadTickets(){
  setTableLoading('tickets',true);
  const estado=document.getElementById('t-estado')?.value||'';
  const sector=document.getElementById('t-sector')?.value||'';
  const q=new URLSearchParams();
  if(estado) q.set('estado',estado);
  if(sector) q.set('sector',sector);
  try {
    const list=await api.get(`/api/tickets${q.toString()?'?'+q.toString():''}`);
    setTableLoading('tickets',false);
    document.getElementById('tickets-tbody').innerHTML=list.map(t=>`
      <tr>
        <td>${t.id}</td>
        <td>${t.partidoDesc}<br><small style="color:var(--muted)">${t.estadio}</small></td>
        <td>${t.nombreComprador}<br><small style="color:var(--muted)">${t.email}</small></td>
        <td><span class="badge ${t.sector==='VIP'?'badge-admin':t.sector==='PLATEA'?'badge-usuario':'badge-pending'}">${t.sector}</span></td>
        <td>Fila ${t.fila} · Asiento ${t.asiento}</td>
        <td>USD ${t.precio}</td>
        <td><span class="badge ${t.estado==='Confirmado'?'badge-confirm':'badge-cancel'}">${t.estado}</span></td>
        <td>${fmtDate(t.fechaCompra)}</td>
        <td class="actions">${t.estado!=='Cancelado'?`<button class="btn-icon btn-del" onclick="confirmDelete('tickets',${t.id},'ticket','#${t.id}')">✗ Cancelar</button>`:''}</td>
      </tr>`).join('');
  } catch(e){ showTableError('tickets',e.message); }
}

function confirmDelete(col,id,tipo,nombre){
  const msgs={partidos:`¿Eliminar el partido "${nombre}"? Esta acción es irreversible.`,
    estadios:`¿Eliminar el estadio "${nombre}"? Solo es posible si no tiene partidos asignados.`,
    usuarios:`¿Desactivar al usuario "${nombre}"? No podrá iniciar sesión.`,
    tickets: `¿Cancelar el ticket ${nombre}? El asiento quedará disponible nuevamente.`};
  document.getElementById('confirm-title').textContent=`${col==='tickets'?'Cancelar':'Eliminar'} ${tipo}`;
  document.getElementById('confirm-msg').textContent=msgs[col]??'¿Confirmar acción?';
  document.getElementById('confirm-ok').onclick=async()=>{
    try { await api.del(`/api/${col}/${id}`); closeConfirm(); const loaders={partidos:loadPartidos,estadios:loadEstadios,usuarios:loadUsuarios,tickets:loadTickets}; loaders[col]?.(); }
    catch(e){ alert(e.message); }
  };
  document.getElementById('confirm-overlay').classList.remove('hidden');
}
function closeConfirm(){ document.getElementById('confirm-overlay').classList.add('hidden'); }

function openModal(){
  document.getElementById('modal-error').classList.add('hidden');
  document.getElementById('modal-overlay').classList.remove('hidden');
}
function closeModal(){ document.getElementById('modal-overlay').classList.add('hidden'); }
function showModalError(msg){ const e=document.getElementById('modal-error'); e.textContent=msg; e.classList.remove('hidden'); }

function setTableLoading(name,on){
  document.getElementById(`${name}-loading`).classList.toggle('hidden',!on);
  document.getElementById(`${name}-table`).classList.toggle('hidden',on);
}
function showTableError(name,msg){
  setTableLoading(name,false);
  document.getElementById(`${name}-tbody`).innerHTML=`<tr><td colspan="9" style="color:var(--red);text-align:center">${msg}</td></tr>`;
}

function v(id){ return document.getElementById(id)?.value??''; }
function fmtDate(str){ if(!str) return '–'; return new Date(str).toLocaleDateString('es-AR'); }

document.addEventListener('DOMContentLoaded', ()=>{

  if(session.valid()&&session.isAdmin()){
    document.getElementById('login-guard').classList.add('hidden');
    document.getElementById('admin-shell').classList.remove('hidden');
    document.getElementById('admin-name').textContent=session.user().nombre;
    loadDashboard();
  }

  document.getElementById('g-submit').addEventListener('click', tryLogin);
  document.getElementById('g-password').addEventListener('keydown', e=>{ if(e.key==='Enter') tryLogin(); });
  document.getElementById('btn-logout').addEventListener('click', logout);
  document.getElementById('modal-close').addEventListener('click', closeModal);
  document.getElementById('modal-overlay').addEventListener('click', e=>{ if(e.target===e.currentTarget) closeModal(); });
  document.getElementById('confirm-overlay').addEventListener('click', e=>{ if(e.target===e.currentTarget) closeConfirm(); });
  document.addEventListener('keydown', e=>{ if(e.key==='Escape'){ closeModal(); closeConfirm(); } });

  document.querySelectorAll('.nav-item').forEach(btn=>{
    btn.addEventListener('click', ()=>switchSection(btn.dataset.section));
  });
});