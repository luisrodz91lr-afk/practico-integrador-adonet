using Datos;

Console.WriteLine("Elige motor:");
Console.WriteLine("1 - Postgres");
Console.WriteLine("2 - SQL Server");
Console.WriteLine("3 - MySQL");

string input = args.Length > 0
    ? args[0]
    : Console.ReadLine() ?? "";

Motor motor = input switch
{
    "1" or "postgres" => Motor.Postgres,
    "2" or "sqlserver" => Motor.SqlServer,
    "3" or "mysql" => Motor.MySql,
    _ => Motor.Postgres
};
Console.WriteLine($"===== MOTOR: {motor} =====");
IAccesoDatos acceso = FabricaDeMotor.Crear(motor);

acceso.CrearEstructura();
acceso.InsertarDatosPrueba();
acceso.EjecutarOperaciones();
acceso.DemostrarRollback();
Console.WriteLine($"===== FIN ({motor}) =====");



