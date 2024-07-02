using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace GF.NombreDelProyecto.Data.Repositories
{
    using GF.NombreDelProyecto.Data.Models.Actividades;
    using GF.NombreDelProyecto.Data.Models.Clientes;
    using GF.NombreDelProyecto.Data.Models.Proveedores;
    using GF.NombreDelProyecto.Data.Models.Cotizaciones;
    using GF.NombreDelProyecto.Data.Models.Refacciones;
    using GF.NombreDelProyecto.Data.Models.Inventario;
    using GF.NombreDelProyecto.Data.Models.ReposicionAB;
    using GF.NombreDelProyecto.Data.Models.Requerimientos;
    using GF.NombreDelProyecto.Data.Models.RefaccionesReq;
    using GF.NombreDelProyecto.Data.Models.Pedidos;
    using GF.NombreDelProyecto.Data.Models.RefaccionesPed;
    using GF.NombreDelProyecto.Data.Models.RefaccionesServ;
    using GF.NombreDelProyecto.Data.Models.ActividadesRefaccionesServ;
    using GF.NombreDelProyecto.Data.Models.TipoServs;
    using GF.NombreDelProyecto.Data.Models.Unidades;
    using GF.NombreDelProyecto.Data.Models.Campanias;
    using GF.NombreDelProyecto.Data.Models.CampaniasRefacciones;
    using GF.NombreDelProyecto.Data.Models.AlmxSucursal;
    using GF.NombreDelProyecto.Data.Models.ClasificacionInventario;


    public class DapperContext : IDisposable
    {

        // Métodos privados
        private SqlConnection GetConnection()
        {
            var connection = new SqlConnection(_connectionString);

            if (connection.State != System.Data.ConnectionState.Open)
            {
                connection.Open();
            }

            return connection;
        }

        // Propiedades
        private readonly string _connectionString;
        private SqlConnection _connection;
        public SqlConnection Connection
        {
            get { return _connection ??= GetConnection(); }
        }

        // Login
        private LoginRepository _login;
        public LoginRepository Login
        {
            get { return _login ??= new LoginRepository(Connection); }
        }

        // Acciones
        private AccionesRepository _acciones;
        public AccionesRepository Acciones
        {
            get { return _acciones ??= new AccionesRepository(Connection); }
        }

        // Inicios
        private InicioRepository _inicios;
        public InicioRepository Inicios
        {
            get { return _inicios ??= new InicioRepository(Connection); }
        }

        // Permisos
        private PermisosRepository _permisos;
        public PermisosRepository Permisos
        {
            get { return _permisos ??= new PermisosRepository(Connection); }
        }

        // Cotizaciones
        private Cotizaciones _cotizaciones;
        public Cotizaciones Cotizaciones
        {
            get { return _cotizaciones ??= new Cotizaciones(Connection); }
        }

        // RefaccionesServ
        private RefaccionesServ _refaccionesServ;
        public RefaccionesServ RefaccionesServ
        {
            get { return _refaccionesServ ??= new RefaccionesServ(Connection); }
        }

        // ActividadesRefaccionesServ
        private ActividadesRefaccionesServ _ActividadesrefaccionesServ;
        public ActividadesRefaccionesServ ActividadesRefaccionesServ
        {
            get { return _ActividadesrefaccionesServ ??= new ActividadesRefaccionesServ(Connection); }
        }

        // CampaniasRefacciones
        private CampaniasRefacciones _CampaniasRefacciones;
        public CampaniasRefacciones CampaniasRefacciones
        {
            get { return _CampaniasRefacciones ??= new CampaniasRefacciones(Connection); }
        }

        // Requerimientos
        private Requerimientos _requerimientos;
        public Requerimientos Requerimientos
        {
            get { return _requerimientos ??= new Requerimientos(Connection); }
        }

        // RefaccionesReq
        private RefaccionesReq _refaccionesReq;
        public RefaccionesReq RefaccionesReq
        {
            get { return _refaccionesReq ??= new RefaccionesReq(Connection); }
        }

        private RefaccionesPed _refaccionesPed;
        public RefaccionesPed RefaccionesPed
        {
            get { return _refaccionesPed ??= new RefaccionesPed(Connection); }
        }



        //  Pedidos
        private Pedidos _pedidos;
        public Pedidos Pedidos
        {
            get { return _pedidos ??= new Pedidos(Connection); }
        }
     

        // Clientes
        private Clientes _clientes;
        public Clientes Clientes
        {
            get { return _clientes ??= new Clientes(Connection); }
        }

        // Proveedores
        private Proveedores _proveedores;
        public Proveedores Proveedores
        {
            get { return _proveedores ??= new Proveedores(Connection); }
        }

        // Unidades
        private Unidades _unidades;
        public Unidades Unidades
        {
            get { return _unidades ??= new Unidades(Connection); }
        }

        // Actividades
        private Actividades _actividades;
        public Actividades Actividades
        {
            get { return _actividades ??= new Actividades(Connection); }
        }

        // Refacciones
        private Refacciones _refacciones;
        public Refacciones Refacciones
        {
            get { return _refacciones ??= new Refacciones(Connection); }
        }

        // Inventario
        private Inventario _inventario;
        public Inventario Inventario
        {
            get { return _inventario ??= new Inventario(Connection); }
        }

        // ReposicionAB
        private ReposicionAB _reposicionAB;
        public ReposicionAB ReposicionAB
        {
            get { return _reposicionAB ??= new ReposicionAB(Connection); }
        }

        // TipoServs 
        private TipoServs _tiposServs;
        public TipoServs TipoServs
        {
            get { return _tiposServs ??= new TipoServs(Connection); }
        }

        // Permisos categorias
        private PermisosCategoriasRepository _permisosCategorias;
        public PermisosCategoriasRepository PermisosCategorias
        {
            get { return _permisosCategorias ??= new PermisosCategoriasRepository(Connection); }
        }

        // Sistema
        private SistemaRepository _sistema;
        public SistemaRepository Sistema
        {
            get { return _sistema ??= new SistemaRepository(Connection); }
        }

        // Roles
        private RolesRepository _roles;
        public RolesRepository Roles
        {
            get { return _roles ??= new RolesRepository(Connection); }
        }

        // Usuarios
        private UsuariosRepository _usuarios;
        public UsuariosRepository Usuarios
        {
            get { return _usuarios ??= new UsuariosRepository(Connection); }
        }

        // Campanias
        private Campanias _campanias;
        public Campanias Campanias
        {
            get { return _campanias ??= new Campanias(Connection); }
        }

        // AlmxSucursal
        private AlmxSucursal _almxsucursal;
        public AlmxSucursal AlmxSucursal
        {
            get { return _almxsucursal ??= new AlmxSucursal(Connection); }
        }

        // ClasificacionInventario
        private ClasificacionInventario _clasificacioninventario;
        public ClasificacionInventario ClasificacionInventario
        {
            get { return _clasificacioninventario ??= new ClasificacionInventario(Connection); }
        }

        // Constructor
        public DapperContext(IConfiguration options)
        {
            _connectionString = options.GetConnectionString("ContextConnection");
        }

        // Métodos públicos
        public void Dispose()
        {
            Connection?.Dispose();
        }

    }
}
