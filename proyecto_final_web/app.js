const CONFIG = {
  USE_MOCK_API: false,
  BASE_URL:     'https://localhost:7123',
  MOCK_DELAY_MS: 600,
};

const sessionStore = {
  KEY_TOKEN: 'fifa_token',
  KEY_USER:  'fifa_user',

  guardar(authResponse) {
    sessionStorage.setItem(this.KEY_TOKEN, authResponse.token);
    sessionStorage.setItem(this.KEY_USER,  JSON.stringify({
      nombre: authResponse.nombre,
      email:  authResponse.email,
      rol:    authResponse.rol,
      expira: authResponse.expira,
    }));
  },
  limpiar() {
    sessionStorage.removeItem(this.KEY_TOKEN);
    sessionStorage.removeItem(this.KEY_USER);
  },
  getToken()   { return sessionStorage.getItem(this.KEY_TOKEN); },
  getUser()    {
    const raw = sessionStorage.getItem(this.KEY_USER);
    return raw ? JSON.parse(raw) : null;
  },
  estaLogueado() {
    const token = this.getToken();
    const user  = this.getUser();
    if (!token || !user) return false;

    return new Date(user.expira) > new Date();
  },
};

const MOCK_MATCHES = [
  { id:1, phase:'Grupo', group:'A', teamA:'México', flagA:'🇲🇽', teamB:'Sudáfrica', flagB:'🇿🇦', scoreA:null,scoreB:null, date:'2026-06-11',time:'18:00',stadium:'MetLife Stadium', city:'East Rutherford, NJ', country:'USA', capacity:82500,ticketsAvailable:'limited'},
  { id:2, phase:'Grupo', group:'A', teamA:'Corea del Sur', flagA:'🇰🇷', teamB:'Chequia', flagB:'🇨🇿', scoreA:null,scoreB:null, date:'2026-06-11',time:'15:00',stadium:'Estadio Azteca', city:'Ciudad de México', country:'MEX', capacity:87523,ticketsAvailable:'soldout'},
  { id:3, phase:'Grupo', group:'A', teamA:'México', flagA:'🇲🇽', teamB:'Corea del Sur', flagB:'🇰🇷', scoreA:null,scoreB:null, date:'2026-06-11',time:'18:00',stadium:'SoFi Stadium', city:'Inglewood, CA', country:'USA', capacity:70240,ticketsAvailable:'available'},
  { id:4, phase:'Grupo', group:'A', teamA:'Sudáfrica', flagA:'🇿🇦', teamB:'Chequia', flagB:'🇨🇿', scoreA:null,scoreB:null, date:'2026-06-11',time:'15:00',stadium:'Estadio Akron', city:'Guadalajara', country:'MEX', capacity:45000,ticketsAvailable:'limited'},
  { id:5, phase:'Grupo', group:'A', teamA:'México', flagA:'🇲🇽', teamB:'Chequia', flagB:'🇨🇿', scoreA:null,scoreB:null, date:'2026-06-12',time:'18:00',stadium:'BC Place', city:'Vancouver', country:'CAN', capacity:54500,ticketsAvailable:'soldout'},
  { id:6, phase:'Grupo', group:'A', teamA:'Sudáfrica', flagA:'🇿🇦', teamB:'Corea del Sur', flagB:'🇰🇷', scoreA:null,scoreB:null, date:'2026-06-12',time:'15:00',stadium:'BMO Field', city:'Toronto', country:'CAN', capacity:30000,ticketsAvailable:'available'},
  { id:7, phase:'Grupo', group:'B', teamA:'Canadá', flagA:'🇨🇦', teamB:'Suiza', flagB:'🇨🇭', scoreA:null,scoreB:null, date:'2026-06-12',time:'18:00',stadium:'AT&T Stadium', city:'Arlington, TX', country:'USA', capacity:80000,ticketsAvailable:'limited'},
  { id:8, phase:'Grupo', group:'B', teamA:'Bosnia', flagA:'🇧🇦', teamB:'Qatar', flagB:'🇶🇦', scoreA:null,scoreB:null, date:'2026-06-12',time:'15:00',stadium:'Gillette Stadium', city:'Foxborough, MA', country:'USA', capacity:65878,ticketsAvailable:'soldout'},
  { id:9, phase:'Grupo', group:'B', teamA:'Canadá', flagA:'🇨🇦', teamB:'Bosnia', flagB:'🇧🇦', scoreA:null,scoreB:null, date:'2026-06-12',time:'18:00',stadium:"Levi's Stadium", city:'Santa Clara, CA', country:'USA', capacity:68500,ticketsAvailable:'available'},
  { id:10, phase:'Grupo', group:'B', teamA:'Suiza', flagA:'🇨🇭', teamB:'Qatar', flagB:'🇶🇦', scoreA:null,scoreB:null, date:'2026-06-13',time:'15:00',stadium:'Hard Rock Stadium', city:'Miami, FL', country:'USA', capacity:64767,ticketsAvailable:'limited'},
  { id:11, phase:'Grupo', group:'B', teamA:'Canadá', flagA:'🇨🇦', teamB:'Qatar', flagB:'🇶🇦', scoreA:null,scoreB:null, date:'2026-06-13',time:'18:00',stadium:'Mercedes-Benz Stadium', city:'Atlanta, GA', country:'USA', capacity:71000,ticketsAvailable:'soldout'},
  { id:12, phase:'Grupo', group:'B', teamA:'Suiza', flagA:'🇨🇭', teamB:'Bosnia', flagB:'🇧🇦', scoreA:null,scoreB:null, date:'2026-06-13',time:'15:00',stadium:'Lumen Field', city:'Seattle, WA', country:'USA', capacity:69000,ticketsAvailable:'available'},
  { id:13, phase:'Grupo', group:'C', teamA:'Brasil', flagA:'🇧🇷', teamB:'Croacia', flagB:'🇭🇷', scoreA:null,scoreB:null, date:'2026-06-13',time:'18:00',stadium:'Arrowhead Stadium', city:'Kansas City, MO', country:'USA', capacity:76416,ticketsAvailable:'limited'},
  { id:14, phase:'Grupo', group:'C', teamA:'Ghana', flagA:'🇬🇭', teamB:'Escocia', flagB:'🏴', scoreA:null,scoreB:null, date:'2026-06-13',time:'15:00',stadium:'Lincoln Financial Field', city:'Philadelphia, PA', country:'USA', capacity:69796,ticketsAvailable:'soldout'},
  { id:15, phase:'Grupo', group:'C', teamA:'Brasil', flagA:'🇧🇷', teamB:'Ghana', flagB:'🇬🇭', scoreA:null,scoreB:null, date:'2026-06-14',time:'18:00',stadium:'NRG Stadium', city:'Houston, TX', country:'USA', capacity:72220,ticketsAvailable:'available'},
  { id:16, phase:'Grupo', group:'C', teamA:'Croacia', flagA:'🇭🇷', teamB:'Escocia', flagB:'🏴', scoreA:null,scoreB:null, date:'2026-06-14',time:'15:00',stadium:'Estadio BBVA', city:'Monterrey', country:'MEX', capacity:53500,ticketsAvailable:'limited'},
  { id:17, phase:'Grupo', group:'C', teamA:'Brasil', flagA:'🇧🇷', teamB:'Escocia', flagB:'🏴', scoreA:null,scoreB:null, date:'2026-06-14',time:'18:00',stadium:'MetLife Stadium', city:'East Rutherford, NJ', country:'USA', capacity:82500,ticketsAvailable:'soldout'},
  { id:18, phase:'Grupo', group:'C', teamA:'Croacia', flagA:'🇭🇷', teamB:'Ghana', flagB:'🇬🇭', scoreA:null,scoreB:null, date:'2026-06-14',time:'15:00',stadium:'Estadio Azteca', city:'Ciudad de México', country:'MEX', capacity:87523,ticketsAvailable:'available'},
  { id:19, phase:'Grupo', group:'D', teamA:'Estados Unidos', flagA:'🇺🇸', teamB:'Paraguay', flagB:'🇵🇾', scoreA:null,scoreB:null, date:'2026-06-14',time:'18:00',stadium:'SoFi Stadium', city:'Inglewood, CA', country:'USA', capacity:70240,ticketsAvailable:'limited'},
  { id:20, phase:'Grupo', group:'D', teamA:'Australia', flagA:'🇦🇺', teamB:'Turquía', flagB:'🇹🇷', scoreA:null,scoreB:null, date:'2026-06-15',time:'15:00',stadium:'Estadio Akron', city:'Guadalajara', country:'MEX', capacity:45000,ticketsAvailable:'soldout'},
  { id:21, phase:'Grupo', group:'D', teamA:'Estados Unidos', flagA:'🇺🇸', teamB:'Australia', flagB:'🇦🇺', scoreA:null,scoreB:null, date:'2026-06-15',time:'18:00',stadium:'BC Place', city:'Vancouver', country:'CAN', capacity:54500,ticketsAvailable:'available'},
  { id:22, phase:'Grupo', group:'D', teamA:'Paraguay', flagA:'🇵🇾', teamB:'Turquía', flagB:'🇹🇷', scoreA:null,scoreB:null, date:'2026-06-15',time:'15:00',stadium:'BMO Field', city:'Toronto', country:'CAN', capacity:30000,ticketsAvailable:'limited'},
  { id:23, phase:'Grupo', group:'D', teamA:'Estados Unidos', flagA:'🇺🇸', teamB:'Turquía', flagB:'🇹🇷', scoreA:null,scoreB:null, date:'2026-06-15',time:'18:00',stadium:'AT&T Stadium', city:'Arlington, TX', country:'USA', capacity:80000,ticketsAvailable:'soldout'},
  { id:24, phase:'Grupo', group:'D', teamA:'Paraguay', flagA:'🇵🇾', teamB:'Australia', flagB:'🇦🇺', scoreA:null,scoreB:null, date:'2026-06-15',time:'15:00',stadium:'Gillette Stadium', city:'Foxborough, MA', country:'USA', capacity:65878,ticketsAvailable:'available'},
  { id:25, phase:'Grupo', group:'E', teamA:'España', flagA:'🇪🇸', teamB:'Costa de Marfil', flagB:'🇨🇮', scoreA:null,scoreB:null, date:'2026-06-16',time:'18:00',stadium:"Levi's Stadium", city:'Santa Clara, CA', country:'USA', capacity:68500,ticketsAvailable:'limited'},
  { id:26, phase:'Grupo', group:'E', teamA:'Uzbekistán', flagA:'🇺🇿', teamB:'Panamá', flagB:'🇵🇦', scoreA:null,scoreB:null, date:'2026-06-16',time:'15:00',stadium:'Hard Rock Stadium', city:'Miami, FL', country:'USA', capacity:64767,ticketsAvailable:'soldout'},
  { id:27, phase:'Grupo', group:'E', teamA:'España', flagA:'🇪🇸', teamB:'Uzbekistán', flagB:'🇺🇿', scoreA:null,scoreB:null, date:'2026-06-16',time:'18:00',stadium:'Mercedes-Benz Stadium', city:'Atlanta, GA', country:'USA', capacity:71000,ticketsAvailable:'available'},
  { id:28, phase:'Grupo', group:'E', teamA:'Costa de Marfil', flagA:'🇨🇮', teamB:'Panamá', flagB:'🇵🇦', scoreA:null,scoreB:null, date:'2026-06-16',time:'15:00',stadium:'Lumen Field', city:'Seattle, WA', country:'USA', capacity:69000,ticketsAvailable:'limited'},
  { id:29, phase:'Grupo', group:'E', teamA:'España', flagA:'🇪🇸', teamB:'Panamá', flagB:'🇵🇦', scoreA:null,scoreB:null, date:'2026-06-16',time:'18:00',stadium:'Arrowhead Stadium', city:'Kansas City, MO', country:'USA', capacity:76416,ticketsAvailable:'soldout'},
  { id:30, phase:'Grupo', group:'E', teamA:'Costa de Marfil', flagA:'🇨🇮', teamB:'Uzbekistán', flagB:'🇺🇿', scoreA:null,scoreB:null, date:'2026-06-17',time:'15:00',stadium:'Lincoln Financial Field', city:'Philadelphia, PA', country:'USA', capacity:69796,ticketsAvailable:'available'},
  { id:31, phase:'Grupo', group:'F', teamA:'Argentina', flagA:'🇦🇷', teamB:'Algeria', flagB:'🇩🇿', scoreA:null,scoreB:null, date:'2026-06-17',time:'18:00',stadium:'NRG Stadium', city:'Houston, TX', country:'USA', capacity:72220,ticketsAvailable:'limited'},
  { id:32, phase:'Grupo', group:'F', teamA:'Austria', flagA:'🇦🇹', teamB:'Jordania', flagB:'🇯🇴', scoreA:null,scoreB:null, date:'2026-06-17',time:'15:00',stadium:'Estadio BBVA', city:'Monterrey', country:'MEX', capacity:53500,ticketsAvailable:'soldout'},
  { id:33, phase:'Grupo', group:'F', teamA:'Argentina', flagA:'🇦🇷', teamB:'Austria', flagB:'🇦🇹', scoreA:null,scoreB:null, date:'2026-06-17',time:'18:00',stadium:'MetLife Stadium', city:'East Rutherford, NJ', country:'USA', capacity:82500,ticketsAvailable:'available'},
  { id:34, phase:'Grupo', group:'F', teamA:'Algeria', flagA:'🇩🇿', teamB:'Jordania', flagB:'🇯🇴', scoreA:null,scoreB:null, date:'2026-06-17',time:'15:00',stadium:'Estadio Azteca', city:'Ciudad de México', country:'MEX', capacity:87523,ticketsAvailable:'limited'},
  { id:35, phase:'Grupo', group:'F', teamA:'Argentina', flagA:'🇦🇷', teamB:'Jordania', flagB:'🇯🇴', scoreA:null,scoreB:null, date:'2026-06-18',time:'18:00',stadium:'SoFi Stadium', city:'Inglewood, CA', country:'USA', capacity:70240,ticketsAvailable:'soldout'},
  { id:36, phase:'Grupo', group:'F', teamA:'Algeria', flagA:'🇩🇿', teamB:'Austria', flagB:'🇦🇹', scoreA:null,scoreB:null, date:'2026-06-18',time:'15:00',stadium:'Estadio Akron', city:'Guadalajara', country:'MEX', capacity:45000,ticketsAvailable:'available'},
  { id:37, phase:'Grupo', group:'G', teamA:'Portugal', flagA:'🇵🇹', teamB:'Colombia', flagB:'🇨🇴', scoreA:null,scoreB:null, date:'2026-06-18',time:'18:00',stadium:'BC Place', city:'Vancouver', country:'CAN', capacity:54500,ticketsAvailable:'limited'},
  { id:38, phase:'Grupo', group:'G', teamA:'Uzbekistán2', flagA:'🇺🇿', teamB:'Egipto', flagB:'🇪🇬', scoreA:null,scoreB:null, date:'2026-06-18',time:'15:00',stadium:'BMO Field', city:'Toronto', country:'CAN', capacity:30000,ticketsAvailable:'soldout'},
  { id:39, phase:'Grupo', group:'G', teamA:'Portugal', flagA:'🇵🇹', teamB:'Uzbekistán2', flagB:'🇺🇿', scoreA:null,scoreB:null, date:'2026-06-18',time:'18:00',stadium:'AT&T Stadium', city:'Arlington, TX', country:'USA', capacity:80000,ticketsAvailable:'available'},
  { id:40, phase:'Grupo', group:'G', teamA:'Colombia', flagA:'🇨🇴', teamB:'Egipto', flagB:'🇪🇬', scoreA:null,scoreB:null, date:'2026-06-19',time:'15:00',stadium:'Gillette Stadium', city:'Foxborough, MA', country:'USA', capacity:65878,ticketsAvailable:'limited'},
  { id:41, phase:'Grupo', group:'G', teamA:'Portugal', flagA:'🇵🇹', teamB:'Egipto', flagB:'🇪🇬', scoreA:null,scoreB:null, date:'2026-06-19',time:'18:00',stadium:"Levi's Stadium", city:'Santa Clara, CA', country:'USA', capacity:68500,ticketsAvailable:'soldout'},
  { id:42, phase:'Grupo', group:'G', teamA:'Colombia', flagA:'🇨🇴', teamB:'Uzbekistán2', flagB:'🇺🇿', scoreA:null,scoreB:null, date:'2026-06-19',time:'15:00',stadium:'Hard Rock Stadium', city:'Miami, FL', country:'USA', capacity:64767,ticketsAvailable:'available'},
  { id:43, phase:'Grupo', group:'H', teamA:'Francia', flagA:'🇫🇷', teamB:'Senegal', flagB:'🇸🇳', scoreA:null,scoreB:null, date:'2026-06-19',time:'18:00',stadium:'Mercedes-Benz Stadium', city:'Atlanta, GA', country:'USA', capacity:71000,ticketsAvailable:'limited'},
  { id:44, phase:'Grupo', group:'H', teamA:'Noruega', flagA:'🇳🇴', teamB:'Irak', flagB:'🇮🇶', scoreA:null,scoreB:null, date:'2026-06-19',time:'15:00',stadium:'Lumen Field', city:'Seattle, WA', country:'USA', capacity:69000,ticketsAvailable:'soldout'},
  { id:45, phase:'Grupo', group:'H', teamA:'Francia', flagA:'🇫🇷', teamB:'Noruega', flagB:'🇳🇴', scoreA:null,scoreB:null, date:'2026-06-20',time:'18:00',stadium:'Arrowhead Stadium', city:'Kansas City, MO', country:'USA', capacity:76416,ticketsAvailable:'available'},
  { id:46, phase:'Grupo', group:'H', teamA:'Senegal', flagA:'🇸🇳', teamB:'Irak', flagB:'🇮🇶', scoreA:null,scoreB:null, date:'2026-06-20',time:'15:00',stadium:'Lincoln Financial Field', city:'Philadelphia, PA', country:'USA', capacity:69796,ticketsAvailable:'limited'},
  { id:47, phase:'Grupo', group:'H', teamA:'Francia', flagA:'🇫🇷', teamB:'Irak', flagB:'🇮🇶', scoreA:null,scoreB:null, date:'2026-06-20',time:'18:00',stadium:'NRG Stadium', city:'Houston, TX', country:'USA', capacity:72220,ticketsAvailable:'soldout'},
  { id:48, phase:'Grupo', group:'H', teamA:'Senegal', flagA:'🇸🇳', teamB:'Noruega', flagB:'🇳🇴', scoreA:null,scoreB:null, date:'2026-06-20',time:'15:00',stadium:'Estadio BBVA', city:'Monterrey', country:'MEX', capacity:53500,ticketsAvailable:'available'},
  { id:49, phase:'Grupo', group:'I', teamA:'Inglaterra', flagA:'🏴', teamB:'Curazao', flagB:'🇨🇼', scoreA:null,scoreB:null, date:'2026-06-20',time:'18:00',stadium:'MetLife Stadium', city:'East Rutherford, NJ', country:'USA', capacity:82500,ticketsAvailable:'limited'},
  { id:50, phase:'Grupo', group:'I', teamA:'Nueva Zelanda', flagA:'🇳🇿', teamB:'Costa Rica', flagB:'🇨🇷', scoreA:null,scoreB:null, date:'2026-06-21',time:'15:00',stadium:'Estadio Azteca', city:'Ciudad de México', country:'MEX', capacity:87523,ticketsAvailable:'soldout'},
  { id:51, phase:'Grupo', group:'I', teamA:'Inglaterra', flagA:'🏴', teamB:'Nueva Zelanda', flagB:'🇳🇿', scoreA:null,scoreB:null, date:'2026-06-21',time:'18:00',stadium:'SoFi Stadium', city:'Inglewood, CA', country:'USA', capacity:70240,ticketsAvailable:'available'},
  { id:52, phase:'Grupo', group:'I', teamA:'Curazao', flagA:'🇨🇼', teamB:'Costa Rica', flagB:'🇨🇷', scoreA:null,scoreB:null, date:'2026-06-21',time:'15:00',stadium:'Estadio Akron', city:'Guadalajara', country:'MEX', capacity:45000,ticketsAvailable:'limited'},
  { id:53, phase:'Grupo', group:'I', teamA:'Inglaterra', flagA:'🏴', teamB:'Costa Rica', flagB:'🇨🇷', scoreA:null,scoreB:null, date:'2026-06-21',time:'18:00',stadium:'BC Place', city:'Vancouver', country:'CAN', capacity:54500,ticketsAvailable:'soldout'},
  { id:54, phase:'Grupo', group:'I', teamA:'Curazao', flagA:'🇨🇼', teamB:'Nueva Zelanda', flagB:'🇳🇿', scoreA:null,scoreB:null, date:'2026-06-21',time:'15:00',stadium:'BMO Field', city:'Toronto', country:'CAN', capacity:30000,ticketsAvailable:'available'},
  { id:55, phase:'Grupo', group:'J', teamA:'Bélgica', flagA:'🇧🇪', teamB:'Marruecos', flagB:'🇲🇦', scoreA:null,scoreB:null, date:'2026-06-22',time:'18:00',stadium:'AT&T Stadium', city:'Arlington, TX', country:'USA', capacity:80000,ticketsAvailable:'limited'},
  { id:56, phase:'Grupo', group:'J', teamA:'Cabo Verde', flagA:'🇨🇻', teamB:'Haití', flagB:'🇭🇹', scoreA:null,scoreB:null, date:'2026-06-22',time:'15:00',stadium:'Gillette Stadium', city:'Foxborough, MA', country:'USA', capacity:65878,ticketsAvailable:'soldout'},
  { id:57, phase:'Grupo', group:'J', teamA:'Bélgica', flagA:'🇧🇪', teamB:'Cabo Verde', flagB:'🇨🇻', scoreA:null,scoreB:null, date:'2026-06-22',time:'18:00',stadium:"Levi's Stadium", city:'Santa Clara, CA', country:'USA', capacity:68500,ticketsAvailable:'available'},
  { id:58, phase:'Grupo', group:'J', teamA:'Marruecos', flagA:'🇲🇦', teamB:'Haití', flagB:'🇭🇹', scoreA:null,scoreB:null, date:'2026-06-22',time:'15:00',stadium:'Hard Rock Stadium', city:'Miami, FL', country:'USA', capacity:64767,ticketsAvailable:'limited'},
  { id:59, phase:'Grupo', group:'J', teamA:'Bélgica', flagA:'🇧🇪', teamB:'Haití', flagB:'🇭🇹', scoreA:null,scoreB:null, date:'2026-06-22',time:'18:00',stadium:'Mercedes-Benz Stadium', city:'Atlanta, GA', country:'USA', capacity:71000,ticketsAvailable:'soldout'},
  { id:60, phase:'Grupo', group:'J', teamA:'Marruecos', flagA:'🇲🇦', teamB:'Cabo Verde', flagB:'🇨🇻', scoreA:null,scoreB:null, date:'2026-06-23',time:'15:00',stadium:'Lumen Field', city:'Seattle, WA', country:'USA', capacity:69000,ticketsAvailable:'available'},
  { id:61, phase:'Grupo', group:'K', teamA:'Alemania', flagA:'🇩🇪', teamB:'Ecuador', flagB:'🇪🇨', scoreA:null,scoreB:null, date:'2026-06-23',time:'18:00',stadium:'Arrowhead Stadium', city:'Kansas City, MO', country:'USA', capacity:76416,ticketsAvailable:'limited'},
  { id:62, phase:'Grupo', group:'K', teamA:'Japón', flagA:'🇯🇵', teamB:'RD Congo', flagB:'🇨🇩', scoreA:null,scoreB:null, date:'2026-06-23',time:'15:00',stadium:'Lincoln Financial Field', city:'Philadelphia, PA', country:'USA', capacity:69796,ticketsAvailable:'soldout'},
  { id:63, phase:'Grupo', group:'K', teamA:'Alemania', flagA:'🇩🇪', teamB:'Japón', flagB:'🇯🇵', scoreA:null,scoreB:null, date:'2026-06-23',time:'18:00',stadium:'NRG Stadium', city:'Houston, TX', country:'USA', capacity:72220,ticketsAvailable:'available'},
  { id:64, phase:'Grupo', group:'K', teamA:'Ecuador', flagA:'🇪🇨', teamB:'RD Congo', flagB:'🇨🇩', scoreA:null,scoreB:null, date:'2026-06-23',time:'15:00',stadium:'Estadio BBVA', city:'Monterrey', country:'MEX', capacity:53500,ticketsAvailable:'limited'},
  { id:65, phase:'Grupo', group:'K', teamA:'Alemania', flagA:'🇩🇪', teamB:'RD Congo', flagB:'🇨🇩', scoreA:null,scoreB:null, date:'2026-06-24',time:'18:00',stadium:'MetLife Stadium', city:'East Rutherford, NJ', country:'USA', capacity:82500,ticketsAvailable:'soldout'},
  { id:66, phase:'Grupo', group:'K', teamA:'Ecuador', flagA:'🇪🇨', teamB:'Japón', flagB:'🇯🇵', scoreA:null,scoreB:null, date:'2026-06-24',time:'15:00',stadium:'Estadio Azteca', city:'Ciudad de México', country:'MEX', capacity:87523,ticketsAvailable:'available'},
  { id:67, phase:'Grupo', group:'L', teamA:'Países Bajos', flagA:'🇳🇱', teamB:'Uruguay', flagB:'🇺🇾', scoreA:null,scoreB:null, date:'2026-06-24',time:'18:00',stadium:'SoFi Stadium', city:'Inglewood, CA', country:'USA', capacity:70240,ticketsAvailable:'limited'},
  { id:68, phase:'Grupo', group:'L', teamA:'Túnez', flagA:'🇹🇳', teamB:'Arabia Saudita', flagB:'🇸🇦', scoreA:null,scoreB:null, date:'2026-06-24',time:'15:00',stadium:'Estadio Akron', city:'Guadalajara', country:'MEX', capacity:45000,ticketsAvailable:'soldout'},
  { id:69, phase:'Grupo', group:'L', teamA:'Países Bajos', flagA:'🇳🇱', teamB:'Túnez', flagB:'🇹🇳', scoreA:null,scoreB:null, date:'2026-06-24',time:'18:00',stadium:'BC Place', city:'Vancouver', country:'CAN', capacity:54500,ticketsAvailable:'available'},
  { id:70, phase:'Grupo', group:'L', teamA:'Uruguay', flagA:'🇺🇾', teamB:'Arabia Saudita', flagB:'🇸🇦', scoreA:null,scoreB:null, date:'2026-06-25',time:'15:00',stadium:'BMO Field', city:'Toronto', country:'CAN', capacity:30000,ticketsAvailable:'limited'},
  { id:71, phase:'Grupo', group:'L', teamA:'Países Bajos', flagA:'🇳🇱', teamB:'Arabia Saudita', flagB:'🇸🇦', scoreA:null,scoreB:null, date:'2026-06-25',time:'18:00',stadium:'AT&T Stadium', city:'Arlington, TX', country:'USA', capacity:80000,ticketsAvailable:'soldout'},
  { id:72, phase:'Grupo', group:'L', teamA:'Uruguay', flagA:'🇺🇾', teamB:'Túnez', flagB:'🇹🇳', scoreA:null,scoreB:null, date:'2026-06-25',time:'15:00',stadium:'Gillette Stadium', city:'Foxborough, MA', country:'USA', capacity:65878,ticketsAvailable:'available'},
  { id:73, phase:'Dieciseisavos', group:null, teamA:'Ganador GE', flagA:'🏆', teamB:'2do Grupo H', flagB:'🥈', scoreA:null,scoreB:null, date:'2026-06-28',time:'13:00',stadium:"Levi's Stadium", city:'Santa Clara, CA', country:'USA', capacity:68500,ticketsAvailable:'limited'},
  { id:74, phase:'Dieciseisavos', group:null, teamA:'Ganador GF', flagA:'🏆', teamB:'2do Grupo I', flagB:'🥈', scoreA:null,scoreB:null, date:'2026-06-28',time:'16:00',stadium:'Hard Rock Stadium', city:'Miami, FL', country:'USA', capacity:64767,ticketsAvailable:'soldout'},
  { id:75, phase:'Dieciseisavos', group:null, teamA:'Ganador GG', flagA:'🏆', teamB:'2do Grupo J', flagB:'🥈', scoreA:null,scoreB:null, date:'2026-06-28',time:'19:00',stadium:'Mercedes-Benz Stadium', city:'Atlanta, GA', country:'USA', capacity:71000,ticketsAvailable:'available'},
  { id:76, phase:'Dieciseisavos', group:null, teamA:'Ganador GH', flagA:'🏆', teamB:'2do Grupo K', flagB:'🥈', scoreA:null,scoreB:null, date:'2026-06-29',time:'13:00',stadium:'Lumen Field', city:'Seattle, WA', country:'USA', capacity:69000,ticketsAvailable:'limited'},
  { id:77, phase:'Dieciseisavos', group:null, teamA:'Ganador GI', flagA:'🏆', teamB:'2do Grupo L', flagB:'🥈', scoreA:null,scoreB:null, date:'2026-06-29',time:'16:00',stadium:'Arrowhead Stadium', city:'Kansas City, MO', country:'USA', capacity:76416,ticketsAvailable:'soldout'},
  { id:78, phase:'Dieciseisavos', group:null, teamA:'Ganador GJ', flagA:'🏆', teamB:'2do Grupo A', flagB:'🥈', scoreA:null,scoreB:null, date:'2026-06-29',time:'19:00',stadium:'Lincoln Financial Field', city:'Philadelphia, PA', country:'USA', capacity:69796,ticketsAvailable:'available'},
  { id:79, phase:'Dieciseisavos', group:null, teamA:'Ganador GK', flagA:'🏆', teamB:'2do Grupo B', flagB:'🥈', scoreA:null,scoreB:null, date:'2026-06-30',time:'13:00',stadium:'NRG Stadium', city:'Houston, TX', country:'USA', capacity:72220,ticketsAvailable:'limited'},
  { id:80, phase:'Dieciseisavos', group:null, teamA:'Ganador GL', flagA:'🏆', teamB:'2do Grupo C', flagB:'🥈', scoreA:null,scoreB:null, date:'2026-06-30',time:'16:00',stadium:'Estadio BBVA', city:'Monterrey', country:'MEX', capacity:53500,ticketsAvailable:'soldout'},
  { id:81, phase:'Dieciseisavos', group:null, teamA:'Ganador GA', flagA:'🏆', teamB:'2do Grupo D', flagB:'🥈', scoreA:null,scoreB:null, date:'2026-06-30',time:'19:00',stadium:'MetLife Stadium', city:'East Rutherford, NJ', country:'USA', capacity:82500,ticketsAvailable:'available'},
  { id:82, phase:'Dieciseisavos', group:null, teamA:'Ganador GB', flagA:'🏆', teamB:'2do Grupo E', flagB:'🥈', scoreA:null,scoreB:null, date:'2026-07-01',time:'13:00',stadium:'Estadio Azteca', city:'Ciudad de México', country:'MEX', capacity:87523,ticketsAvailable:'limited'},
  { id:83, phase:'Dieciseisavos', group:null, teamA:'Ganador GC', flagA:'🏆', teamB:'2do Grupo F', flagB:'🥈', scoreA:null,scoreB:null, date:'2026-07-01',time:'16:00',stadium:'SoFi Stadium', city:'Inglewood, CA', country:'USA', capacity:70240,ticketsAvailable:'soldout'},
  { id:84, phase:'Dieciseisavos', group:null, teamA:'Ganador GD', flagA:'🏆', teamB:'2do Grupo G', flagB:'🥈', scoreA:null,scoreB:null, date:'2026-07-01',time:'19:00',stadium:'Estadio Akron', city:'Guadalajara', country:'MEX', capacity:45000,ticketsAvailable:'available'},
  { id:85, phase:'Dieciseisavos', group:null, teamA:'Ganador GE', flagA:'🏆', teamB:'2do Grupo H', flagB:'🥈', scoreA:null,scoreB:null, date:'2026-07-02',time:'13:00',stadium:'BC Place', city:'Vancouver', country:'CAN', capacity:54500,ticketsAvailable:'limited'},
  { id:86, phase:'Dieciseisavos', group:null, teamA:'Ganador GF', flagA:'🏆', teamB:'2do Grupo I', flagB:'🥈', scoreA:null,scoreB:null, date:'2026-07-02',time:'16:00',stadium:'BMO Field', city:'Toronto', country:'CAN', capacity:30000,ticketsAvailable:'soldout'},
  { id:87, phase:'Dieciseisavos', group:null, teamA:'Ganador GG', flagA:'🏆', teamB:'2do Grupo J', flagB:'🥈', scoreA:null,scoreB:null, date:'2026-07-02',time:'19:00',stadium:'AT&T Stadium', city:'Arlington, TX', country:'USA', capacity:80000,ticketsAvailable:'available'},
  { id:88, phase:'Dieciseisavos', group:null, teamA:'Ganador GH', flagA:'🏆', teamB:'2do Grupo K', flagB:'🥈', scoreA:null,scoreB:null, date:'2026-07-03',time:'13:00',stadium:'Gillette Stadium', city:'Foxborough, MA', country:'USA', capacity:65878,ticketsAvailable:'limited'},
  { id:89, phase:'Octavos', group:null, teamA:'Ganador D1', flagA:'🔥', teamB:'Ganador D2', flagB:'🔥', scoreA:null,scoreB:null, date:'2026-07-04',time:'13:00',stadium:"Levi's Stadium", city:'Santa Clara, CA', country:'USA', capacity:68500,ticketsAvailable:'soldout'},
  { id:90, phase:'Octavos', group:null, teamA:'Ganador D3', flagA:'🔥', teamB:'Ganador D4', flagB:'🔥', scoreA:null,scoreB:null, date:'2026-07-04',time:'16:00',stadium:'Hard Rock Stadium', city:'Miami, FL', country:'USA', capacity:64767,ticketsAvailable:'available'},
  { id:91, phase:'Octavos', group:null, teamA:'Ganador D5', flagA:'🔥', teamB:'Ganador D6', flagB:'🔥', scoreA:null,scoreB:null, date:'2026-07-04',time:'19:00',stadium:'Mercedes-Benz Stadium', city:'Atlanta, GA', country:'USA', capacity:71000,ticketsAvailable:'limited'},
  { id:92, phase:'Octavos', group:null, teamA:'Ganador D7', flagA:'🔥', teamB:'Ganador D8', flagB:'🔥', scoreA:null,scoreB:null, date:'2026-07-05',time:'13:00',stadium:'Lumen Field', city:'Seattle, WA', country:'USA', capacity:69000,ticketsAvailable:'soldout'},
  { id:93, phase:'Octavos', group:null, teamA:'Ganador D9', flagA:'🔥', teamB:'Ganador D10', flagB:'🔥', scoreA:null,scoreB:null, date:'2026-07-05',time:'16:00',stadium:'Arrowhead Stadium', city:'Kansas City, MO', country:'USA', capacity:76416,ticketsAvailable:'available'},
  { id:94, phase:'Octavos', group:null, teamA:'Ganador D11', flagA:'🔥', teamB:'Ganador D12', flagB:'🔥', scoreA:null,scoreB:null, date:'2026-07-05',time:'19:00',stadium:'Lincoln Financial Field', city:'Philadelphia, PA', country:'USA', capacity:69796,ticketsAvailable:'limited'},
  { id:95, phase:'Octavos', group:null, teamA:'Ganador D13', flagA:'🔥', teamB:'Ganador D14', flagB:'🔥', scoreA:null,scoreB:null, date:'2026-07-06',time:'13:00',stadium:'NRG Stadium', city:'Houston, TX', country:'USA', capacity:72220,ticketsAvailable:'soldout'},
  { id:96, phase:'Octavos', group:null, teamA:'Ganador D15', flagA:'🔥', teamB:'Ganador D16', flagB:'🔥', scoreA:null,scoreB:null, date:'2026-07-06',time:'16:00',stadium:'Estadio BBVA', city:'Monterrey', country:'MEX', capacity:53500,ticketsAvailable:'available'},
  { id:97, phase:'Cuartos', group:null, teamA:'Ganador O1', flagA:'⭐', teamB:'Ganador O2', flagB:'⭐', scoreA:null,scoreB:null, date:'2026-07-09',time:'15:00',stadium:'MetLife Stadium', city:'East Rutherford, NJ', country:'USA', capacity:82500,ticketsAvailable:'limited'},
  { id:98, phase:'Cuartos', group:null, teamA:'Ganador O3', flagA:'⭐', teamB:'Ganador O4', flagB:'⭐', scoreA:null,scoreB:null, date:'2026-07-09',time:'19:00',stadium:'Estadio Azteca', city:'Ciudad de México', country:'MEX', capacity:87523,ticketsAvailable:'soldout'},
  { id:99, phase:'Cuartos', group:null, teamA:'Ganador O5', flagA:'⭐', teamB:'Ganador O6', flagB:'⭐', scoreA:null,scoreB:null, date:'2026-07-10',time:'15:00',stadium:'SoFi Stadium', city:'Inglewood, CA', country:'USA', capacity:70240,ticketsAvailable:'available'},
  { id:100, phase:'Cuartos', group:null, teamA:'Ganador O7', flagA:'⭐', teamB:'Ganador O8', flagB:'⭐', scoreA:null,scoreB:null, date:'2026-07-10',time:'19:00',stadium:'Estadio Akron', city:'Guadalajara', country:'MEX', capacity:45000,ticketsAvailable:'limited'},
  { id:101, phase:'Semifinal', group:null, teamA:'Ganador C1', flagA:'🌟', teamB:'Ganador C2', flagB:'🌟', scoreA:null,scoreB:null, date:'2026-07-14',time:'15:00',stadium:'AT&T Stadium', city:'Arlington, TX', country:'USA', capacity:80000,ticketsAvailable:'limited'},
  { id:102, phase:'Semifinal', group:null, teamA:'Ganador C3', flagA:'🌟', teamB:'Ganador C4', flagB:'🌟', scoreA:null,scoreB:null, date:'2026-07-15',time:'15:00',stadium:'Mercedes-Benz Stadium', city:'Atlanta, GA', country:'USA', capacity:71000,ticketsAvailable:'limited'},
  { id:103, phase:'TercerPuesto', group:null, teamA:'Perdedor S1', flagA:'🥉', teamB:'Perdedor S2', flagB:'🥉', scoreA:null,scoreB:null, date:'2026-07-18',time:'15:00',stadium:'Hard Rock Stadium', city:'Miami, FL', country:'USA', capacity:64767,ticketsAvailable:'available'},
  { id:104, phase:'Final', group:null, teamA:'Ganador S1', flagA:'🏆', teamB:'Ganador S2', flagB:'🏆', scoreA:null,scoreB:null, date:'2026-07-19',time:'15:00',stadium:'MetLife Stadium', city:'East Rutherford, NJ', country:'USA', capacity:82500,ticketsAvailable:'limited'},
];

const _mockUsers   = [{ id:1, nombre:'Admin', email:'admin@tuinc.com', password:'Admin123!', rol:'Admin', dni:'00000001' }];
const _mockTickets = [];
let   _mockUserId  = 1;
let   _mockTicketId= 100;

const authService = {

  async registro(body) {
    if (CONFIG.USE_MOCK_API) {
      if (_mockUsers.find(u => u.email === body.email.toLowerCase()))
        throw new Error('Ya existe una cuenta con ese email.');
      const user = { id: ++_mockUserId, nombre: body.nombre, email: body.email.toLowerCase(),
                     password: body.password, dni: body.dni, rol: 'Usuario' };
      _mockUsers.push(user);
      return this._mockAuth(user);
    }
    const r = await fetch(`${CONFIG.BASE_URL}/api/auth/registro`, {
      method: 'POST', headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(body),
    });
    const data = await r.json();
    if (!r.ok) throw new Error(data.message || `HTTP ${r.status}`);
    return data;
  },

  async login(body) {
    if (CONFIG.USE_MOCK_API) {
      const user = _mockUsers.find(u => u.email === body.email.toLowerCase() && u.password === body.password);
      if (!user) throw new Error('Email o contraseña incorrectos.');
      return this._mockAuth(user);
    }
    const r = await fetch(`${CONFIG.BASE_URL}/api/auth/login`, {
      method: 'POST', headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(body),
    });
    const data = await r.json();
    if (!r.ok) throw new Error(data.message || `HTTP ${r.status}`);
    return data;
  },

  _mockAuth(user) {
    const expira = new Date(Date.now() + 60 * 60 * 1000);

    const fakeToken = btoa(JSON.stringify({ sub: user.id, email: user.email, rol: user.rol, exp: expira.toISOString() }));
    return new Promise(res => setTimeout(() => res({
      token: fakeToken, nombre: user.nombre,
      email: user.email, rol: user.rol, expira: expira.toISOString(),
    }), CONFIG.MOCK_DELAY_MS));
  },
};

const apiService = {

  _headers(auth = false) {
    const h = { 'Content-Type': 'application/json' };
    if (auth) {
      const token = sessionStore.getToken();
      if (token) h['Authorization'] = `Bearer ${token}`;
    }
    return h;
  },

  async getMatches() {
    if (CONFIG.USE_MOCK_API) return this._mock('/api/partidos', MOCK_MATCHES);
    const r = await fetch(`${CONFIG.BASE_URL}/api/partidos?pageSize=200`);
    if (!r.ok) throw new Error(`HTTP ${r.status}`);
    const data = await r.json();
    // El endpoint ahora devuelve { total, page, pageSize, totalPages, resultados: [...] }
    return data.resultados ?? data;
  },

  async getMatchById(id) {
    if (CONFIG.USE_MOCK_API) {
      const m = MOCK_MATCHES.find(x => x.id === id);
      if (!m) throw new Error('Partido no encontrado');
      return this._mock(`/api/partidos/${id}`, m);
    }
    const r = await fetch(`${CONFIG.BASE_URL}/api/partidos/${id}`);
    if (!r.ok) throw new Error(`HTTP ${r.status}`);
    return r.json();
  },

  async comprarTicket(body) {
    if (CONFIG.USE_MOCK_API) {
      if (!sessionStore.estaLogueado()) throw new Error('Debés iniciar sesión para comprar.');
      const user    = sessionStore.getUser();
      const partido = MOCK_MATCHES.find(m => m.id === body.partidoId);
      if (!partido) throw new Error('Partido no encontrado.');
      const dup = _mockTickets.find(t =>
        t.partidoId === body.partidoId && t.sector === body.sector &&
        t.fila === body.fila && t.asiento === body.asiento);
      if (dup) throw new Error('Ese asiento ya está reservado.');
      const precios = { VIP:800, PLATEA:400, POPULAR:150 };
      const ticket = {
        id: ++_mockTicketId, partidoId: body.partidoId,
        partidoDesc: `${partido.teamA} vs ${partido.teamB}`,
        fecha: `${partido.date} ${partido.time}`,
        estadio: partido.stadium,
        nombreComprador: user.nombre, email: user.email,
        sector: body.sector, fila: body.fila, asiento: body.asiento,
        precio: precios[body.sector] ?? 200,
        estado: 'Confirmado',
        codigoQR: btoa(`FIFA2026-P${body.partidoId}-${body.sector}-${body.fila}${body.asiento}`).slice(0,16).toUpperCase(),
        fechaCompra: new Date().toISOString(),
      };
      _mockTickets.push(ticket);
      return this._mock('/api/tickets', ticket);
    }
    const r = await fetch(`${CONFIG.BASE_URL}/api/tickets`, {
      method: 'POST', headers: this._headers(true),
      body: JSON.stringify({ partidoId: body.partidoId, sector: body.sector, fila: body.fila, asiento: body.asiento }),
    });
    if (r.status === 401) throw new Error('Sesión expirada. Iniciá sesión nuevamente.');
    const data = await r.json();
    if (!r.ok) throw new Error(data.message || `HTTP ${r.status}`);
    return data;
  },

  async getMisTickets() {
    if (CONFIG.USE_MOCK_API) {
      if (!sessionStore.estaLogueado()) throw new Error('Debés iniciar sesión.');
      const user = sessionStore.getUser();
      const resultado = _mockTickets.filter(t => t.email === user.email);
      return this._mock('/api/tickets/mis-tickets', resultado);
    }
    const r = await fetch(`${CONFIG.BASE_URL}/api/tickets/mis-tickets`, { headers: this._headers(true) });
    if (r.status === 401) throw new Error('Sesión expirada.');
    if (!r.ok) throw new Error(`HTTP ${r.status}`);
    return r.json();
  },

  _mock(endpoint, data) {
    console.info(`[API MOCK] ${endpoint}`);
    return new Promise(res => setTimeout(() => res(JSON.parse(JSON.stringify(data))), CONFIG.MOCK_DELAY_MS));
  },
};

const state = {
  allMatches:   [],
  filtered:     [],
  currentMatch: null,
  filters: { phase:'', country:'', search:'' },
};

function formatDate(str) {
  const [y,m,d] = str.split('-');
  return new Date(y,m-1,d).toLocaleDateString('es-AR',{weekday:'long',year:'numeric',month:'long',day:'numeric'});
}
function formatCapacity(n) { return n.toLocaleString('es-AR'); }
function countryName(c)    { return {USA:'Estados Unidos',CAN:'Canadá',MEX:'México'}[c]??c; }
function getAvailabilityHTML(type) {
  return { available:`<span class="ticket-availability avail-available">✓ Entradas disponibles</span>`,
           limited:  `<span class="ticket-availability avail-limited">⚡ Últimas entradas</span>`,
           soldout:  `<span class="ticket-availability avail-soldout">✗ Agotado</span>` }[type]??'';
}
function getStatusLabel(m) {
  const diff = new Date(`${m.date}T${m.time}`) - new Date();
  if (diff<0&&diff>-7200000) return {label:'🔴 EN VIVO',css:'status-live'};
  if (diff<0)                return {label:'✓ Finalizado',css:'status-finished'};
  return                            {label:'🟢 Próximo',  css:'status-upcoming'};
}

function actualizarHeaderAuth() {
  const authArea = document.getElementById('auth-area');
  const userArea = document.getElementById('user-area');
  const greeting = document.getElementById('user-greeting');

  if (sessionStore.estaLogueado()) {
    const user = sessionStore.getUser();
    authArea.classList.add('hidden');
    userArea.classList.remove('hidden');
    greeting.innerHTML = `Hola, <strong>${user.nombre.split(' ')[0]}</strong>`;
  } else {
    authArea.classList.remove('hidden');
    userArea.classList.add('hidden');
  }
}

function logout() {
  sessionStore.limpiar();
  actualizarHeaderAuth();
  closeAllModals();
}

function resetAuthForm(prefix) {
  ['nombre','email','dni','password','confirm'].forEach(f => {
    const el = document.getElementById(`${prefix}-${f}`);
    if (el) { el.value=''; el.classList.remove('input-error'); }
  });
  ['nombre','email','dni','password','confirm','global'].forEach(f => {
    const el = document.getElementById(`err-${prefix}-${f}`);
    if (el) { el.textContent=''; el.classList.add('hidden'); }
  });
}

async function submitLogin() {
  const email    = document.getElementById('login-email').value.trim();
  const password = document.getElementById('login-password').value;
  let valid = true;

  if (!email || !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) {
    setFieldError('login-email','err-login-email','Email inválido.'); valid=false;
  } else clearFieldError('login-email','err-login-email');

  if (!password) {
    setFieldError('login-password','err-login-password','Ingresá tu contraseña.'); valid=false;
  } else clearFieldError('login-password','err-login-password');

  if (!valid) return;

  setLoading('login', true);
  try {
    const res = await authService.login({ email, password });
    sessionStore.guardar(res);
    actualizarHeaderAuth();
    closeAllModals();
    resetAuthForm('login');

    if (state.pendingMatch) { openCompraModal(); state.pendingMatch = false; }
  } catch(e) {
    showGlobalError('err-login-global', e.message);
  } finally {
    setLoading('login', false);
  }
}

async function submitRegistro() {
  const nombre   = document.getElementById('reg-nombre').value.trim();
  const email    = document.getElementById('reg-email').value.trim();
  const dni      = document.getElementById('reg-dni').value.trim();
  const password = document.getElementById('reg-password').value;
  const confirm  = document.getElementById('reg-confirm').value;
  let valid = true;

  if (nombre.length < 3)  { setFieldError('reg-nombre','err-reg-nombre','Nombre muy corto (mín. 3 letras).'); valid=false; } else clearFieldError('reg-nombre','err-reg-nombre');
  if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) { setFieldError('reg-email','err-reg-email','Email inválido.'); valid=false; } else clearFieldError('reg-email','err-reg-email');
  if (dni.length < 6)     { setFieldError('reg-dni','err-reg-dni','DNI/Pasaporte requerido.'); valid=false; } else clearFieldError('reg-dni','err-reg-dni');
  if (password.length < 6){ setFieldError('reg-password','err-reg-password','Mínimo 6 caracteres.'); valid=false; } else clearFieldError('reg-password','err-reg-password');
  if (password !== confirm){ setFieldError('reg-confirm','err-reg-confirm','Las contraseñas no coinciden.'); valid=false; } else clearFieldError('reg-confirm','err-reg-confirm');

  if (!valid) return;

  setLoading('reg', true);
  try {
    const res = await authService.registro({ nombre, email, password, dni });
    sessionStore.guardar(res);
    actualizarHeaderAuth();
    closeAllModals();
    resetAuthForm('reg');
    if (state.pendingMatch) { openCompraModal(); state.pendingMatch = false; }
  } catch(e) {
    showGlobalError('err-reg-global', e.message);
  } finally {
    setLoading('reg', false);
  }
}

function setFieldError(fieldId, errId, msg) {
  document.getElementById(fieldId)?.classList.add('input-error');
  const err = document.getElementById(errId);
  if (err) err.textContent = msg;
}
function clearFieldError(fieldId, errId) {
  document.getElementById(fieldId)?.classList.remove('input-error');
  const err = document.getElementById(errId);
  if (err) err.textContent = '';
}
function showGlobalError(errId, msg) {
  const el = document.getElementById(errId);
  if (!el) return;
  el.textContent = msg;
  el.classList.remove('hidden');
}
function setLoading(prefix, on) {
  const map = { login:['login-btn-text','login-btn-loading','btn-submit-login'],
                reg:  ['reg-btn-text',  'reg-btn-loading',  'btn-submit-registro'] };
  const [textId, loadId, btnId] = map[prefix];
  document.getElementById(textId)?.classList.toggle('hidden', on);
  document.getElementById(loadId)?.classList.toggle('hidden', !on);
  const btn = document.getElementById(btnId);
  if (btn) btn.disabled = on;
}

function renderMatches(matches) {
  const grid  = document.getElementById('matches-grid');
  const count = document.getElementById('matches-count');
  const empty = document.getElementById('empty-state');
  grid.innerHTML = '';
  if (!matches.length) {
    grid.classList.add('hidden'); empty.classList.remove('hidden');
    count.textContent='0 partidos'; return;
  }
  empty.classList.add('hidden'); grid.classList.remove('hidden');
  count.textContent=`${matches.length} partido${matches.length!==1?'s':''}`;
  matches.forEach((m,i) => grid.appendChild(buildCard(m,i)));
}

function buildCard(match, index) {
  const card = document.createElement('article');
  card.className = 'match-card';
  card.style.animationDelay = `${index*60}ms`;
  const st = getStatusLabel(match);
  const gl = match.group ? ` — Grupo ${match.group}` : '';
  card.innerHTML = `
    <div class="card-header">
      <span class="card-phase">${match.phase}${gl}</span>
      <span class="card-match-id">#${String(match.id).padStart(3,'0')}</span>
    </div>
    <div class="card-matchup">
      <div class="card-team"><span class="card-flag">${match.flagA??''}</span><span class="card-team-name">${match.teamA}</span></div>
      <div class="card-score-box"><span class="card-score">${match.scoreA??'–'}</span><span class="card-score-sep">:</span><span class="card-score">${match.scoreB??'–'}</span></div>
      <div class="card-team"><span class="card-flag">${match.flagB??''}</span><span class="card-team-name">${match.teamB}</span></div>
    </div>
    <div class="card-footer">
      <div class="card-info"><span class="card-info-icon">📅</span><span>${formatDate(match.date)} · ${match.time} hs</span></div>
      <div class="card-info"><span class="card-info-icon">🏟️</span><span>${match.stadium}, ${match.city}</span></div>
      <span class="card-status ${st.css}">${st.label}</span>
    </div>`;
  card.addEventListener('click', () => openDetailModal(match.id));
  return card;
}

function updateHeroStats(matches) {
  document.getElementById('stat-matches').textContent  = matches.length;
  document.getElementById('stat-groups').textContent   = new Set(matches.filter(m=>m.group).map(m=>m.group)).size || '–';
  document.getElementById('stat-stadiums').textContent = new Set(matches.map(m=>m.stadium)).size;
}

async function openDetailModal(id) {
  let match;
  try { match = await apiService.getMatchById(id); } catch(e) { alert('Error al cargar el detalle.'); return; }
  state.currentMatch = match;

  const gl = match.group ? `${match.phase} — Grupo ${match.group}` : match.phase;
  document.getElementById('modal-phase').textContent   = gl;
  document.getElementById('modal-flag-a').textContent  = match.flagA??'';
  document.getElementById('modal-team-a').textContent  = match.teamA;
  document.getElementById('modal-score-a').textContent = match.scoreA??'–';
  document.getElementById('modal-flag-b').textContent  = match.flagB??'';
  document.getElementById('modal-team-b').textContent  = match.teamB;
  document.getElementById('modal-score-b').textContent = match.scoreB??'–';
  document.getElementById('modal-date').textContent    = formatDate(match.date);
  document.getElementById('modal-time').textContent    = `${match.time} hs`;
  document.getElementById('modal-stadium').textContent = match.stadium;
  document.getElementById('modal-city').textContent    = match.city;
  document.getElementById('modal-capacity').textContent= `${formatCapacity(match.capacity)} personas`;
  document.getElementById('modal-host').textContent    = countryName(match.country);
  document.getElementById('modal-availability').innerHTML = getAvailabilityHTML(match.ticketsAvailable);

  const btn = document.getElementById('btn-abrir-compra');
  btn.disabled = match.ticketsAvailable === 'soldout';
  btn.textContent = match.ticketsAvailable==='soldout' ? '✗ Agotado' : '🎟️ Comprar Entrada';

  openModal('modal-overlay');
}

const FILAS_SECTOR  = { POPULAR:['A','B','C','D','E','F','G','H'], PLATEA:['A','B','C','D','E','F'], VIP:['A','B','C'] };
const PRECIOS_SECTOR= { VIP:800, PLATEA:400, POPULAR:150 };

function openCompraModal() {
  if (!state.currentMatch) return;

  if (!sessionStore.estaLogueado()) {
    closeModal('modal-overlay');
    state.pendingMatch = true;
    openModal('login-overlay');
    return;
  }

  closeModal('modal-overlay');

  ['f-sector','f-fila'].forEach(id => document.getElementById(id).value='');
  document.getElementById('f-asiento').value='';
  document.getElementById('f-fila').innerHTML='<option value="">Seleccionar sector primero</option>';
  document.querySelectorAll('.precio-item').forEach(el=>el.classList.remove('selected'));
  document.getElementById('compra-resumen').classList.add('hidden');
  const errG = document.getElementById('err-compra-global');
  errG.textContent=''; errG.classList.add('hidden');
  ['err-sector','err-fila','err-asiento'].forEach(id=>{document.getElementById(id).textContent='';});

  const m = state.currentMatch;
  document.getElementById('compra-partido-desc').textContent =
    `${m.teamA} vs ${m.teamB} · ${formatDate(m.date)} · ${m.stadium}`;

  openModal('compra-overlay');
}

function updateSectorUI(sector) {
  document.querySelectorAll('.precio-item').forEach(el =>
    el.classList.toggle('selected', el.dataset.sector === sector));
  const filaSelect = document.getElementById('f-fila');
  filaSelect.innerHTML = '<option value="">Seleccionar fila…</option>';
  (FILAS_SECTOR[sector]??[]).forEach(f => {
    const o = document.createElement('option'); o.value=o.textContent=f; filaSelect.appendChild(o);
  });
  updateResumen();
}

function updateResumen() {
  const sector  = document.getElementById('f-sector').value;
  const fila    = document.getElementById('f-fila').value;
  const asiento = document.getElementById('f-asiento').value.trim();
  const resumen = document.getElementById('compra-resumen');
  if (!sector) { resumen.classList.add('hidden'); return; }
  resumen.classList.remove('hidden');
  document.getElementById('res-sector').textContent    = sector;
  document.getElementById('res-ubicacion').textContent = fila&&asiento ? `Fila ${fila} · Asiento ${asiento}` : fila?`Fila ${fila}`:'–';
  document.getElementById('res-precio').textContent    = `USD ${PRECIOS_SECTOR[sector]??'–'}`;
}

async function confirmarCompra() {
  const sector  = document.getElementById('f-sector').value;
  const fila    = document.getElementById('f-fila').value;
  const asiento = document.getElementById('f-asiento').value.trim();
  let valid = true;
  if (!sector) { document.getElementById('err-sector').textContent='Seleccioná un sector.'; valid=false; }
  if (!fila)   { document.getElementById('err-fila').textContent='Seleccioná una fila.'; valid=false; }
  if (!asiento){ document.getElementById('err-asiento').textContent='Ingresá el asiento.'; valid=false; }
  if (!valid) return;

  const btn  = document.getElementById('btn-confirmar-compra');
  const errG = document.getElementById('err-compra-global');
  btn.disabled=true;
  document.getElementById('btn-confirmar-text').classList.add('hidden');
  document.getElementById('btn-confirmar-loading').classList.remove('hidden');
  errG.classList.add('hidden');

  try {
    const ticket = await apiService.comprarTicket({ partidoId: state.currentMatch.id, sector, fila, asiento });
    closeModal('compra-overlay');
    showTicketConfirmacion(ticket);
  } catch(e) {
    if (e.message.includes('sesión')) {

      sessionStore.limpiar();
      actualizarHeaderAuth();
      closeAllModals();
      state.pendingMatch = true;
      openModal('login-overlay');
    } else {
      errG.textContent = e.message;
      errG.classList.remove('hidden');
    }
  } finally {
    btn.disabled=false;
    document.getElementById('btn-confirmar-text').classList.remove('hidden');
    document.getElementById('btn-confirmar-loading').classList.add('hidden');
  }
}

function showTicketConfirmacion(ticket) {
  document.getElementById('td-partido').textContent   = ticket.partidoDesc;
  document.getElementById('td-fecha').textContent     = ticket.fecha;
  document.getElementById('td-estadio').textContent   = ticket.estadio;
  document.getElementById('td-nombre').textContent    = ticket.nombreComprador;
  document.getElementById('td-sector').textContent    = ticket.sector;
  document.getElementById('td-ubicacion').textContent = `Fila ${ticket.fila} · Asiento ${ticket.asiento}`;
  document.getElementById('td-precio').textContent    = `USD ${ticket.precio}`;
  document.getElementById('td-codigo').textContent    = ticket.codigoQR;
  document.getElementById('ticket-qr').textContent =
    `🎟 FIFA 2026 · ${ticket.codigoQR} · ${ticket.sector} F${ticket.fila}-A${ticket.asiento}`;
  openModal('ticket-overlay');
}

async function abrirMisTickets() {
  if (!sessionStore.estaLogueado()) { openModal('login-overlay'); return; }
  openModal('mis-tickets-overlay');
  const loading = document.getElementById('mis-tickets-loading');
  const lista   = document.getElementById('mis-tickets-lista');
  loading.classList.remove('hidden'); lista.innerHTML='';
  try {
    const tickets = await apiService.getMisTickets();
    loading.classList.add('hidden');
    if (!tickets.length) {
      lista.innerHTML='<p style="color:var(--text-muted);text-align:center;padding:1.5rem">No compraste tickets todavía.</p>'; return;
    }
    lista.innerHTML = tickets.map(t => `
      <div class="mis-ticket-item">
        <div class="mis-ticket-partido">${t.partidoDesc}</div>
        <div class="mis-ticket-info">
          <span>📅 ${t.fecha}</span><span>🏟️ ${t.estadio}</span>
          <span>🪑 ${t.sector} · Fila ${t.fila} · Asiento ${t.asiento}</span>
          <span>💵 USD ${t.precio}</span>
          <span>Estado: <strong style="color:var(--green)">${t.estado}</strong></span>
        </div>
        <div class="mis-ticket-codigo">QR: ${t.codigoQR}</div>
      </div>`).join('');
  } catch(e) {
    loading.classList.add('hidden');
    lista.innerHTML=`<p style="color:var(--red);text-align:center">${e.message}</p>`;
  }
}

function applyFilters() {
  const { phase, country, search } = state.filters;
  const q = search.toLowerCase().trim();
  state.filtered = state.allMatches.filter(m => {
    if (phase   && !m.phase.includes(phase)) return false;
    if (country && m.country !== country)    return false;
    if (q && ![m.teamA,m.teamB,m.stadium,m.city].join(' ').toLowerCase().includes(q)) return false;
    return true;
  });
  renderMatches(state.filtered);
}
function bindFilters() {
  document.getElementById('filter-phase').addEventListener('change',   e=>{state.filters.phase=e.target.value;applyFilters();});
  document.getElementById('filter-country').addEventListener('change', e=>{state.filters.country=e.target.value;applyFilters();});
  document.getElementById('filter-search').addEventListener('input',   e=>{state.filters.search=e.target.value;applyFilters();});
  document.getElementById('btn-clear-filters').addEventListener('click', ()=>{
    state.filters={phase:'',country:'',search:''};
    ['filter-phase','filter-country','filter-search'].forEach(id=>document.getElementById(id).value='');
    applyFilters();
  });
}

function openModal(id)  { document.getElementById(id).classList.remove('hidden'); document.body.style.overflow='hidden'; }
function closeModal(id) { document.getElementById(id).classList.add('hidden');    document.body.style.overflow=''; }
function closeAllModals() {
  ['modal-overlay','login-overlay','registro-overlay','compra-overlay','ticket-overlay','mis-tickets-overlay']
    .forEach(id => document.getElementById(id).classList.add('hidden'));
  document.body.style.overflow='';
}

async function loadMatches() {
  const loading=document.getElementById('loading');
  const error  =document.getElementById('error-state');
  loading.classList.remove('hidden');
  document.getElementById('matches-grid').classList.add('hidden');
  error.classList.add('hidden');
  try {
    const matches = await apiService.getMatches();
    state.allMatches = state.filtered = matches;
    loading.classList.add('hidden');
    renderMatches(matches);
    updateHeroStats(matches);
  } catch(err) {
    loading.classList.add('hidden');
    document.getElementById('error-msg').textContent=`Error: ${err.message}`;
    error.classList.remove('hidden');
  }
}

document.addEventListener('DOMContentLoaded', () => {

  actualizarHeaderAuth();

  ['modal-overlay','login-overlay','registro-overlay','compra-overlay','ticket-overlay','mis-tickets-overlay']
    .forEach(id => {
      const closeBtn = document.getElementById(id.replace('-overlay','-close'));
      closeBtn?.addEventListener('click', () => closeModal(id));
      document.getElementById(id).addEventListener('click', e => {
        if (e.target === e.currentTarget) closeModal(id);
      });
    });
  document.addEventListener('keydown', e => { if(e.key==='Escape') closeAllModals(); });

  document.getElementById('btn-login').addEventListener('click',   () => { resetAuthForm('login');   openModal('login-overlay');    });
  document.getElementById('btn-registro').addEventListener('click', () => { resetAuthForm('reg');     openModal('registro-overlay'); });
  document.getElementById('btn-logout').addEventListener('click',   logout);
  document.getElementById('btn-mis-tickets-header').addEventListener('click', abrirMisTickets);

  document.getElementById('btn-ir-registro').addEventListener('click', () => { closeModal('login-overlay');   resetAuthForm('reg');   openModal('registro-overlay'); });
  document.getElementById('btn-ir-login').addEventListener('click',    () => { closeModal('registro-overlay'); resetAuthForm('login'); openModal('login-overlay');    });

  document.getElementById('login-password').addEventListener('keydown',  e=>{ if(e.key==='Enter') submitLogin(); });
  document.getElementById('reg-confirm').addEventListener('keydown',     e=>{ if(e.key==='Enter') submitRegistro(); });
  document.getElementById('btn-submit-login').addEventListener('click',    submitLogin);
  document.getElementById('btn-submit-registro').addEventListener('click', submitRegistro);

  document.querySelectorAll('.toggle-pwd').forEach(btn => {
    btn.addEventListener('click', () => {
      const input = document.getElementById(btn.dataset.target);
      input.type  = input.type === 'password' ? 'text' : 'password';
      btn.textContent = input.type === 'password' ? '👁' : '🙈';
    });
  });

  document.getElementById('reg-password')?.addEventListener('input', e => {
    const val = e.target.value;
    let strength = '';
    if      (val.length === 0)                                          strength = '';
    else if (val.length < 6)                                            strength = 'pwd-weak';
    else if (val.length < 10 || !/[A-Z]/.test(val) || !/\d/.test(val)) strength = 'pwd-medium';
    else                                                                strength = 'pwd-strong';
    let bar = e.target.parentElement.nextElementSibling;
    if (!bar || !bar.classList.contains('pwd-strength')) {
      bar = document.createElement('div');
      bar.className = 'pwd-strength';
      e.target.parentElement.after(bar);
    }
    bar.className = `pwd-strength ${strength}`;
  });

  document.getElementById('btn-abrir-compra').addEventListener('click', openCompraModal);

  document.querySelectorAll('.precio-item').forEach(el =>
    el.addEventListener('click', () => {
      document.getElementById('f-sector').value = el.dataset.sector;
      updateSectorUI(el.dataset.sector);
    }));
  document.getElementById('f-sector').addEventListener('change', e => updateSectorUI(e.target.value));
  document.getElementById('f-fila').addEventListener('change',   updateResumen);
  document.getElementById('f-asiento').addEventListener('input', updateResumen);
  document.getElementById('btn-confirmar-compra').addEventListener('click', confirmarCompra);
  document.getElementById('btn-cancelar-compra').addEventListener('click',  () => closeModal('compra-overlay'));

  document.querySelectorAll('.nav-link').forEach(link => {
    link.addEventListener('click', e => {
      e.preventDefault();
      document.querySelectorAll('.nav-link').forEach(l=>l.classList.remove('active'));
      link.classList.add('active');
      if (link.dataset.page === 'mis-tickets') abrirMisTickets();
    });
  });

  bindFilters();
  loadMatches();
});