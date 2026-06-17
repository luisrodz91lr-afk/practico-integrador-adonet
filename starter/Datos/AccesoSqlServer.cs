using System;
using Microsoft.Data.SqlClient;

namespace Datos;

public class AccesoSqlServer : IAccesoDatos
{
   
    private const string CONNECTION_STRING =
    "Server=localhost,1433;Database=practico;User Id=sa;Password=Curso.NET2026;TrustServerCertificate=True;";
    public void CrearEstructura()
    {
        using var conn = new SqlConnection(CONNECTION_STRING);
        conn.Open();

        using var cmd = conn.CreateCommand();

        cmd.CommandText = @"
        IF OBJECT_ID('detalle_pedido') IS NOT NULL DROP TABLE detalle_pedido;
        IF OBJECT_ID('pedidos') IS NOT NULL DROP TABLE pedidos;
        IF OBJECT_ID('productos') IS NOT NULL DROP TABLE productos;
        IF OBJECT_ID('clientes') IS NOT NULL DROP TABLE clientes;
        IF OBJECT_ID('categorias') IS NOT NULL DROP TABLE categorias;

        CREATE TABLE categorias (
            id INT IDENTITY(1,1) PRIMARY KEY,
            nombre VARCHAR(50) NOT NULL
        );

        CREATE TABLE clientes (
            id INT IDENTITY(1,1) PRIMARY KEY,
            nombre VARCHAR(50) NOT NULL,
            email VARCHAR(100) NOT NULL
        );

        CREATE TABLE productos (
            id INT IDENTITY(1,1) PRIMARY KEY,
            nombre VARCHAR(50) NOT NULL,
            precio DECIMAL(10,2),
            stock INT,
            categoria_id INT FOREIGN KEY REFERENCES categorias(id)
        );

        CREATE TABLE pedidos (
            id INT IDENTITY(1,1) PRIMARY KEY,
            cliente_id INT FOREIGN KEY REFERENCES clientes(id),
            fecha DATETIME DEFAULT GETDATE()
        );

        CREATE TABLE detalle_pedido (
            pedido_id INT,
            producto_id INT,
            cantidad INT,
            precio_unitario DECIMAL(10,2),
            PRIMARY KEY (pedido_id, producto_id),
            FOREIGN KEY (pedido_id) REFERENCES pedidos(id),
            FOREIGN KEY (producto_id) REFERENCES productos(id)
        );
        ";

        cmd.ExecuteNonQuery();

        Console.WriteLine("SQL Server - Estructura creada");
    }

    public void InsertarDatosPrueba()
    {
        using var conn = new SqlConnection(CONNECTION_STRING);
        conn.Open();

        using var tx = conn.BeginTransaction();

        try
        {
           Console.WriteLine("RF3 - Insertar datos de prueba");

          using var cmdCat = new SqlCommand(
          "INSERT INTO categorias(nombre) VALUES (@nombre); SELECT SCOPE_IDENTITY();",
          conn,
          tx);

         cmdCat.Parameters.AddWithValue("@nombre", "Electrónica");
        int categoriaElectronica = Convert.ToInt32(cmdCat.ExecuteScalar());

        cmdCat.Parameters.Clear();
        cmdCat.Parameters.AddWithValue("@nombre", "Libros");
        int categoriaLibros = Convert.ToInt32(cmdCat.ExecuteScalar());

        cmdCat.Parameters.Clear();
        cmdCat.Parameters.AddWithValue("@nombre", "Hogar");
        int categoriaHogar = Convert.ToInt32(cmdCat.ExecuteScalar());

        Console.WriteLine($"Categorías creadas: {categoriaElectronica}, {categoriaLibros}, {categoriaHogar}");
           using var cmdProd = new SqlCommand(
    @"INSERT INTO productos(nombre, precio, stock, categoria_id)
      VALUES (@nombre, @precio, @stock, @categoria)",
    conn,
    tx);

// Notebook
cmdProd.Parameters.AddWithValue("@nombre", "Notebook 14\"");
cmdProd.Parameters.AddWithValue("@precio", 850000m);
cmdProd.Parameters.AddWithValue("@stock", 10);
cmdProd.Parameters.AddWithValue("@categoria", categoriaElectronica);
cmdProd.ExecuteNonQuery();

cmdProd.Parameters.Clear();

// Mouse
cmdProd.Parameters.AddWithValue("@nombre", "Mouse inalámbrico");
cmdProd.Parameters.AddWithValue("@precio", 12000m);
cmdProd.Parameters.AddWithValue("@stock", 50);
cmdProd.Parameters.AddWithValue("@categoria", categoriaElectronica);
cmdProd.ExecuteNonQuery();

cmdProd.Parameters.Clear();

// Teclado
cmdProd.Parameters.AddWithValue("@nombre", "Teclado mecánico");
cmdProd.Parameters.AddWithValue("@precio", 35000m);
cmdProd.Parameters.AddWithValue("@stock", 20);
cmdProd.Parameters.AddWithValue("@categoria", categoriaElectronica);
cmdProd.ExecuteNonQuery();

cmdProd.Parameters.Clear();

// Libro
cmdProd.Parameters.AddWithValue("@nombre", "Clean Code");
cmdProd.Parameters.AddWithValue("@precio", 28000m);
cmdProd.Parameters.AddWithValue("@stock", 15);
cmdProd.Parameters.AddWithValue("@categoria", categoriaLibros);
cmdProd.ExecuteNonQuery();

cmdProd.Parameters.Clear();

// Lámpara
cmdProd.Parameters.AddWithValue("@nombre", "Lámpara LED escritorio");
cmdProd.Parameters.AddWithValue("@precio", 15000m);
cmdProd.Parameters.AddWithValue("@stock", 30);
cmdProd.Parameters.AddWithValue("@categoria", categoriaHogar);
cmdProd.ExecuteNonQuery();

Console.WriteLine("5 productos insertados."); 
    using var cmdCli = new SqlCommand(
    "INSERT INTO clientes(nombre, email) VALUES (@nombre, @email); SELECT SCOPE_IDENTITY();",
    conn,
    tx);

cmdCli.Parameters.AddWithValue("@nombre", "Juan Pérez");
cmdCli.Parameters.AddWithValue("@email", "juan@test.com");

int clienteJuan = Convert.ToInt32(cmdCli.ExecuteScalar());

cmdCli.Parameters.Clear();

cmdCli.Parameters.AddWithValue("@nombre", "Ana Gómez");
cmdCli.Parameters.AddWithValue("@email", "ana@test.com");

int clienteAna = Convert.ToInt32(cmdCli.ExecuteScalar());

Console.WriteLine($"Clientes creados: {clienteJuan}, {clienteAna}");
    using var cmdPed = new SqlCommand(
    @"INSERT INTO pedidos(cliente_id, fecha)
      VALUES (@cliente, GETDATE());
      SELECT SCOPE_IDENTITY();",
    conn,
    tx);

cmdPed.Parameters.AddWithValue("@cliente", clienteJuan);

int pedido1 = Convert.ToInt32(cmdPed.ExecuteScalar());

cmdPed.Parameters.Clear();

cmdPed.Parameters.AddWithValue("@cliente", clienteAna);

int pedido2 = Convert.ToInt32(cmdPed.ExecuteScalar());

Console.WriteLine($"Pedidos creados: {pedido1}, {pedido2}");

    using var cmdDet = new SqlCommand(
    @"INSERT INTO detalle_pedido
      (pedido_id, producto_id, cantidad, precio_unitario)
      VALUES (@pedido, @producto, @cantidad, @precio)",
    conn,
    tx);

// Pedido 1
cmdDet.Parameters.AddWithValue("@pedido", pedido1);
cmdDet.Parameters.AddWithValue("@producto", 1);
cmdDet.Parameters.AddWithValue("@cantidad", 1);
cmdDet.Parameters.AddWithValue("@precio", 850000m);
cmdDet.ExecuteNonQuery();

cmdDet.Parameters.Clear();

cmdDet.Parameters.AddWithValue("@pedido", pedido1);
cmdDet.Parameters.AddWithValue("@producto", 2);
cmdDet.Parameters.AddWithValue("@cantidad", 2);
cmdDet.Parameters.AddWithValue("@precio", 12000m);
cmdDet.ExecuteNonQuery();

cmdDet.Parameters.Clear();

cmdDet.Parameters.AddWithValue("@pedido", pedido1);
cmdDet.Parameters.AddWithValue("@producto", 3);
cmdDet.Parameters.AddWithValue("@cantidad", 1);
cmdDet.Parameters.AddWithValue("@precio", 35000m);
cmdDet.ExecuteNonQuery();


// Pedido 2
cmdDet.Parameters.Clear();

cmdDet.Parameters.AddWithValue("@pedido", pedido2);
cmdDet.Parameters.AddWithValue("@producto", 4);
cmdDet.Parameters.AddWithValue("@cantidad", 1);
cmdDet.Parameters.AddWithValue("@precio", 28000m);
cmdDet.ExecuteNonQuery();

cmdDet.Parameters.Clear();

cmdDet.Parameters.AddWithValue("@pedido", pedido2);
cmdDet.Parameters.AddWithValue("@producto", 5);
cmdDet.Parameters.AddWithValue("@cantidad", 2);
cmdDet.Parameters.AddWithValue("@precio", 15000m);
cmdDet.ExecuteNonQuery();

Console.WriteLine("Detalle de pedidos insertado.");        
            
            
            
            
            
        tx.Commit();
        Console.WriteLine("Datos de prueba insertados (commit).");
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public void EjecutarOperaciones()
{
    using var conn = new SqlConnection(CONNECTION_STRING);
    conn.Open();

    Console.WriteLine("RF4 - EjecutarOperaciones");

    using var cmd = new SqlCommand(@"
        SELECT p.id,
               p.nombre,
               p.precio,
               c.nombre
        FROM productos p
        INNER JOIN categorias c
            ON p.categoria_id = c.id
        ORDER BY p.id;
    ", conn);

    using var reader = cmd.ExecuteReader();

    Console.WriteLine("[C1] Productos con su categoría:");

    while (reader.Read())
    {
        Console.WriteLine(
            $"#{reader.GetInt32(0)} " +
            $"{reader.GetString(1)} - " +
            $"${reader.GetDecimal(2)} " +
            $"[{reader.GetString(3)}]");
    }

    reader.Close();
    using var cmdDetalle = new SqlCommand(@"
    SELECT
        p.nombre,
        d.cantidad,
        d.precio_unitario,
        d.cantidad * d.precio_unitario AS subtotal
    FROM detalle_pedido d
    INNER JOIN productos p
        ON d.producto_id = p.id
    WHERE d.pedido_id = 1;
", conn);

using var readerDetalle = cmdDetalle.ExecuteReader();

Console.WriteLine();
Console.WriteLine("[C2] Detalle del pedido #1:");

while (readerDetalle.Read())
{
    Console.WriteLine(
        $"{readerDetalle.GetString(0)} x{readerDetalle.GetInt32(1)} @ ${readerDetalle.GetDecimal(2)} = ${readerDetalle.GetDecimal(3)}");
}
readerDetalle.Close();
using var cmdTotal = new SqlCommand(@"
    SELECT SUM(cantidad * precio_unitario)
    FROM detalle_pedido
    WHERE pedido_id = 1;
", conn);

decimal totalPedido =
    Convert.ToDecimal(cmdTotal.ExecuteScalar());

Console.WriteLine();
Console.WriteLine($"TOTAL pedido #1: ${totalPedido}");

using var cmdUpdate = new SqlCommand(@"
    UPDATE productos
    SET precio = precio * 1.10
    WHERE categoria_id = 1;
", conn);

int filasActualizadas = cmdUpdate.ExecuteNonQuery();

Console.WriteLine();
Console.WriteLine(
    $"[U1] Subí 10% precios de categoría #1 -> {filasActualizadas} filas.");

using var cmdDelete = new SqlCommand(@"
    DELETE FROM detalle_pedido
    WHERE pedido_id = 1
      AND producto_id = 2;
", conn);

int filasBorradas = cmdDelete.ExecuteNonQuery();

Console.WriteLine(
    $"[D1] Borré línea (pedido 1, producto 2) -> {filasBorradas} filas.");

}
public void DemostrarRollback()
{
    using var conn = new SqlConnection(CONNECTION_STRING);
    conn.Open();

    Console.WriteLine("RF5 - DemostrarRollback");

    using var cmdAntes = new SqlCommand(
        "SELECT precio FROM productos WHERE id = 1",
        conn);

    decimal precioAntes =
        Convert.ToDecimal(cmdAntes.ExecuteScalar());

    Console.WriteLine(
        $"Precio del producto #1 ANTES: ${precioAntes}");

    using var tx = conn.BeginTransaction();

    try
    {
        using var cmdUpdate = new SqlCommand(
            "UPDATE productos SET precio = 1 WHERE id = 1",
            conn,
            tx);

        cmdUpdate.ExecuteNonQuery();

        Console.WriteLine(
            "UPDATE aplicado (precio -> 1) dentro de la transacción.");

        throw new Exception(
            "Error simulado: algo salió mal.");
    }
    catch (Exception ex)
    {
        tx.Rollback();

        Console.WriteLine(
            $"Excepción capturada -> ROLLBACK. ({ex.Message})");
    }

    using var cmdDespues = new SqlCommand(
        "SELECT precio FROM productos WHERE id = 1",
        conn);

    decimal precioDespues =
        Convert.ToDecimal(cmdDespues.ExecuteScalar());

    Console.WriteLine(
        $"Precio del producto #1 DESPUÉS: ${precioDespues}");

    if (precioAntes == precioDespues)
    {
        Console.WriteLine(
            "OK: el rollback funcionó, el dato NO cambió.");
    }
}
}