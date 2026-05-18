namespace CuentaPlay.Models;

public class Leccion
{
    public string Titulo { get; set; } = "";
    public string Explicacion { get; set; } = "";
    public string Ejemplo { get; set; } = "";
}

public class Pregunta
{
    public string Texto { get; set; } = "";
    public List<string> Opciones { get; set; } = new();
    public string Respuesta { get; set; } = "";
    public string Retroalimentacion { get; set; } = "";
}

public class Cuenta
{
    public string Nombre { get; set; } = "";
    public string Tipo { get; set; } = "";
}

public static class BancoDatos
{
    public static List<Leccion> Lecciones = new()
    {
        new Leccion { Titulo = "¿Qué es la contabilidad?", Explicacion = "La contabilidad registra, clasifica y resume operaciones económicas para conocer la situación financiera de una persona o empresa.", Ejemplo = "Si una empresa compra mercancía, paga renta o recibe dinero de ventas, todo se registra contablemente." },
        new Leccion { Titulo = "Cuentas contables", Explicacion = "Son nombres que se usan para ordenar los movimientos de dinero, bienes, deudas, ingresos y gastos.", Ejemplo = "Caja, Bancos, Proveedores, Capital, Ventas y Gastos de renta son cuentas contables." },
        new Leccion { Titulo = "Activo", Explicacion = "Representa los bienes y derechos que posee una empresa.", Ejemplo = "Caja, Bancos, Equipo de cómputo, Clientes y Mercancías." },
        new Leccion { Titulo = "Pasivo", Explicacion = "Representa las deudas y obligaciones que la empresa debe pagar.", Ejemplo = "Proveedores, Documentos por pagar y Acreedores diversos." },
        new Leccion { Titulo = "Capital", Explicacion = "Representa la inversión del dueño o socios y los resultados acumulados del negocio.", Ejemplo = "Capital social y utilidad del ejercicio." },
        new Leccion { Titulo = "Cargo y abono", Explicacion = "El cargo se registra del lado izquierdo de la cuenta T y el abono del lado derecho. Sirven para aumentar o disminuir cuentas según su naturaleza.", Ejemplo = "En una cuenta T, el debe va a la izquierda y el haber a la derecha." },
        new Leccion { Titulo = "Cuenta T", Explicacion = "Es un esquema visual que ayuda a entender cómo se registran los cargos y abonos.", Ejemplo = "Caja: si entra dinero se carga; si sale dinero se abona." }
    };

    public static List<Pregunta> Preguntas = new()
    {
        new Pregunta { Texto = "¿Qué representa el activo?", Opciones = new() { "Deudas", "Bienes y derechos", "Gastos", "Ventas" }, Respuesta = "Bienes y derechos", Retroalimentacion = "El activo son los recursos que posee la empresa." },
        new Pregunta { Texto = "¿Cuál de estas cuentas es de pasivo?", Opciones = new() { "Caja", "Bancos", "Proveedores", "Equipo de cómputo" }, Respuesta = "Proveedores", Retroalimentacion = "Proveedores representa una deuda por pagar." },
        new Pregunta { Texto = "¿Dónde se coloca el cargo en la cuenta T?", Opciones = new() { "Izquierda", "Derecha", "Arriba", "Abajo" }, Respuesta = "Izquierda", Retroalimentacion = "El cargo se registra en el debe, del lado izquierdo." },
        new Pregunta { Texto = "¿Qué cuenta representa dinero disponible?", Opciones = new() { "Caja", "Proveedores", "Capital", "Gasto de renta" }, Respuesta = "Caja", Retroalimentacion = "Caja representa efectivo disponible." },
        new Pregunta { Texto = "¿Qué representa el capital?", Opciones = new() { "Deuda con bancos", "Inversión del dueño o socios", "Mercancía vendida", "Dinero prestado" }, Respuesta = "Inversión del dueño o socios", Retroalimentacion = "El capital refleja la aportación del propietario o socios." }
    };

    public static List<Cuenta> Cuentas = new()
    {
        new Cuenta { Nombre = "Caja", Tipo = "Activo" },
        new Cuenta { Nombre = "Bancos", Tipo = "Activo" },
        new Cuenta { Nombre = "Clientes", Tipo = "Activo" },
        new Cuenta { Nombre = "Equipo de cómputo", Tipo = "Activo" },
        new Cuenta { Nombre = "Proveedores", Tipo = "Pasivo" },
        new Cuenta { Nombre = "Acreedores diversos", Tipo = "Pasivo" },
        new Cuenta { Nombre = "Capital social", Tipo = "Capital" },
        new Cuenta { Nombre = "Ventas", Tipo = "Ingreso" },
        new Cuenta { Nombre = "Gasto de renta", Tipo = "Gasto" },
        new Cuenta { Nombre = "Gasto de luz", Tipo = "Gasto" }
    };
}
