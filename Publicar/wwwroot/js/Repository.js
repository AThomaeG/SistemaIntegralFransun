async function Requests(method = '', url = '', data = null) {
	let headers = {
		'Content-Type': 'application/json'
	};
	const options = {
		method: method,
		mode: 'cors',
		cache: 'no-cache',
		credentials: 'same-origin',
		redirect: 'follow',
		referrer: 'no-referrer'
	};

	if (data) {
		options.body = JSON.stringify(data);

		if (typeof data.controller !== 'undefined') {
			let formData = new FormData();
			for (let key in data) {
				if (typeof data[key] !== 'undefined') {
					formData.append(key, data[key]);
				}
			}
			options.body = formData;
			headers = false;
		}
	}

	if (headers) {
		options.headers = headers;
	}

	let response, info;
	try {
		response = await fetch(url, options);
		info = await response.json();
	} catch (error) {
		info = {
			success: false,
			error: {
				title: 'Error',
				message: 'No se puedo obtener la información',
			}
		};
		if (response.status == 404) {
			info.error.message = 'Page '+response.statusText;
		}
		else if (response.status == 500) {
			info.error.message = 'Page ' + response.statusText;
		}
	}

	return info;
}

class Repository {

	constructor() {
		this.Url = `${window.location.protocol}//${window.location.host}/api/`;
			
		this._login = null;
		this._acciones = null;
		this._inicio = null;
		this._permisos = null;
		this._permisosCategorias = null;
		this._sistema = null;
		this._roles = null;
		this._usuarios = null;
		this._cotizaciones = null;
		this._refaccionesserv = null;
		this._requerimientos = null;
		this._items = null;
		this._pedidos = null;
		this._reposicionab = null;
		this._campanias = null;
		this._almxsucursal = null;
		this._clasificacioninventario = null;
	}

	get Login() {
		if (!this._login) {
			this._login = new LoginController(this.Url);
		}

		return this._login;
	}

	get Acciones() {
		if (!this._acciones) {
			this._acciones = new AccionesController(this.Url);
		}

		return this._acciones;
	}

	get Inicio() {
		if (!this._inicio) {
			this._inicio = new InicioController(this.Url);
		}

		return this._inicio;
	}

	get Permisos() {
		if (!this._permisos) {
			this._permisos = new PermisosController(this.Url);
		}

		return this._permisos;
	}

	get PermisosCategorias() {
		if (!this._permisosCategorias) {
			this._permisosCategorias = new PermisosCategoriasController(this.Url);
		}

		return this._permisosCategorias;
	}

	get Sistema() {
		if (!this._sistema) {
			this._sistema = new SistemaController(this.Url);
		}

		return this._sistema;
	}

	get Roles() {
		if (!this._roles) {
			this._roles = new RolesController(this.Url);
		}

		return this._roles;
	}

	get Usuarios() {
		if (!this._usuarios) {
			this._usuarios = new UsuariosController(this.Url);
		}

		return this._usuarios;
	}

	get Cotizaciones() {
		if (!this._cotizaciones) {
			this._cotizaciones = new CotizacionesController(this.Url);
		}

		return this._cotizaciones;
	}

	get RefaccionesServ() {
		if (!this._refaccionesserv) {
			this._refaccionesserv = new RefaccionesServController(this.Url);
		}

		return this._refaccionesserv;
	}

	get Requerimientos() {
		if (!this._requerimientos) {
			this._requerimientos = new RequerimientosController(this.Url);
		}

		return this._requerimientos;
	}

	get Items() {
		this._items = new UtilsController(this.Url);

		return this._items;
	}

	get Pedidos() {
		if (!this._pedidos) {
			this._pedidos = new PedidosController(this.Url);
		}

		return this._pedidos;
	}

	get ReposicionAB() {
		if (!this._reposicionab) {
			this._reposicionab = new ReposicionABController(this.Url);
		}

		return this._reposicionab;
	}

	get Campanias() {
		if (!this._campanias) {
			this._campanias = new CampaniasController(this.Url);
		}

		return this._campanias;
	}

	get AlmxSucursal() {
		if (!this._almxsucursal) {
			this._almxsucursal = new AlmxSucursalController(this.Url);
		}

		return this._almxsucursal;
	}

	get ClasificacionInventario() {
		if (!this._clasificacioninventario) {
			this._clasificacioninventario = new ClasificacionInventarioController(this.Url);
		}

		return this._clasificacioninventario;
	}
}

class LoginController {
	constructor(url = '') {
		this.Url = url + 'Login';
	}

	Login(request) {
		return Requests('POST', this.Url + "/Login", request);
	}

	Logout() {
		return Requests('GET', this.Url + "/Logout");
	}
}

class AccionesController {
	constructor(url = '') {
		this.Url = url + 'Acciones';
	}

	GetAcciones() {
		return Requests('GET', this.Url + "/GetAcciones");
	}

	SaveAccion(request) {
		return Requests('POST', this.Url + "/SaveAccion", request);
	}
}

class InicioController {
	constructor(url = '') {
		this.Url = url + 'Inicio';
	}

	GetInicios() {
		return Requests('GET', this.Url + "/GetInicios");
	}

	SaveInicio(request) {
		return Requests('POST', this.Url + "/SaveInicio", request);
	}
}

class PermisosController {
	constructor(url = '') {
		this.Url = url + 'Permisos';
	}

	GetPermisos() {
		return Requests('GET', this.Url + "/GetPermisos");
	}

	SavePermiso(request) {
		return Requests('POST', this.Url + "/SavePermiso", request);
	}
}

class PermisosCategoriasController {
	constructor(url = '') {
		this.Url = url + 'PermisosCategorias';
	}

	GetPermisosCategorias() {
		return Requests('GET', this.Url + "/GetPermisosCategorias");
	}

	SavePermisoCategoria(request) {
		return Requests('POST', this.Url + "/SavePermisoCategoria", request);
	}
}

class SistemaController {
	constructor(url = '') {
		this.Url = url + 'Sistema';
	}

	GetSistema() {
		return Requests('GET', this.Url + "/GetSistema");
	}

	SaveSistema(request) {
		return Requests('POST', this.Url + "/SaveSistema", request);
	}
}

class RolesController {
	constructor(url = '') {
		this.Url = url + 'Roles';
	}

	GetRoles() {
		return Requests('GET', this.Url + "/GetRoles");
	}

	GetRol(Id) {
		return Requests('POST', this.Url + "/GetRol", Id);
	}

	GetRolesPermisosAcciones(Id) {
		return Requests('POST', this.Url + "/GetRolesPermisosAcciones", Id);
	}

	SaveRol(request) {
		return Requests('POST', this.Url + "/SaveRol", request);
	}

	DeleteRol(request) {
		return Requests('POST', this.Url + "/DeleteRol", request);
	}

	GetCategoriasYPermisos() {
		return Requests('GET', this.Url + "/GetCategoriasYPermisos");
	}
}

class UsuariosController {
	constructor(url = '') {
		this.Url = url + 'Usuarios';
	}

	GetUsuarios() {
		return Requests('GET', this.Url + "/GetUsuarios");
	}

	GetUsuario(Id) {
		return Requests('POST', this.Url + "/GetUsuario", Id);
	}

	GetNuevosUsuarios() {
		return Requests('GET', this.Url + "/GetNuevosUsuarios");
	}

	GetRolesDisponibles(Id) {
		return Requests('POST', this.Url + "/GetRolesDisponibles", Id);
	}

	SaveUsuario(request) {
		return Requests('POST', this.Url + "/SaveUsuario", request);
	}

	SaveRolUsuario(request) {
		return Requests('POST', this.Url + "/SaveRolUsuario", request);
	}
}

class CotizacionesController {
	constructor(url = '') {
		this.Url = url + 'Cotizaciones';
	}

	GetServicios(request) {
		return Requests('POST', this.Url + "/GetServicios", request);
	}

	SetEstatus(request) {
		return Requests('POST', this.Url + "/SetEstatus", request);
	}
}

class RefaccionesServController {
	constructor(url = '') {
		this.Url = url + 'RefaccionesServ';
	}

	GetServicios(request) {
		return Requests('POST', this.Url + "/GetServicios", request);
	}

	SetEstatus(request) {
		return Requests('POST', this.Url + "/SetEstatus", request);
	}
}

class RequerimientosController {
	constructor(url = '') {
		this.Url = url + 'Requerimientos';
	}

	GetRequerimientos(request) {
		return Requests('POST', this.Url + "/GetRequerimientos", request);
	}
}

class PedidosController {
	constructor(url = '') {
		this.Url = url + 'Pedidos';
	}

	GetPedidos(request) {
		return Requests('POST', this.Url + "/GetPedidos", request);
	}

	GenerarPedidosAutomaticos(request) {
		return Requests('POST', this.Url + "/GenerarPedidosAutomaticos", request);
	}

	GetReportePedido(request) {
		return Requests('POST', this.Url + "/GetReportePedido", request);
	}

	Getreportedepedidos(request) {
		return Requests('POST', this.Url + "/Getreportedepedidos");
	}
}

class ReposicionABController {
	constructor(url = '') {
		this.Url = url + 'ReposicionAB';
	}

	GetReposicionAB(request) {
		return Requests('POST', this.Url + "/GetReposicionAB", request);
	}

	ActCalculoAB(request) {
		return Requests('POST', this.Url + "/ActCalculoAB", request);
	}

	UpdatePorPedir(request) {
		return Requests('POST', this.Url + "/UpdatePorPedir", request);
	}

	ReporteDisponible(request) {
		return Requests('POST', this.Url + "/ReporteDisponible", request);
	}
}

class CampaniasController {
	constructor(url = '') {
		this.Url = url + 'Campanias';
	}

	GetCampanias(request) {
		return Requests('POST', this.Url + "/GetCampanias", request);
	}

	SetEstatus(request) {
		return Requests('POST', this.Url + "/SetEstatus", request);
	}
}

class AlmxSucursalController {
	constructor(url = '') {
		this.Url = url + 'AlmxSucursal';
	}

	GetAlmxSucursal(request) {
		return Requests('POST', this.Url + "/GetAlmxSucursal", request);
	}

	SetEstatus(request) {
		return Requests('POST', this.Url + "/SetEstatus", request);
	}
}

class ClasificacionInventarioController {
	constructor(url = '') {
		this.Url = url + 'ClasificacionInventario';
	}

	GetClasificacionInventario(request) {
		return Requests('POST', this.Url + "/GetClasificacionInventario", request);
	}

	Save(request) {
		let controller = request.controller;

		return Requests('POST', this.Url + "/Save", request);
	}

	SetEstatus(request) {
		return Requests('POST', this.Url + "/SetEstatus", request);
	}
}

class UtilsController {
	constructor(url = '') {
		this.Url = url;
	}

	GetSearchItems(request) {
		let controller = request.controller;
		
		return Requests('POST', this.Url + controller + "/GetSearchItems", request);
	}

	Save(request) {
		let controller = request.controller;

		return Requests('POST', this.Url + controller + "/Save", request);
	}

	Delete(request) {
		let controller = request.controller;

		return Requests('POST', this.Url + controller + "/Delete", request);
	}

	Accept(request) {
		let controller = request.controller;

		return Requests('POST', this.Url + controller + "/Accept", request);
	}

	PDF(request) {
		let controller = request.controller;

		return Requests('POST', this.Url + controller + "/PDF", request);
	}
}