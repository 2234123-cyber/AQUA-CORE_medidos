using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AQUA_CORE.Models;

public partial class DbA8c8a1Aquan6Context : DbContext
{
    public DbA8c8a1Aquan6Context()
    {
    }

    public DbA8c8a1Aquan6Context(DbContextOptions<DbA8c8a1Aquan6Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Acceso> Accesos { get; set; }

    public virtual DbSet<Acusecancelacionf> Acusecancelacionfs { get; set; }

    public virtual DbSet<Acusecancelacionp> Acusecancelacionps { get; set; }

    public virtual DbSet<Algoritmos> Algoritmos {  get; set; }

    public virtual DbSet<Articulo> Articulos { get; set; }

    public virtual DbSet<Bancousuario> Bancousuarios { get; set; }

    public virtual DbSet<CBanco> CBancos { get; set; }

    public virtual DbSet<CBrigadum> CBrigada { get; set; }

    public virtual DbSet<CCalle> CCalles { get; set; }

    public virtual DbSet<CClasificacion> CClasificacions { get; set; }

    public virtual DbSet<CClaveprodstcc> CClaveprodstccs { get; set; }

    public virtual DbSet<CClaveproductoservicio> CClaveproductoservicios { get; set; }

    public virtual DbSet<CClavetipocarga> CClavetipocargas { get; set; }

    public virtual DbSet<CClaveunidad> CClaveunidads { get; set; }

    public virtual DbSet<CClaveunidadpeso> CClaveunidadpesos { get; set; }

    public virtual DbSet<CCodigotransporteaereo> CCodigotransporteaereos { get; set; }

    public virtual DbSet<CColonium> CColonia { get; set; }

    public virtual DbSet<CConfigautotransporte> CConfigautotransportes { get; set; }

    public virtual DbSet<CConfigmaritima> CConfigmaritimas { get; set; }

    public virtual DbSet<CContenedor> CContenedors { get; set; }

    public virtual DbSet<CContenedormaritimo> CContenedormaritimos { get; set; }

    public virtual DbSet<CCvetransporte> CCvetransportes { get; set; }

    public virtual DbSet<CDerechosdepaso> CDerechosdepasos { get; set; }

    public virtual DbSet<CDiametro> CDiametros { get; set; }

    public virtual DbSet<CEstacione> CEstaciones { get; set; }

    public virtual DbSet<CEstado> CEstados { get; set; }

    public virtual DbSet<CEstadopredio> CEstadopredios { get; set; }

    public virtual DbSet<CFormapago> CFormapagos { get; set; }

    public virtual DbSet<CFuente> CFuentes { get; set; }

    public virtual DbSet<CGiro> CGiros { get; set; }

    public virtual DbSet<CGrupo> CGrupos { get; set; }

    public virtual DbSet<CImpuesto> CImpuestos { get; set; }

    public virtual DbSet<CLecturista> CLecturistas { get; set; }

    public virtual DbSet<CLocalidad> CLocalidads { get; set; }

    public virtual DbSet<CMarcasmedidor> CMarcasmedidors { get; set; }

    public virtual DbSet<CMaterialpeligroso> CMaterialpeligrosos { get; set; }

    public virtual DbSet<CMese> CMeses { get; set; }

    public virtual DbSet<CMetodopago> CMetodopagos { get; set; }

    public virtual DbSet<CMonedum> CMoneda { get; set; }

    public virtual DbSet<CMunicipio> CMunicipios { get; set; }

    public virtual DbSet<CNumautorizacionnaviero> CNumautorizacionnavieros { get; set; }

    public virtual DbSet<COrigenrecurso> COrigenrecursos { get; set; }

    public virtual DbSet<CPaise> CPaises { get; set; }

    public virtual DbSet<CPeriocidadpago> CPeriocidadpagos { get; set; }

    public virtual DbSet<CRegimenfiscal> CRegimenfiscals { get; set; }

    public virtual DbSet<CRiesgopuesto> CRiesgopuestos { get; set; }

    public virtual DbSet<CSubtiporem> CSubtiporems { get; set; }

    public virtual DbSet<CTipoUsuario> CTipoUsuarios { get; set; }

    public virtual DbSet<CTipocadenapago> CTipocadenapagos { get; set; }

    public virtual DbSet<CTipocarro> CTipocarros { get; set; }

    public virtual DbSet<CTipocomprobante> CTipocomprobantes { get; set; }

    public virtual DbSet<CTipocontrato> CTipocontratos { get; set; }

    public virtual DbSet<CTipodeservicio> CTipodeservicios { get; set; }

    public virtual DbSet<CTipoembalaje> CTipoembalajes { get; set; }

    public virtual DbSet<CTipoestacion> CTipoestacions { get; set; }

    public virtual DbSet<CTipoetiquetum> CTipoetiqueta { get; set; }

    public virtual DbSet<CTipoiva> CTipoivas { get; set; }

    public virtual DbSet<CTipojornadum> CTipojornada { get; set; }

    public virtual DbSet<CTiponomina> CTiponominas { get; set; }

    public virtual DbSet<CTipopercepcion> CTipopercepcions { get; set; }

    public virtual DbSet<CTipopermiso> CTipopermisos { get; set; }

    public virtual DbSet<CTiporegiman> CTiporegimen { get; set; }

    public virtual DbSet<CTiporelacion> CTiporelacions { get; set; }

    public virtual DbSet<CUbMedidor> CUbMedidors { get; set; }

    public virtual DbSet<CUsocfdi> CUsocfdis { get; set; }

    public virtual DbSet<Caracteristica> Caracteristicas { get; set; }

    public virtual DbSet<Cierreme> Cierremes { get; set; }

    public virtual DbSet<Configuracione> Configuraciones { get; set; }

    public virtual DbSet<Datosfiscale> Datosfiscales { get; set; }

    public virtual DbSet<Estadosusuario> Estadosusuarios { get; set; }

    public virtual DbSet<Modulo> Modulos { get; set; }

    public virtual DbSet<Operacione> Operaciones { get; set; }

    public virtual DbSet<Ordenestrabajo> Ordenestrabajos { get; set; }

    public virtual DbSet<Permisosadetalle> Permisosadetalles { get; set; }

    public virtual DbSet<Recibodesglozado> Recibodesglozados { get; set; }

    public virtual DbSet<Reciboesclavo> Reciboesclavos { get; set; }

    public virtual DbSet<Reciboestadistica> Reciboestadisticas { get; set; }

    public virtual DbSet<Recibomaestro> Recibomaestros { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Rolesvspermiso> Rolesvspermisos { get; set; }

    public virtual DbSet<Submenuoperacione> Submenuoperaciones { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Userrole> Userroles { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<Usuarioaudiencium> Usuarioaudiencia { get; set; }

    public virtual DbSet<Usuariocontrato> Usuariocontratos { get; set; }

    public virtual DbSet<Usuariomedidor> Usuariomedidors { get; set; }

    public virtual DbSet<Usuariomedidorcambio> Usuariomedidorcambios { get; set; }

    public virtual DbSet<Usuariomovcuentum> Usuariomovcuenta { get; set; }

    public virtual DbSet<Usuariopredio> Usuariopredios { get; set; }

    public virtual DbSet<Usuariossistema> Usuariossistemas { get; set; }

    public virtual DbSet<Vium> Via { get; set; }

    public virtual DbSet<Empresa> Empresa { get; set; }

    public virtual DbSet<CConceptos> CConceptos { get; set; }
    public virtual DbSet<CRubros> CRubros { get; set; }
    public virtual DbSet<CTipoConcepto> CTipoConcepto { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        //#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        //        => optionsBuilder.UseMySql("server=mysql8002.site4now.net;port=3306;database=db_a8c8a1_aquan6;uid=a8c8a1_aquan6;password=Villar01", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.29-mysql"));
        if (!optionsBuilder.IsConfigured)
        {
            // Configurar la cadena de conexión aquí si no lo has hecho
            optionsBuilder.UseMySql("cadena_de_conexion_a_tu_base_de_datos_mysql",
                ServerVersion.AutoDetect("cadena_de_conexion_a_tu_base_de_datos_mysql"))
                .UseLoggerFactory(MyLoggerFactory) // Habilitar el registro de consultas SQL
                .EnableSensitiveDataLogging(); // Habilitar el registro de datos sensibles (opcional)
        }
    }


    public static readonly ILoggerFactory MyLoggerFactory = LoggerFactory.Create(builder =>
    {
        builder.AddConsole();
    });


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Empresa>().HasKey(e => e.Cod_Empresa);
        
        modelBuilder
            .UseCollation("utf8_unicode_ci")
            .HasCharSet("utf8mb3");

        modelBuilder.Entity<Acceso>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("accesos");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Acceso1)
                .HasColumnType("bit(1)")
                .HasColumnName("acceso");
            entity.Property(e => e.Opcionmenu)
                .HasMaxLength(100)
                .HasColumnName("opcionmenu")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Username)
                .HasMaxLength(30)
                .HasColumnName("username")
                .UseCollation("utf8_general_ci");
        });

        modelBuilder.Entity<Acusecancelacionf>(entity =>
        {
            entity.HasKey(e => e.Idacuse).HasName("PRIMARY");

            entity.ToTable("acusecancelacionf");

            entity.Property(e => e.Idacuse).HasColumnName("IDAcuse");
            entity.Property(e => e.Acuse)
                .HasMaxLength(5000)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.Idfactura).HasColumnName("IDFactura");
        });

        modelBuilder.Entity<Acusecancelacionp>(entity =>
        {
            entity.HasKey(e => e.Idacuse).HasName("PRIMARY");

            entity.ToTable("acusecancelacionp");

            entity.Property(e => e.Idacuse).HasColumnName("IDAcuse");
            entity.Property(e => e.Acuse)
                .HasMaxLength(5000)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.Idfactura).HasColumnName("IDFactura");
        });

        modelBuilder.Entity<Articulo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("articulo");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Articulodelsistema)
                .HasColumnType("bit(1)")
                .HasColumnName("articulodelsistema");
            entity.Property(e => e.Clave).HasMaxLength(3);
            entity.Property(e => e.Descripcion).HasMaxLength(200);
            entity.Property(e => e.IdClaveservicio).HasColumnName("id_claveservicio");
            entity.Property(e => e.IdFamilia).HasColumnName("id_familia");
            entity.Property(e => e.IdRubro).HasColumnName("id_rubro");
            entity.Property(e => e.IdTipoiva).HasColumnName("id_tipoiva");
            entity.Property(e => e.IdUnidad).HasColumnName("id_unidad");
            entity.Property(e => e.Precio)
                .HasPrecision(15, 2)
                .HasColumnName("precio");
        });

        modelBuilder.Entity<Bancousuario>(entity =>
        {
            entity.HasKey(e => e.IdbancoUsuario).HasName("PRIMARY");

            entity.ToTable("bancousuario");

            entity.Property(e => e.IdbancoUsuario).HasColumnName("IDBancoUsuario");
            entity.Property(e => e.CuentaBanco).HasMaxLength(20);
            entity.Property(e => e.Idbanco).HasColumnName("IDBanco");
            entity.Property(e => e.Idmoneda).HasColumnName("IDMoneda");
            entity.Property(e => e.Idusuario).HasColumnName("IDUsuario");
        });

        modelBuilder.Entity<CBanco>(entity =>
        {
            entity.HasKey(e => e.Idbanco).HasName("PRIMARY");

            entity.ToTable("c_banco");

            entity.Property(e => e.Idbanco).HasColumnName("IDBanco");
            entity.Property(e => e.ClaveBanco)
                .HasMaxLength(3)
                .IsFixedLength();
            entity.Property(e => e.Nombre)
                .HasMaxLength(30)
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(200)
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Rfc)
                .HasMaxLength(13)
                .HasColumnName("RFC")
                .UseCollation("utf8_general_ci");
        });

        modelBuilder.Entity<CBrigadum>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("c_brigada");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nombre)
                .HasMaxLength(250)
                .HasColumnName("NOMBRE")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Telefono)
                .HasMaxLength(12)
                .HasColumnName("TELEFONO")
                .UseCollation("utf8_general_ci");
        });

        modelBuilder.Entity<CCalle>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("c_calles");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdCalle)
                .HasMaxLength(5)
                .HasColumnName("ID_CALLE");
            entity.Property(e => e.NUsuarios).HasColumnName("n_usuarios");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .UseCollation("utf8_general_ci");
        });

        modelBuilder.Entity<CClasificacion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("c_clasificacion");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .UseCollation("utf8_general_ci");
        });

        modelBuilder.Entity<CClaveprodstcc>(entity =>
        {
            entity.HasKey(e => e.IdclaveStcc).HasName("PRIMARY");

            entity.ToTable("c_claveprodstcc");

            entity.Property(e => e.IdclaveStcc).HasColumnName("IDClaveSTCC");
            entity.Property(e => e.Clave)
                .HasMaxLength(6)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Ffvigencia).HasColumnName("FFVigencia");
            entity.Property(e => e.Fivigencia).HasColumnName("FIVigencia");
        });

        modelBuilder.Entity<CClaveproductoservicio>(entity =>
        {
            entity.HasKey(e => e.IdprodServ).HasName("PRIMARY");

            entity.ToTable("c_claveproductoservicio");

            entity.Property(e => e.IdprodServ).HasColumnName("IDProdServ");
            entity.Property(e => e.ClaveProdServ)
                .HasMaxLength(10)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
        });

        modelBuilder.Entity<CClavetipocarga>(entity =>
        {
            entity.HasKey(e => e.IdtipoCarga).HasName("PRIMARY");

            entity.ToTable("c_clavetipocarga");

            entity.Property(e => e.IdtipoCarga).HasColumnName("IDTipoCarga");
            entity.Property(e => e.Clave)
                .HasMaxLength(10)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Ffvigencia).HasColumnName("FFVigencia");
            entity.Property(e => e.Fivigencia).HasColumnName("FIVigencia");
        });

        modelBuilder.Entity<CClaveunidad>(entity =>
        {
            entity.HasKey(e => e.IdclaveUnidad).HasName("PRIMARY");

            entity.ToTable("c_claveunidad");

            entity.Property(e => e.IdclaveUnidad).HasColumnName("IDClaveUnidad");
            entity.Property(e => e.ClaveUnidad)
                .HasMaxLength(5)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Nombre)
                .HasMaxLength(150)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
        });

        modelBuilder.Entity<CClaveunidadpeso>(entity =>
        {
            entity.HasKey(e => e.Idpeso).HasName("PRIMARY");

            entity.ToTable("c_claveunidadpeso");

            entity.Property(e => e.Idpeso).HasColumnName("IDPeso");
            entity.Property(e => e.Bandera)
                .HasMaxLength(30)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.ClaveUnidad)
                .HasMaxLength(50)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(700)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Ffvigencia).HasColumnName("FFVigencia");
            entity.Property(e => e.Fivigencia).HasColumnName("FIVigencia");
            entity.Property(e => e.Nombre)
                .HasMaxLength(600)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Nota)
                .HasMaxLength(300)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Simbolo)
                .HasMaxLength(30)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
        });

        modelBuilder.Entity<CCodigotransporteaereo>(entity =>
        {
            entity.HasKey(e => e.IdtransAereo).HasName("PRIMARY");

            entity.ToTable("c_codigotransporteaereo");

            entity.Property(e => e.IdtransAereo).HasColumnName("IDTransAereo");
            entity.Property(e => e.Aerolinea)
                .HasMaxLength(100)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Clave)
                .HasMaxLength(20)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Designador)
                .HasMaxLength(100)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Ffvigencia).HasColumnName("FFVigencia");
            entity.Property(e => e.Fivigencia).HasColumnName("FIVigencia");
            entity.Property(e => e.Nacionalidad)
                .HasMaxLength(100)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
        });

        modelBuilder.Entity<CColonium>(entity =>
        {
            entity.HasKey(e => e.Idcolonia).HasName("PRIMARY");

            entity.ToTable("c_colonia");

            entity.Property(e => e.Idcolonia).HasColumnName("IDColonia");
            entity.Property(e => e.CCodigoPostal)
                .HasMaxLength(50)
                .HasColumnName("C_CodigoPostal")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.CColonia)
                .HasMaxLength(50)
                .HasColumnName("C_Colonia")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.NomAsentamiento)
                .HasMaxLength(100)
                .UseCollation("utf8_general_ci");
        });

        modelBuilder.Entity<CConfigautotransporte>(entity =>
        {
            entity.HasKey(e => e.IdconfAutoT).HasName("PRIMARY");

            entity.ToTable("c_configautotransporte");

            entity.Property(e => e.IdconfAutoT).HasColumnName("IDConfAutoT");
            entity.Property(e => e.ClaveNom)
                .HasMaxLength(15)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(250)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.FechaFin).HasColumnName("Fecha_Fin");
            entity.Property(e => e.FechaIn).HasColumnName("Fecha_In");
            entity.Property(e => e.NoEjes)
                .HasMaxLength(10)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.NoLlantas)
                .HasMaxLength(100)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
        });

        modelBuilder.Entity<CConfigmaritima>(entity =>
        {
            entity.HasKey(e => e.Idcmaritima).HasName("PRIMARY");

            entity.ToTable("c_configmaritima");

            entity.Property(e => e.Idcmaritima).HasColumnName("IDCMaritima");
            entity.Property(e => e.Clave)
                .HasMaxLength(10)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Ffvigencia).HasColumnName("FFVigencia");
            entity.Property(e => e.Fivigencia).HasColumnName("FIVigencia");
        });

        modelBuilder.Entity<CContenedor>(entity =>
        {
            entity.HasKey(e => e.Idcontenedor).HasName("PRIMARY");

            entity.ToTable("c_contenedor");

            entity.Property(e => e.Idcontenedor).HasColumnName("IDContenedor");
            entity.Property(e => e.CCodigoPostal).HasColumnName("C_CodigoPostal");
            entity.Property(e => e.CColonia)
                .HasMaxLength(100)
                .HasColumnName("C_Colonia")
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Ffvigencia).HasColumnName("FFVigencia");
            entity.Property(e => e.Fivigencia).HasColumnName("FIVigencia");
            entity.Property(e => e.NomAsentamiento)
                .HasMaxLength(200)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
        });

        modelBuilder.Entity<CContenedormaritimo>(entity =>
        {
            entity.HasKey(e => e.Idcmaritimo).HasName("PRIMARY");

            entity.ToTable("c_contenedormaritimo");

            entity.Property(e => e.Idcmaritimo).HasColumnName("IDCMaritimo");
            entity.Property(e => e.ClaveContenedor)
                .HasMaxLength(20)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Ffvigencia).HasColumnName("FFVigencia");
            entity.Property(e => e.Fivigencia).HasColumnName("FIVigencia");
        });

        modelBuilder.Entity<CCvetransporte>(entity =>
        {
            entity.HasKey(e => e.Idcve).HasName("PRIMARY");

            entity.ToTable("c_cvetransporte");

            entity.Property(e => e.Idcve).HasColumnName("IDCve");
            entity.Property(e => e.Clave)
                .HasMaxLength(2)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Ffvigencia).HasColumnName("FFVigencia");
            entity.Property(e => e.Fivigencia).HasColumnName("FIVigencia");
            entity.Property(e => e.Version)
                .HasMaxLength(10)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
        });

        modelBuilder.Entity<CDerechosdepaso>(entity =>
        {
            entity.HasKey(e => e.Idderecho).HasName("PRIMARY");

            entity.ToTable("c_derechosdepaso");

            entity.Property(e => e.Idderecho).HasColumnName("IDDerecho");
            entity.Property(e => e.ClavePaso)
                .HasMaxLength(20)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Concesionario)
                .HasMaxLength(200)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.DerechoPaso)
                .HasMaxLength(100)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Entre)
                .HasMaxLength(200)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Ffvigencia).HasColumnName("FFvigencia");
            entity.Property(e => e.Fivigencia).HasColumnName("FIvigencia");
            entity.Property(e => e.Hasta)
                .HasMaxLength(200)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.OtorgaRecibe)
                .HasMaxLength(100)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
        });

        modelBuilder.Entity<CDiametro>(entity =>
        {
            entity.HasKey(e => e.Iddiam).HasName("PRIMARY");

            entity.ToTable("c_diametros");

            entity.Property(e => e.Iddiam).HasColumnName("IDDiam");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.IdDiametro)
                .HasMaxLength(5)
                .HasColumnName("Id_Diametro")
                .UseCollation("utf8_general_ci");
        });

        modelBuilder.Entity<CEstacione>(entity =>
        {
            entity.HasKey(e => e.Idestacion).HasName("PRIMARY");

            entity.ToTable("c_estaciones");

            entity.Property(e => e.Idestacion).HasColumnName("IDEstacion");
            entity.Property(e => e.Clave)
                .HasMaxLength(10)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.ClaveId)
                .HasMaxLength(20)
                .HasColumnName("Clave_ID")
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Designador)
                .HasMaxLength(20)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Ffvigencia).HasColumnName("FFVigencia");
            entity.Property(e => e.Fivigencia).HasColumnName("FIVigencia");
            entity.Property(e => e.Linea)
                .HasMaxLength(50)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Nacionalidad)
                .HasMaxLength(50)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
        });

        modelBuilder.Entity<CEstado>(entity =>
        {
            entity.HasKey(e => e.Idestado).HasName("PRIMARY");

            entity.ToTable("c_estados");

            entity.Property(e => e.Idestado).HasColumnName("IDEstado");
            entity.Property(e => e.CEstado1)
                .HasMaxLength(3)
                .HasColumnName("c_estado")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Estado).HasMaxLength(50);
            entity.Property(e => e.Idpais).HasColumnName("IDPais");
        });

        modelBuilder.Entity<CEstadopredio>(entity =>
        {
            entity.HasKey(e => e.IdEstadoPredio).HasName("PRIMARY");

            entity.ToTable("c_estadopredio");

            entity.Property(e => e.IdEstadoPredio).HasColumnName("idEstado_Predio");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .UseCollation("utf8_general_ci");
        });

        modelBuilder.Entity<CFormapago>(entity =>
        {
            entity.HasKey(e => e.IdformaPago).HasName("PRIMARY");

            entity.ToTable("c_formapago");

            entity.Property(e => e.IdformaPago).HasColumnName("IDFormaPago");
            entity.Property(e => e.ClaveFormaPago).HasMaxLength(5);
            entity.Property(e => e.Descripcion).HasMaxLength(100);
        });

        modelBuilder.Entity<CFuente>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("c_fuente");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nombre)
                .HasMaxLength(250)
                .HasColumnName("NOMBRE")
                .UseCollation("utf8_general_ci");
        });

        modelBuilder.Entity<CGiro>(entity =>
        {
            entity.HasKey(e => e.IdcodGir).HasName("PRIMARY");

            entity.ToTable("c_giro");

            entity.Property(e => e.IdcodGir).HasColumnName("IDCodGir");
            entity.Property(e => e.Codgir)
                .HasMaxLength(3)
                .HasColumnName("codgir");
            entity.Property(e => e.Descripcion).HasMaxLength(80);
            entity.Property(e => e.NUsuarios)
                .HasPrecision(19, 2)
                .HasColumnName("N_Usuarios");
            entity.Property(e => e.ProAnual)
                .HasPrecision(19, 2)
                .HasColumnName("pro_anual");
        });

        modelBuilder.Entity<CGrupo>(entity =>
        {
            entity.HasKey(e => e.Idgrupo).HasName("PRIMARY");

            entity.ToTable("c_grupo");

            entity.Property(e => e.Idgrupo).HasColumnName("IDGrupo");
            entity.Property(e => e.ClaveGrupo)
                .HasMaxLength(2)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
        });

        modelBuilder.Entity<CImpuesto>(entity =>
        {
            entity.HasKey(e => e.Idimpuesto).HasName("PRIMARY");

            entity.ToTable("c_impuesto");

            entity.Property(e => e.Idimpuesto).HasColumnName("IDImpuesto");
            entity.Property(e => e.ClaveImpuesto)
                .HasMaxLength(3)
                .IsFixedLength();
            entity.Property(e => e.Descripcion)
                .HasMaxLength(5)
                .IsFixedLength()
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Retencion).HasColumnType("bit(1)");
            entity.Property(e => e.Tipo).HasMaxLength(10);
            entity.Property(e => e.Traslado).HasColumnType("bit(1)");
        });

        modelBuilder.Entity<CLecturista>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("c_lecturistas");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nombre)
                .HasMaxLength(250)
                .HasColumnName("NOMBRE")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Telefono)
                .HasMaxLength(12)
                .HasColumnName("TELEFONO")
                .UseCollation("utf8_general_ci");
        });

        modelBuilder.Entity<CLocalidad>(entity =>
        {
            entity.HasKey(e => e.Idlocalidad).HasName("PRIMARY");

            entity.ToTable("c_localidad");

            entity.Property(e => e.Idlocalidad).HasColumnName("IDLocalidad");
            entity.Property(e => e.CEstado)
                .HasMaxLength(100)
                .HasColumnName("C_Estado")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.CLocalidad1)
                .HasMaxLength(15)
                .HasColumnName("C_Localidad")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .UseCollation("utf8_general_ci");
        });

        modelBuilder.Entity<CMarcasmedidor>(entity =>
        {
            entity.HasKey(e => e.IdMarcaMedidor).HasName("PRIMARY");

            entity.ToTable("c_marcasmedidor");

            entity.Property(e => e.IdMarcaMedidor).HasColumnName("idMarcaMedidor");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .HasColumnName("descripcion");
            entity.Property(e => e.IdMarca)
                .HasMaxLength(3)
                .HasColumnName("id_marca");
        });

        modelBuilder.Entity<CMaterialpeligroso>(entity =>
        {
            entity.HasKey(e => e.IdmatP).HasName("PRIMARY");

            entity.ToTable("c_materialpeligroso");

            entity.Property(e => e.IdmatP).HasColumnName("IDMatP");
            entity.Property(e => e.CantExp)
                .HasMaxLength(70)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.CantLim)
                .HasMaxLength(70)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Cisternas)
                .HasMaxLength(70)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Clasediv)
                .HasMaxLength(30)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.ClaveMatP)
                .HasMaxLength(70)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Contenedores)
                .HasMaxLength(70)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(500)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.DispEsp).HasMaxLength(70);
            entity.Property(e => e.Embalaje)
                .HasMaxLength(100)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.FechaFin).HasColumnName("Fecha_Fin");
            entity.Property(e => e.FechaIn).HasColumnName("Fecha_In");
            entity.Property(e => e.GrupoEmbEnv)
                .HasMaxLength(30)
                .HasColumnName("GrupoEmb_Env")
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.PeligSec)
                .HasMaxLength(30)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Rig)
                .HasMaxLength(50)
                .HasColumnName("RIG")
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
        });

        modelBuilder.Entity<CMese>(entity =>
        {
            entity.HasKey(e => e.Idmes).HasName("PRIMARY");

            entity.ToTable("c_meses");

            entity.Property(e => e.Idmes)
                .ValueGeneratedNever()
                .HasColumnName("IDMes");
            entity.Property(e => e.Mes).HasMaxLength(70);
        });

        modelBuilder.Entity<CMetodopago>(entity =>
        {
            entity.HasKey(e => e.IdmetodoPago).HasName("PRIMARY");

            entity.ToTable("c_metodopago");

            entity.Property(e => e.IdmetodoPago).HasColumnName("IDMetodoPago");
            entity.Property(e => e.ClaveMetodoPago)
                .HasMaxLength(3)
                .IsFixedLength();
            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
        });

        modelBuilder.Entity<CMonedum>(entity =>
        {
            entity.HasKey(e => e.Idmoneda).HasName("PRIMARY");

            entity.ToTable("c_moneda");

            entity.Property(e => e.Idmoneda).HasColumnName("IDMoneda");
            entity.Property(e => e.ClaveMoneda)
                .HasMaxLength(3)
                .IsFixedLength()
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
        });

        modelBuilder.Entity<CMunicipio>(entity =>
        {
            entity.HasKey(e => e.Idmunicipio).HasName("PRIMARY");

            entity.ToTable("c_municipio");

            entity.Property(e => e.Idmunicipio).HasColumnName("IDMunicipio");
            entity.Property(e => e.CEstado)
                .HasMaxLength(15)
                .HasColumnName("C_Estado");
            entity.Property(e => e.CMunicipio1)
                .HasMaxLength(10)
                .HasColumnName("C_Municipio");
            entity.Property(e => e.Descripcion).HasMaxLength(100);
        });

        modelBuilder.Entity<CNumautorizacionnaviero>(entity =>
        {
            entity.HasKey(e => e.Idanaviero).HasName("PRIMARY");

            entity.ToTable("c_numautorizacionnaviero");

            entity.Property(e => e.Idanaviero).HasColumnName("IDANaviero");
            entity.Property(e => e.Ffvigencia).HasColumnName("FFVigencia");
            entity.Property(e => e.Fivigencia).HasColumnName("FIVigencia");
            entity.Property(e => e.NumAutorizado).HasMaxLength(50);
        });

        modelBuilder.Entity<COrigenrecurso>(entity =>
        {
            entity.HasKey(e => e.Int).HasName("PRIMARY");

            entity.ToTable("c_origenrecurso");

            entity.Property(e => e.Int).HasColumnName("INT");
            entity.Property(e => e.COrigenRecurso1)
                .HasMaxLength(2)
                .HasColumnName("c_OrigenRecurso");
            entity.Property(e => e.Descripcion).HasMaxLength(30);
        });

        modelBuilder.Entity<CPaise>(entity =>
        {
            entity.HasKey(e => e.Idpais).HasName("PRIMARY");

            entity.ToTable("c_paises");

            entity.Property(e => e.Idpais).HasColumnName("IDPais");
            entity.Property(e => e.Codigo).HasMaxLength(4);
            entity.Property(e => e.Pais).HasMaxLength(100);
        });

        modelBuilder.Entity<CPeriocidadpago>(entity =>
        {
            entity.HasKey(e => e.IdperiocidadPago).HasName("PRIMARY");

            entity.ToTable("c_periocidadpago");

            entity.Property(e => e.IdperiocidadPago).HasColumnName("IDPeriocidadPago");
            entity.Property(e => e.ClavePeriocidad)
                .HasMaxLength(2)
                .IsFixedLength();
            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
        });

        modelBuilder.Entity<CRegimenfiscal>(entity =>
        {
            entity.HasKey(e => e.IdregimenFiscal).HasName("PRIMARY");

            entity.ToTable("c_regimenfiscal");

            entity.Property(e => e.IdregimenFiscal).HasColumnName("IDRegimenFiscal");
            entity.Property(e => e.AplicaFisica)
                .HasMaxLength(2)
                .IsFixedLength()
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.AplicaMoral)
                .HasMaxLength(2)
                .IsFixedLength()
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .UseCollation("utf8_general_ci");
        });

        modelBuilder.Entity<CRiesgopuesto>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("c_riesgopuesto");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CRiesgoPuesto1).HasColumnName("c_RiesgoPuesto");
            entity.Property(e => e.Descripcion).HasMaxLength(15);
        });

        modelBuilder.Entity<CSubtiporem>(entity =>
        {
            entity.HasKey(e => e.Idtremolque).HasName("PRIMARY");

            entity.ToTable("c_subtiporem");

            entity.Property(e => e.Idtremolque).HasColumnName("IDTRemolque");
            entity.Property(e => e.ClaveTipoRemolque)
                .HasMaxLength(20)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Ffvigencia).HasColumnName("FFvigencia");
            entity.Property(e => e.Fivigencia).HasColumnName("FIvigencia");
            entity.Property(e => e.RemoSemi)
                .HasMaxLength(100)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
        });

        modelBuilder.Entity<CTipoUsuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("c_tipo_usuario");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .UseCollation("utf8_general_ci");
        });

        modelBuilder.Entity<CTipocadenapago>(entity =>
        {
            entity.HasKey(e => e.IdtipoCadenaPago).HasName("PRIMARY");

            entity.ToTable("c_tipocadenapago");

            entity.Property(e => e.IdtipoCadenaPago).HasColumnName("IDTipoCadenaPago");
            entity.Property(e => e.Clave)
                .HasMaxLength(2)
                .IsFixedLength();
            entity.Property(e => e.Descripcion)
                .HasMaxLength(30)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
        });

        modelBuilder.Entity<CTipocarro>(entity =>
        {
            entity.HasKey(e => e.IdtipoCarro).HasName("PRIMARY");

            entity.ToTable("c_tipocarro");

            entity.Property(e => e.IdtipoCarro).HasColumnName("IDTipoCarro");
            entity.Property(e => e.Clave).HasMaxLength(10);
            entity.Property(e => e.Descripcion).HasMaxLength(100);
            entity.Property(e => e.Ffvigencia).HasColumnName("FFVigencia");
            entity.Property(e => e.Fivigencia).HasColumnName("FIVigencia");
            entity.Property(e => e.TipoCarro).HasMaxLength(30);
        });

        modelBuilder.Entity<CTipocomprobante>(entity =>
        {
            entity.HasKey(e => e.IdtipoComprobante).HasName("PRIMARY");

            entity.ToTable("c_tipocomprobante");

            entity.Property(e => e.IdtipoComprobante).HasColumnName("IDTipoComprobante");
            entity.Property(e => e.ClaveTipoComprobante).HasMaxLength(1);
            entity.Property(e => e.Descripcion)
                .HasMaxLength(10)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.ValorMaximo)
                .HasMaxLength(50)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
        });

        modelBuilder.Entity<CTipocontrato>(entity =>
        {
            entity.HasKey(e => e.IdtipoContrato).HasName("PRIMARY");

            entity.ToTable("c_tipocontrato");

            entity.Property(e => e.IdtipoContrato).HasColumnName("IDTipoContrato");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
        });

        modelBuilder.Entity<CTipodeservicio>(entity =>
        {
            entity.HasKey(e => e.Idtservicio).HasName("PRIMARY");

            entity.ToTable("c_tipodeservicio");

            entity.Property(e => e.Idtservicio).HasColumnName("IDTServicio");
            entity.Property(e => e.Clave)
                .HasMaxLength(10)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Ffvigencia).HasColumnName("FFVigencia");
            entity.Property(e => e.Fivigencia).HasColumnName("FIVigencia");
        });

        modelBuilder.Entity<CTipoembalaje>(entity =>
        {
            entity.HasKey(e => e.Idtembalaje).HasName("PRIMARY");

            entity.ToTable("c_tipoembalaje");

            entity.Property(e => e.Idtembalaje).HasColumnName("IDTEmbalaje");
            entity.Property(e => e.ClaveDeAsignacion)
                .HasMaxLength(20)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Ffvigencia).HasColumnName("FFvigencia");
            entity.Property(e => e.Fivigencia).HasColumnName("FIvigencia");
        });

        modelBuilder.Entity<CTipoestacion>(entity =>
        {
            entity.HasKey(e => e.Idtestacion).HasName("PRIMARY");

            entity.ToTable("c_tipoestacion");

            entity.Property(e => e.Idtestacion).HasColumnName("IDTEstacion");
            entity.Property(e => e.ClaveEstacion)
                .HasMaxLength(15)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.ClaveTransporte)
                .HasMaxLength(20)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.DescripcionEstacion)
                .HasMaxLength(100)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Ffvigencia).HasColumnName("FFvigencia");
            entity.Property(e => e.Fivigencia).HasColumnName("FIvigencia");
        });

        modelBuilder.Entity<CTipoetiquetum>(entity =>
        {
            entity.HasKey(e => e.IdtipoEtiqueta).HasName("PRIMARY");

            entity.ToTable("c_tipoetiqueta");

            entity.Property(e => e.IdtipoEtiqueta).HasColumnName("IDTipoEtiqueta");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(150)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
        });

        modelBuilder.Entity<CTipoiva>(entity =>
        {
            entity.HasKey(e => e.IdtipoIva).HasName("PRIMARY");

            entity.ToTable("c_tipoiva");

            entity.Property(e => e.IdtipoIva).HasColumnName("IDTipoIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(30)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Tasa).HasPrecision(10, 6);
        });

        modelBuilder.Entity<CTipojornadum>(entity =>
        {
            entity.HasKey(e => e.IdtipoJornada).HasName("PRIMARY");

            entity.ToTable("c_tipojornada");

            entity.Property(e => e.IdtipoJornada).HasColumnName("IDTipoJornada");
            entity.Property(e => e.ClaveTipoComprobante)
                .HasMaxLength(2)
                .IsFixedLength();
            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
        });

        modelBuilder.Entity<CTiponomina>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("c_tiponomina");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CTipoNomina1)
                .HasMaxLength(1)
                .HasColumnName("c_TipoNomina");
            entity.Property(e => e.Descripcion).HasMaxLength(50);
        });

        modelBuilder.Entity<CTipopercepcion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("c_tipopercepcion");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CTipoPercepcion1).HasColumnName("c_TipoPercepcion");
            entity.Property(e => e.Descripcion).HasMaxLength(100);
        });

        modelBuilder.Entity<CTipopermiso>(entity =>
        {
            entity.HasKey(e => e.IdtipoPermiso).HasName("PRIMARY");

            entity.ToTable("c_tipopermiso");

            entity.Property(e => e.IdtipoPermiso).HasColumnName("IDTipoPermiso");
            entity.Property(e => e.Clave).HasMaxLength(20);
            entity.Property(e => e.ClaveT).HasMaxLength(10);
            entity.Property(e => e.Descripcion).HasMaxLength(250);
            entity.Property(e => e.Ffvigencia).HasColumnName("FFVigencia");
            entity.Property(e => e.Fivigencia).HasColumnName("FIVigencia");
        });

        modelBuilder.Entity<CTiporegiman>(entity =>
        {
            entity.HasKey(e => e.IdtipoRegimen).HasName("PRIMARY");

            entity.ToTable("c_tiporegimen");

            entity.Property(e => e.IdtipoRegimen).HasColumnName("IDTipoRegimen");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
        });

        modelBuilder.Entity<CTiporelacion>(entity =>
        {
            entity.HasKey(e => e.IdtipoRelacion).HasName("PRIMARY");

            entity.ToTable("c_tiporelacion");

            entity.Property(e => e.IdtipoRelacion).HasColumnName("IDTipoRelacion");
            entity.Property(e => e.ClaveTipoRelacion).HasMaxLength(3);
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
        });

        modelBuilder.Entity<CUbMedidor>(entity =>
        {
            entity.HasKey(e => e.IdUbmedidor).HasName("PRIMARY");

            entity.ToTable("c_ub_medidor");

            entity.Property(e => e.IdUbmedidor).HasColumnName("id_ubmedidor");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(35)
                .HasColumnName("descripcion")
                .UseCollation("utf8_general_ci");
        });

        modelBuilder.Entity<CUsocfdi>(entity =>
        {
            entity.HasKey(e => e.IdusoCfdi).HasName("PRIMARY");

            entity.ToTable("c_usocfdi");

            entity.Property(e => e.IdusoCfdi).HasColumnName("IDUsoCFDI");
            entity.Property(e => e.ClaveCfdi)
                .HasMaxLength(3)
                .IsFixedLength()
                .HasColumnName("ClaveCFDI")
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
        });

        modelBuilder.Entity<Caracteristica>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("caracteristica");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ArticuloIdarticulo).HasColumnName("Articulo_IDArticulo");
            entity.Property(e => e.Idpresentacion).HasColumnName("IDPresentacion");
            entity.Property(e => e.Obsoleto)
                .HasColumnType("bit(1)")
                .HasColumnName("obsoleto");
            entity.Property(e => e.Presentacion).HasColumnType("text");
            entity.Property(e => e.StockMax).HasPrecision(18, 3);
            entity.Property(e => e.StockMin).HasPrecision(18, 3);
        });

        modelBuilder.Entity<Cierreme>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("cierremes");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AguaActual)
                .HasPrecision(15, 2)
                .HasColumnName("Agua_actual");
            entity.Property(e => e.AguaAnteriores)
                .HasPrecision(15, 2)
                .HasColumnName("Agua_anteriores");
            entity.Property(e => e.AlcantaActual)
                .HasPrecision(15, 2)
                .HasColumnName("Alcanta_actual");
            entity.Property(e => e.AlcantaAnteriores)
                .HasPrecision(15, 2)
                .HasColumnName("Alcanta_anteriores");
            entity.Property(e => e.AnPer).HasColumnName("An_per");
            entity.Property(e => e.CambiosDeNombre).HasColumnName("Cambios_de_Nombre");
            entity.Property(e => e.CambiosLectura).HasColumnName("Cambios_Lectura");
            entity.Property(e => e.CambiosMedidor).HasColumnName("Cambios_Medidor");
            entity.Property(e => e.CambiosTarifa).HasColumnName("Cambios_tarifa");
            entity.Property(e => e.CarteraVencida)
                .HasPrecision(15, 2)
                .HasColumnName("Cartera_Vencida");
            entity.Property(e => e.ConsumoComercial050).HasColumnName("Consumo_Comercial_0_50");
            entity.Property(e => e.ConsumoComercial100).HasColumnName("Consumo_Comercial_100");
            entity.Property(e => e.ConsumoComercial50100).HasColumnName("Consumo_Comercial_50_100");
            entity.Property(e => e.ConsumoDomestico050).HasColumnName("Consumo_Domestico_0_50");
            entity.Property(e => e.ConsumoDomestico100).HasColumnName("Consumo_Domestico_100");
            entity.Property(e => e.ConsumoDomestico50100).HasColumnName("Consumo_Domestico_50_100");
            entity.Property(e => e.ConsumoIndustrial050).HasColumnName("Consumo_Industrial_0_50");
            entity.Property(e => e.ConsumoIndustrial100).HasColumnName("Consumo_Industrial_100");
            entity.Property(e => e.ConsumoIndustrial50100).HasColumnName("Consumo_Industrial_50_100");
            entity.Property(e => e.ConsumoMayoresA100).HasColumnName("Consumo_mayores_a100");
            entity.Property(e => e.ConsumoMayoresA1000).HasColumnName("Consumo_mayores_a1000");
            entity.Property(e => e.ConsumoPublico050).HasColumnName("Consumo_Publico_0_50");
            entity.Property(e => e.ConsumoPublico100).HasColumnName("Consumo_Publico_100");
            entity.Property(e => e.ConsumoPublico50100).HasColumnName("Consumo_Publico_50_100");
            entity.Property(e => e.ContratosElaborados).HasColumnName("Contratos_Elaborados");
            entity.Property(e => e.DerechosDrenaje)
                .HasPrecision(15, 2)
                .HasColumnName("Derechos_Drenaje");
            entity.Property(e => e.FactibilidaesContratadas).HasColumnName("Factibilidaes_contratadas");
            entity.Property(e => e.FacturasCanceladas).HasColumnName("Facturas_Canceladas");
            entity.Property(e => e.GastosEjecucion)
                .HasPrecision(15, 2)
                .HasColumnName("Gastos_ejecucion");
            entity.Property(e => e.IvaActual)
                .HasPrecision(15, 2)
                .HasColumnName("Iva_actual");
            entity.Property(e => e.IvaAnteriores)
                .HasPrecision(15, 2)
                .HasColumnName("Iva_anteriores");
            entity.Property(e => e.LecturasConsituacion).HasColumnName("Lecturas_Consituacion");
            entity.Property(e => e.LecturasDelSistema).HasColumnName("Lecturas_delSistema");
            entity.Property(e => e.LecturasTomadas).HasColumnName("Lecturas_Tomadas");
            entity.Property(e => e.Mes)
                .HasMaxLength(3)
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.MontoComercial050)
                .HasPrecision(15, 2)
                .HasColumnName("Monto_Comercial_0_50");
            entity.Property(e => e.MontoComercial100)
                .HasPrecision(15, 2)
                .HasColumnName("Monto_Comercial_100");
            entity.Property(e => e.MontoComercial50100)
                .HasPrecision(15, 2)
                .HasColumnName("Monto_Comercial_50_100");
            entity.Property(e => e.MontoDomestico050)
                .HasPrecision(15, 2)
                .HasColumnName("Monto_Domestico_0_50");
            entity.Property(e => e.MontoDomestico100)
                .HasPrecision(15, 2)
                .HasColumnName("Monto_Domestico_100");
            entity.Property(e => e.MontoDomestico50100)
                .HasPrecision(15, 2)
                .HasColumnName("Monto_Domestico_50_100");
            entity.Property(e => e.MontoIndustrial050)
                .HasPrecision(15, 2)
                .HasColumnName("Monto_Industrial_0_50");
            entity.Property(e => e.MontoIndustrial100)
                .HasPrecision(15, 2)
                .HasColumnName("Monto_Industrial_100");
            entity.Property(e => e.MontoIndustrial50100)
                .HasPrecision(15, 2)
                .HasColumnName("Monto_Industrial_50_100");
            entity.Property(e => e.MontoPublico050)
                .HasPrecision(15, 2)
                .HasColumnName("Monto_Publico_0_50");
            entity.Property(e => e.MontoPublico100)
                .HasPrecision(15, 2)
                .HasColumnName("Monto_Publico_100");
            entity.Property(e => e.MontoPublico50100)
                .HasPrecision(15, 2)
                .HasColumnName("Monto_Publico_50_100");
            entity.Property(e => e.Multas).HasPrecision(15, 2);
            entity.Property(e => e.NoCortes).HasColumnName("No_Cortes");
            entity.Property(e => e.NoDeReconexiones).HasColumnName("No_deReconexiones");
            entity.Property(e => e.NoFacturas).HasColumnName("No_facturas");
            entity.Property(e => e.NoOrdenes).HasColumnName("No_ordenes");
            entity.Property(e => e.NoPagosEnLinea).HasColumnName("No_Pagos_enLinea");
            entity.Property(e => e.NoRecibos).HasColumnName("No_Recibos");
            entity.Property(e => e.OrdenesCanceladas).HasColumnName("Ordenes_Canceladas");
            entity.Property(e => e.OrdenesDestiempo).HasColumnName("Ordenes_Destiempo");
            entity.Property(e => e.OrdenesEjecutadas).HasColumnName("Ordenes_Ejecutadas");
            entity.Property(e => e.PagosEnLinea)
                .HasPrecision(15, 2)
                .HasColumnName("Pagos_enLinea");
            entity.Property(e => e.RecargosActual)
                .HasPrecision(15, 2)
                .HasColumnName("Recargos_actual");
            entity.Property(e => e.RecargosAnteriores)
                .HasPrecision(15, 2)
                .HasColumnName("Recargos_anteriores");
            entity.Property(e => e.RecibosCancelados).HasColumnName("Recibos_cancelados");
            entity.Property(e => e.SaneamientoActual)
                .HasPrecision(15, 2)
                .HasColumnName("Saneamiento_actual");
            entity.Property(e => e.SaneamientoAnteriores)
                .HasPrecision(15, 2)
                .HasColumnName("Saneamiento_anteriores");
            entity.Property(e => e.TomasDomesticasFijas).HasColumnName("Tomas_Domesticas_fijas");
            entity.Property(e => e.TomasDomesticasMedidas).HasColumnName("Tomas_Domesticas_medidas");
            entity.Property(e => e.TomasNoDomesticasFijas).HasColumnName("Tomas_No_Domesticas_fijas");
            entity.Property(e => e.TomasNoDomesticasNomedidas).HasColumnName("Tomas_No_Domesticas_nomedidas");
            entity.Property(e => e.VirtualesActual)
                .HasPrecision(15, 2)
                .HasColumnName("Virtuales_Actual");
            entity.Property(e => e.VirtualesAnteriores)
                .HasPrecision(15, 2)
                .HasColumnName("Virtuales_Anteriores");
        });

        modelBuilder.Entity<Configuracione>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("configuraciones");

            entity.Property(e => e.Calle)
                .HasMaxLength(250)
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.CatalogoDeCalles)
                .HasColumnType("bit(1)")
                .HasColumnName("Catalogo_de_calles");
            entity.Property(e => e.Colonia)
                .HasMaxLength(200)
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Cp)
                .HasMaxLength(5)
                .HasColumnName("CP")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Director)
                .HasMaxLength(100)
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Estado)
                .HasMaxLength(100)
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.FirmaElContrato)
                .HasMaxLength(100)
                .HasColumnName("Firma_el_contrato")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Municipio)
                .HasMaxLength(200)
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.NombreOrganismo)
                .HasMaxLength(250)
                .HasColumnName("Nombre_Organismo")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.PassMulti)
                .HasMaxLength(100)
                .HasColumnName("Pass_Multi")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.RecibeElCorte)
                .HasMaxLength(100)
                .HasColumnName("Recibe_el_corte")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Rfc)
                .HasMaxLength(15)
                .HasColumnName("RFC")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.UsuarioMulti)
                .HasMaxLength(100)
                .HasColumnName("Usuario_Multi")
                .UseCollation("utf8_general_ci");
        });

        modelBuilder.Entity<Datosfiscale>(entity =>
        {
            entity.HasKey(e => e.Iddatosfiscales).HasName("PRIMARY");

            entity.ToTable("datosfiscales");

            entity.Property(e => e.Iddatosfiscales).HasColumnName("iddatosfiscales");
            entity.Property(e => e.ClaveFormaPago).HasMaxLength(5);
            entity.Property(e => e.ClaveTipoUsuario)
                .HasMaxLength(1)
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Cp)
                .HasMaxLength(5)
                .HasColumnName("CP")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Cuenta).HasColumnName("cuenta");
            entity.Property(e => e.Idusuario).HasColumnName("IDUsuario");
            entity.Property(e => e.Maildeenvio)
                .HasMaxLength(100)
                .HasColumnName("maildeenvio")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Nombre)
                .HasMaxLength(250)
                .HasColumnName("NOMBRE")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Rfc)
                .HasMaxLength(15)
                .HasColumnName("RFC")
                .UseCollation("utf8_general_ci");
        });

        modelBuilder.Entity<Estadosusuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("estadosusuario")
                .HasCharSet("utf8mb4")
                .UseCollation("utf8mb4_0900_ai_ci");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<Modulo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("modulos");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Idpermiso)
                .HasMaxLength(10)
                .HasColumnName("idpermiso")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Menu)
                .HasMaxLength(100)
                .HasColumnName("menu")
                .UseCollation("utf8_general_ci");
        });

        modelBuilder.Entity<Operacione>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("operaciones");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Idmenu).HasColumnName("idmenu");
            entity.Property(e => e.Idpermiso)
                .HasMaxLength(10)
                .HasColumnName("idpermiso")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Menu)
                .HasMaxLength(100)
                .HasColumnName("menu")
                .UseCollation("utf8_general_ci");
        });

        modelBuilder.Entity<Ordenestrabajo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("ordenestrabajo");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Colonia)
                .HasMaxLength(150)
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Comunidad)
                .HasMaxLength(150)
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Direccion)
                .HasMaxLength(200)
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Esfactibilidad).HasColumnType("bit(1)");
            entity.Property(e => e.IdBrigada).HasColumnName("id_brigada");
            entity.Property(e => e.IdDepartamento).HasColumnName("id_departamento");
            entity.Property(e => e.IdFuente).HasColumnName("id_fuente");
            entity.Property(e => e.IdMarcamedidor).HasColumnName("id_marcamedidor");
            entity.Property(e => e.IdMaterialbanqueta).HasColumnName("id_materialbanqueta");
            entity.Property(e => e.IdMaterialcalle).HasColumnName("id_materialcalle");
            entity.Property(e => e.IdMaterialtoma).HasColumnName("id_materialtoma");
            entity.Property(e => e.IdProblema).HasColumnName("idProblema");
            entity.Property(e => e.IdUbmedidor).HasColumnName("id_ubmedidor");
            entity.Property(e => e.MontodeudaActual).HasPrecision(15, 2);
            entity.Property(e => e.Municipio)
                .HasMaxLength(150)
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Nombre)
                .HasMaxLength(150)
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Observacion).HasColumnType("text");
            entity.Property(e => e.Resultado)
                .HasMaxLength(250)
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Tarea).HasColumnType("text");
            entity.Property(e => e.UltFechapago)
                .HasMaxLength(50)
                .HasColumnName("ultFechapago")
                .UseCollation("utf8_general_ci");
        });

        modelBuilder.Entity<Permisosadetalle>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("permisosadetalle");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdPermiso)
                .HasMaxLength(16)
                .HasColumnName("idPermiso")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Permiso)
                .HasMaxLength(100)
                .UseCollation("utf8_general_ci");
        });

        modelBuilder.Entity<Recibodesglozado>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("recibodesglozado");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Actual)
                .HasColumnType("bit(1)")
                .HasColumnName("actual");
            entity.Property(e => e.AnPer).HasColumnName("an_per");
            entity.Property(e => e.Anterior)
                .HasColumnType("bit(1)")
                .HasColumnName("anterior");
            entity.Property(e => e.Cantidad).HasPrecision(15, 2);
            entity.Property(e => e.Concepto)
                .HasMaxLength(150)
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Consumom3).HasColumnName("consumom3");
            entity.Property(e => e.Descuentopesos)
                .HasPrecision(15, 2)
                .HasColumnName("descuentopesos");
            entity.Property(e => e.Descuentoporcentaje)
                .HasPrecision(15, 2)
                .HasColumnName("descuentoporcentaje");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Fecha)
                .HasColumnType("datetime")
                .HasColumnName("fecha");
            entity.Property(e => e.IdClasificacion).HasColumnName("id_clasificacion");
            entity.Property(e => e.IdConcepto).HasColumnName("id_concepto");
            entity.Property(e => e.IdCuota).HasColumnName("id_cuota");
            entity.Property(e => e.IdReciboesclavo).HasColumnName("id_reciboesclavo");
            entity.Property(e => e.Importe)
                .HasPrecision(15, 2)
                .HasColumnName("importe");
            entity.Property(e => e.Llevaiva)
                .HasColumnType("bit(1)")
                .HasColumnName("llevaiva");
            entity.Property(e => e.M3cobrados).HasColumnName("m3cobrados");
            entity.Property(e => e.MesPeriodo)
                .HasMaxLength(15)
                .HasColumnName("mes_periodo")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Preciounitario)
                .HasPrecision(15, 2)
                .HasColumnName("preciounitario");
            entity.Property(e => e.Serie)
                .HasMaxLength(3)
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Totalcondescuento)
                .HasPrecision(15, 2)
                .HasColumnName("totalcondescuento");
        });

        modelBuilder.Entity<Reciboesclavo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("reciboesclavo");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Cantidad)
                .HasPrecision(15, 2)
                .HasColumnName("cantidad");
            entity.Property(e => e.Concepto)
                .HasMaxLength(150)
                .HasColumnName("concepto")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Descuentopesos)
                .HasPrecision(15, 2)
                .HasColumnName("descuentopesos");
            entity.Property(e => e.Descuentoporcentaje)
                .HasPrecision(15, 2)
                .HasColumnName("descuentoporcentaje");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Fecha)
                .HasColumnType("datetime")
                .HasColumnName("fecha");
            entity.Property(e => e.IdCargo).HasColumnName("id_cargo");
            entity.Property(e => e.IdCocepto).HasColumnName("id_cocepto");
            entity.Property(e => e.IdRecibomaestro).HasColumnName("id_recibomaestro");
            entity.Property(e => e.Importe)
                .HasPrecision(15, 2)
                .HasColumnName("importe");
            entity.Property(e => e.Llevaiva)
                .HasColumnType("bit(1)")
                .HasColumnName("llevaiva");
            entity.Property(e => e.Preciounitario)
                .HasPrecision(15, 2)
                .HasColumnName("preciounitario");
            entity.Property(e => e.Serie)
                .HasMaxLength(3)
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Totalcondescuento)
                .HasPrecision(15, 2)
                .HasColumnName("totalcondescuento");
        });

        modelBuilder.Entity<Reciboestadistica>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("reciboestadistica");

            entity.Property(e => e.AguaActual)
                .HasPrecision(15, 2)
                .HasColumnName("agua_actual");
            entity.Property(e => e.AguaAnteriores)
                .HasPrecision(15, 2)
                .HasColumnName("agua_anteriores");
            entity.Property(e => e.AlcantarilladoActual)
                .HasPrecision(15, 2)
                .HasColumnName("alcantarillado_Actual");
            entity.Property(e => e.AlcantarilladoAnteriores)
                .HasPrecision(15, 2)
                .HasColumnName("alcantarillado_anteriores");
            entity.Property(e => e.Esfactibilidad)
                .HasColumnType("bit(1)")
                .HasColumnName("esfactibilidad");
            entity.Property(e => e.Esfijo)
                .HasColumnType("bit(1)")
                .HasColumnName("esfijo");
            entity.Property(e => e.Esfueradepadron)
                .HasColumnType("bit(1)")
                .HasColumnName("esfueradepadron");
            entity.Property(e => e.Esmedido)
                .HasColumnType("bit(1)")
                .HasColumnName("esmedido");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdClasificacion).HasColumnName("id_clasificacion");
            entity.Property(e => e.IdColonia).HasColumnName("id_colonia");
            entity.Property(e => e.IdComunidad).HasColumnName("id_comunidad");
            entity.Property(e => e.IdCuota).HasColumnName("id_cuota");
            entity.Property(e => e.IdRecibomaestro).HasColumnName("id_recibomaestro");
            entity.Property(e => e.IdTipousuario).HasColumnName("id_tipousuario");
            entity.Property(e => e.Ivaactual)
                .HasPrecision(15, 2)
                .HasColumnName("ivaactual");
            entity.Property(e => e.Ivaanteriores)
                .HasPrecision(15, 2)
                .HasColumnName("ivaanteriores");
            entity.Property(e => e.Montoderechodrenaje)
                .HasPrecision(15, 2)
                .HasColumnName("montoderechodrenaje");
            entity.Property(e => e.Montogastosdeejecucion)
                .HasPrecision(15, 2)
                .HasColumnName("montogastosdeejecucion");
            entity.Property(e => e.Montomulta)
                .HasPrecision(15, 2)
                .HasColumnName("montomulta");
            entity.Property(e => e.Pagoanticipado)
                .HasPrecision(15, 2)
                .HasColumnName("pagoanticipado");
            entity.Property(e => e.RecargoActual)
                .HasPrecision(15, 2)
                .HasColumnName("recargo_actual");
            entity.Property(e => e.RecargoAnteriores)
                .HasPrecision(15, 2)
                .HasColumnName("recargo_anteriores");
            entity.Property(e => e.Recibo).HasColumnName("recibo");
            entity.Property(e => e.SaneamientoActual)
                .HasPrecision(15, 2)
                .HasColumnName("saneamiento_actual");
            entity.Property(e => e.SaneamientoAnteriores)
                .HasPrecision(15, 2)
                .HasColumnName("saneamiento_anteriores");
            entity.Property(e => e.Serie)
                .HasMaxLength(3)
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Virtuales)
                .HasPrecision(15, 2)
                .HasColumnName("virtuales");
        });

        modelBuilder.Entity<Recibomaestro>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("recibomaestro");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Basegravable)
                .HasPrecision(15, 2)
                .HasColumnName("basegravable");
            entity.Property(e => e.Cuenta).HasColumnName("cuenta");
            entity.Property(e => e.DescuentoPesos)
                .HasPrecision(15, 2)
                .HasColumnName("descuento_pesos");
            entity.Property(e => e.DescuentoPorcentaje)
                .HasPrecision(15, 2)
                .HasColumnName("descuento_porcentaje");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Esusuario)
                .HasColumnType("bit(1)")
                .HasColumnName("esusuario");
            entity.Property(e => e.Factura).HasColumnName("factura");
            entity.Property(e => e.Fecha)
                .HasColumnType("datetime")
                .HasColumnName("fecha");
            entity.Property(e => e.Fechafinal).HasColumnName("fechafinal");
            entity.Property(e => e.Fechaini).HasColumnName("fechaini");
            entity.Property(e => e.IdCaja).HasColumnName("id_caja");
            entity.Property(e => e.IdFactura).HasColumnName("id_factura");
            entity.Property(e => e.IdFormaPago).HasColumnName("id_forma_pago");
            entity.Property(e => e.IdTipodescuento).HasColumnName("id_tipodescuento");
            entity.Property(e => e.Iva)
                .HasPrecision(15, 2)
                .HasColumnName("iva");
            entity.Property(e => e.Nombre)
                .HasMaxLength(200)
                .HasColumnName("nombre")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Observacion)
                .HasMaxLength(250)
                .HasColumnName("observacion")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Recibo).HasColumnName("recibo");
            entity.Property(e => e.Serie)
                .HasMaxLength(3)
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Seriefactura)
                .HasMaxLength(3)
                .HasColumnName("seriefactura")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Subtotal)
                .HasPrecision(15, 2)
                .HasColumnName("subtotal");
            entity.Property(e => e.Total)
                .HasPrecision(15, 2)
                .HasColumnName("total");
            entity.Property(e => e.Usuariosistema)
                .HasMaxLength(100)
                .HasColumnName("usuariosistema")
                .UseCollation("utf8_general_ci");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RolId).HasName("PRIMARY");

            entity
                .ToTable("roles")
                .HasCharSet("utf8mb4")
                .UseCollation("utf8mb4_0900_ai_ci");

            entity.Property(e => e.RolId).HasColumnName("RolID");
            entity.Property(e => e.Description).HasMaxLength(100);
            entity.Property(e => e.RolName).HasMaxLength(50);
        });

        modelBuilder.Entity<Rolesvspermiso>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("rolesvspermisos");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Idpermiso)
                .HasMaxLength(15)
                .HasColumnName("IDPermiso")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Idrol).HasColumnName("IDRol");
            entity.Property(e => e.Permiso).HasColumnType("bit(1)");
        });

        modelBuilder.Entity<Submenuoperacione>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("submenuoperaciones");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Idpermiso)
                .HasMaxLength(10)
                .HasColumnName("idpermiso")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Idsubmenu).HasColumnName("idsubmenu");
            entity.Property(e => e.Menu)
                .HasMaxLength(100)
                .HasColumnName("menu")
                .UseCollation("utf8_general_ci");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PRIMARY");

            entity.ToTable("user");

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.EmailId)
                .HasMaxLength(200)
                .HasColumnName("EmailID")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Estado)
                .HasMaxLength(10)
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Oficina)
                .HasMaxLength(50)
                .UseCollation("utf8mb4_0900_ai_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Password).HasMaxLength(50);
            entity.Property(e => e.Status).HasColumnType("bit(1)");
            entity.Property(e => e.Username).HasMaxLength(50);
        });

        modelBuilder.Entity<Userrole>(entity =>
        {
            entity.HasKey(e => e.UserRolesId).HasName("PRIMARY");

            entity.ToTable("userrole");

            entity.Property(e => e.UserRolesId).HasColumnName("UserRolesID");
            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.UserId).HasColumnName("UserID");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Idusuario).HasName("PRIMARY");

            entity.ToTable("usuario");

            entity.Property(e => e.Idusuario).HasColumnName("IDUsuario");
            entity.Property(e => e.CEstado)
                .HasMaxLength(3)
                .HasColumnName("c_estado")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.CPais)
                .HasMaxLength(3)
                .HasColumnName("c_Pais")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.ClaveTipoUsuario)
                .HasMaxLength(1)
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Cp)
                .HasMaxLength(5)
                .HasColumnName("cp")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Cuenta).HasColumnName("cuenta");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.IdCalle)
                .HasMaxLength(5)
                .HasColumnName("id_calle")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.IdColonia).HasColumnName("id_colonia");
            entity.Property(e => e.Idlocalidad).HasColumnName("IDLocalidad");
            entity.Property(e => e.Idmunicipio).HasColumnName("IDMunicipio");
            entity.Property(e => e.Iduser).HasColumnName("IDUser");
            entity.Property(e => e.Idvia).HasColumnName("IDVia");
            entity.Property(e => e.Nombre)
                .HasMaxLength(120)
                .HasColumnName("NOMBRE")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Numext)
                .HasMaxLength(30)
                .HasColumnName("numext")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Numint)
                .HasMaxLength(30)
                .HasColumnName("numint")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Numlec).HasColumnName("numlec");
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .HasColumnName("password")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Pregsect)
                .HasMaxLength(100)
                .HasColumnName("pregsect")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Referencias)
                .HasMaxLength(100)
                .HasColumnName("referencias")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Ressect)
                .HasMaxLength(100)
                .HasColumnName("ressect")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Telefono)
                .HasMaxLength(25)
                .HasColumnName("telefono")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Telefono2)
                .HasMaxLength(25)
                .HasColumnName("TELEFONO2")
                .UseCollation("utf8_general_ci");
        });

        modelBuilder.Entity<Usuarioaudiencium>(entity =>
        {
            entity.HasKey(e => e.IdusuFac).HasName("PRIMARY");

            entity.ToTable("usuarioaudiencia");

            entity.Property(e => e.IdusuFac).HasColumnName("IDUsuFac");
            entity.Property(e => e.CEstado)
                .HasMaxLength(3)
                .HasColumnName("c_estado")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.CPais)
                .HasMaxLength(3)
                .HasColumnName("c_Pais")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Cp)
                .HasMaxLength(5)
                .HasColumnName("cp")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.IdCalle)
                .HasMaxLength(5)
                .HasColumnName("id_calle")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.IdColonia).HasColumnName("id_colonia");
            entity.Property(e => e.Idlocalidad).HasColumnName("IDLocalidad");
            entity.Property(e => e.Idmunicipio).HasColumnName("IDMunicipio");
            entity.Property(e => e.Idusuario).HasColumnName("IDUsuario");
            entity.Property(e => e.Idvia).HasColumnName("IDVia");
            entity.Property(e => e.Numext)
                .HasMaxLength(30)
                .HasColumnName("numext")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Numint)
                .HasMaxLength(30)
                .HasColumnName("numint")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Telefono)
                .HasMaxLength(25)
                .HasColumnName("telefono")
                .UseCollation("utf8_general_ci");
        });

        modelBuilder.Entity<Usuariocontrato>(entity =>
        {
            entity.HasKey(e => e.Clave).HasName("PRIMARY");

            entity.ToTable("usuariocontrato");

            entity.Property(e => e.Alcantarillado).HasColumnName("alcantarillado");
            entity.Property(e => e.Capalberca)
                .HasPrecision(15, 2)
                .HasColumnName("capalberca");
            entity.Property(e => e.Capcisterna)
                .HasPrecision(15, 2)
                .HasColumnName("capcisterna");
            entity.Property(e => e.Captinaco)
                .HasPrecision(15, 2)
                .HasColumnName("captinaco");
            entity.Property(e => e.Caracter)
                .HasMaxLength(60)
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.CargoContrato).HasColumnName("cargoContrato");
            entity.Property(e => e.CtoAgua).HasColumnName("cto_agua");
            entity.Property(e => e.CtoDrenaje).HasColumnName("cto_drenaje");
            entity.Property(e => e.Cuenta).HasColumnName("CUENTA");
            entity.Property(e => e.CuentaAnterior)
                .HasMaxLength(10)
                .HasColumnName("cuentaAnterior")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Estado).HasColumnName("estado");
            entity.Property(e => e.Estadopredio).HasColumnName("estadopredio");
            entity.Property(e => e.Fechaalta).HasColumnName("fechaalta");
            entity.Property(e => e.Fechacontratorden).HasColumnName("fechacontratorden");
            entity.Property(e => e.Fechainst).HasColumnName("fechainst");
            entity.Property(e => e.GastoCob)
                .HasPrecision(15, 2)
                .HasColumnName("gasto_cob");
            entity.Property(e => e.IdCuotaValvulista).HasColumnName("idCuotaValvulista");
            entity.Property(e => e.IdFormaServicio)
                .HasMaxLength(3)
                .HasColumnName("id_Forma_servicio")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.IdTipoUsuario)
                .HasMaxLength(3)
                .HasColumnName("ID_TIPO_USUARIO")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.IdcodGir).HasColumnName("IDCodGir");
            entity.Property(e => e.Iduser).HasColumnName("IDUser");
            entity.Property(e => e.Idusuario).HasColumnName("IDUsuario");
            entity.Property(e => e.Lote).HasColumnName("lote");
            entity.Property(e => e.Manzana).HasColumnName("manzana");
            entity.Property(e => e.NoPersonasCasa).HasColumnName("noPersonasCasa");
            entity.Property(e => e.Parentesco)
                .HasMaxLength(50)
                .HasColumnName("parentesco")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.ProAnual).HasColumnName("pro_anual");
            entity.Property(e => e.Region)
                .HasMaxLength(3)
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Ruta)
                .HasMaxLength(3)
                .HasColumnName("ruta")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Sector)
                .HasMaxLength(3)
                .HasColumnName("sector")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Seiden)
                .HasMaxLength(50)
                .HasColumnName("seiden")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Solicitadopor)
                .HasMaxLength(120)
                .HasColumnName("solicitadopor")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Tarifa)
                .HasMaxLength(4)
                .HasColumnName("tarifa")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Ubicacion)
                .HasMaxLength(50)
                .UseCollation("utf8_general_ci");
        });

        modelBuilder.Entity<Usuariomedidor>(entity =>
        {
            entity.HasKey(e => e.IdusuMed).HasName("PRIMARY");

            entity.ToTable("usuariomedidor");

            entity.Property(e => e.IdusuMed).HasColumnName("IDUsuMed");
            entity.Property(e => e.Annofabricacion).HasColumnName("annofabricacion");
            entity.Property(e => e.Cuenta).HasColumnName("CUENTA");
            entity.Property(e => e.Diametrotoma)
                .HasMaxLength(3)
                .HasColumnName("diametrotoma")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.IdDiametro)
                .HasMaxLength(5)
                .HasColumnName("id_Diametro")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Idmarca)
                .HasMaxLength(3)
                .HasColumnName("idmarca")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Iduser).HasColumnName("IDUser");
            entity.Property(e => e.Idusuario).HasColumnName("IDUsuario");
            entity.Property(e => e.Modelomedidor)
                .HasMaxLength(3)
                .HasColumnName("modelomedidor")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Nodemedidor)
                .HasMaxLength(20)
                .HasColumnName("nodemedidor")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.NumLec).HasPrecision(18);
            entity.Property(e => e.Ubmedidor).HasColumnName("ubmedidor");
        });

        modelBuilder.Entity<Usuariomedidorcambio>(entity =>
        {
            entity.HasKey(e => e.IdusuMed).HasName("PRIMARY");

            entity.ToTable("usuariomedidorcambio");

            entity.Property(e => e.IdusuMed).HasColumnName("IDUsuMed");
            entity.Property(e => e.Annofabricacion).HasColumnName("annofabricacion");
            entity.Property(e => e.AnnofabricacionAnterior).HasColumnName("annofabricacionAnterior");
            entity.Property(e => e.Cuenta).HasColumnName("CUENTA");
            entity.Property(e => e.Diametrotoma)
                .HasMaxLength(3)
                .HasColumnName("diametrotoma")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.FechaCambio).HasColumnName("fecha_Cambio");
            entity.Property(e => e.IdDiametro)
                .HasMaxLength(5)
                .HasColumnName("id_Diametro")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.IdDiametroAnterior)
                .HasMaxLength(5)
                .HasColumnName("id_DiametroAnterior")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Idmarca)
                .HasMaxLength(3)
                .HasColumnName("idmarca")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.IdmarcaAnterior)
                .HasMaxLength(3)
                .HasColumnName("idmarcaAnterior")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Iduser).HasColumnName("IDUser");
            entity.Property(e => e.Idusuario).HasColumnName("IDUsuario");
            entity.Property(e => e.LecturaInicial).HasPrecision(18);
            entity.Property(e => e.Modelomedidor)
                .HasMaxLength(3)
                .HasColumnName("modelomedidor")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.ModelomedidorAnterior)
                .HasMaxLength(3)
                .HasColumnName("modelomedidorAnterior")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.MotivoCambio)
                .HasMaxLength(250)
                .HasColumnName("Motivo_Cambio")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.NodemedidorAnterior)
                .HasMaxLength(20)
                .HasColumnName("nodemedidorAnterior")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.NumLec).HasPrecision(18);
            entity.Property(e => e.UltimaLectura).HasPrecision(18);
        });

        modelBuilder.Entity<Usuariomovcuentum>(entity =>
        {
            entity.HasKey(e => e.IdusuMed).HasName("PRIMARY");

            entity.ToTable("usuariomovcuenta");

            entity.Property(e => e.IdusuMed).HasColumnName("IDUsuMed");
            entity.Property(e => e.Cuenta).HasColumnName("CUENTA");
            entity.Property(e => e.FechaMov).HasColumnName("fecha_mov");
            entity.Property(e => e.Iduser).HasColumnName("IDUser");
            entity.Property(e => e.Idusuario).HasColumnName("IDUsuario");
            entity.Property(e => e.Motivo)
                .HasMaxLength(50)
                .HasColumnName("motivo")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.TipoMov)
                .HasMaxLength(50)
                .UseCollation("utf8_general_ci");
        });

        modelBuilder.Entity<Usuariopredio>(entity =>
        {
            entity.HasKey(e => e.IdusuMed).HasName("PRIMARY");

            entity.ToTable("usuariopredio");

            entity.Property(e => e.IdusuMed).HasColumnName("IDUsuMed");
            entity.Property(e => e.CedulaCatastral)
                .HasMaxLength(15)
                .HasColumnName("Cedula_Catastral")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.ClavePredial)
                .HasMaxLength(20)
                .HasColumnName("clave_predial")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Cuenta).HasColumnName("CUENTA");
            entity.Property(e => e.Escritura)
                .HasMaxLength(250)
                .HasColumnName("escritura")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.EscrituraNo).HasColumnName("escrituraNo");
            entity.Property(e => e.IdEstadoPredio).HasColumnName("id_EstadoPredio");
            entity.Property(e => e.Iduser).HasColumnName("IDUser");
            entity.Property(e => e.Idusuario).HasColumnName("IDUsuario");
            entity.Property(e => e.PredioaNombreDe)
                .HasMaxLength(250)
                .UseCollation("utf8_general_ci");
        });

        modelBuilder.Entity<Usuariossistema>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PRIMARY");

            entity
                .ToTable("usuariossistema")
                .HasCharSet("utf8mb4")
                .UseCollation("utf8mb4_0900_ai_ci");

            entity.HasIndex(e => e.EstadoUsuarioId, "EstadoUsuarioID");

            entity.HasIndex(e => e.RolId, "RolID");

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.Email)
                .HasMaxLength(60)
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8mb3");
            entity.Property(e => e.EstadoUsuarioId).HasColumnName("EstadoUsuarioID");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.FechaModificacion)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.NombreUsuario)
                .HasMaxLength(50)
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8mb3");
            entity.Property(e => e.PasswordU).HasMaxLength(50);
            entity.Property(e => e.RolId).HasColumnName("RolID");
            entity.Property(e => e.UsuarioSistema).HasMaxLength(50);

            entity.HasOne(d => d.EstadoUsuario).WithMany(p => p.Usuariossistemas)
                .HasForeignKey(d => d.EstadoUsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("usuariossistema_ibfk_2");

            entity.HasOne(d => d.Rol).WithMany(p => p.Usuariossistemas)
                .HasForeignKey(d => d.RolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("usuariossistema_ibfk_1");
        });

        modelBuilder.Entity<Vium>(entity =>
        {
            entity.HasKey(e => e.Idvia).HasName("PRIMARY");

            entity.ToTable("via");

            entity.Property(e => e.Idvia).HasColumnName("IDVia");
            entity.Property(e => e.CVial)
                .HasMaxLength(7)
                .HasColumnName("C_Vial")
                .UseCollation("utf8_general_ci");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .UseCollation("utf8_general_ci");
        });
        OnModelCreatingPartial(modelBuilder);




        modelBuilder.Entity<CConceptos>(entity =>
        {
            // Especificar la tabla para CConceptos
            entity.ToTable("conceptoscxc");

            // Configurar la relación con CRubros
            entity.HasOne(e => e.Rubro)
                .WithMany(r => r.Conceptos)
                .HasForeignKey(e => e.RubroId)
                .IsRequired();

            // Configurar la relación con CTipoConcepto
            entity.HasOne(e => e.Tipo_Concepto)
                .WithMany(tc => tc.Conceptos)
                .HasForeignKey(e => e.idc_tipoconcepto)
                .IsRequired();
        });

        // Especificar la tabla para CRubros
        modelBuilder.Entity<CRubros>(entity =>
        {
            entity.ToTable("c_rubros");
        });

        // Especificar la tabla para CTipoConcepto
        modelBuilder.Entity<CTipoConcepto>(entity =>
        {
            entity.ToTable("c_tipoconcepto");
        });

        // Configuraciones adicionales...
        modelBuilder
            .UseCollation("utf8_unicode_ci")
            .HasCharSet("utf8mb3");


    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
