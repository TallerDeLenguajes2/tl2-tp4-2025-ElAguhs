﻿using System;
using System.IO;
using System.Collections.Generic;
using CadeteriaApp;



string baseDir = AppContext.BaseDirectory;
string dataDir = Path.Combine(baseDir, "data");
Directory.CreateDirectory(dataDir);


string cadeteriaCsv = Path.Combine(dataDir, "cadeteria.csv");
string cadetesCsv   = Path.Combine(dataDir, "cadetes.csv");
string datosJson    = Path.Combine(dataDir, "datos.json");


Console.WriteLine("Seleccione fuente de datos:");
Console.WriteLine("1) CSV");
Console.WriteLine("2) JSON (recomendado para carga inicial)");
Console.Write("Opción: ");
string entradaFuente = Console.ReadLine();

IAccesoADatos acceso;
if (entradaFuente == "2")
{
    acceso = new AccesoADatosJSON();
    if (!File.Exists(datosJson))
    {
        Console.WriteLine("No se encontró " + datosJson + ". Volviendo a CSV...");
        acceso = new AccesoADatosCSV();
    }
}
else
{
    acceso = new AccesoADatosCSV();
}

Cadeteria cad;

if (acceso is AccesoADatosCSV)
{
    
    if (!File.Exists(cadeteriaCsv) || !File.Exists(cadetesCsv))
    {
        Console.WriteLine("Faltan archivos CSV en la carpeta 'data' (cadeteria.csv / cadetes.csv).");
        return;
    }

    cad = acceso.CargarCadeteria(cadeteriaCsv);

    var cadetes = acceso.CargarCadetes(cadetesCsv);
    for (int i = 0; i < cadetes.Count; i++)
    {
        cad.AgregarCadete(
            cadetes[i].GetId(),
            cadetes[i].GetNombre(),
            cadetes[i].GetDireccion(),
            cadetes[i].GetTelefono()
        );
    }

    
    var pedidosCsv = acceso.CargarPedidos(""); 
    for (int i = 0; i < pedidosCsv.Count; i++)
    {
        var p = pedidosCsv[i];
        var cli = p.GetCliente();
        cad.AgregarPedido(
            p.GetNro(),
            cli?.GetNombre() ?? "",
            cli?.GetDireccion() ?? "",
            cli?.GetTelefono() ?? "",
            cli?.GetDatosReferenciaDireccion() ?? "",
            p.GetObs() ?? ""
        );
    }
}
else
{
    
    cad = acceso.CargarCadeteria(datosJson);
}

Console.WriteLine("Cadetería: " + cad.GetNombre() + " - Tel: " + cad.GetTelefono());
Console.WriteLine("Cadetes cargados: " + cad.GetCadetes().Count);



int opcion = -1;
while (opcion != 0)
{
    Console.WriteLine("\n--- MENÚ ---");
    Console.WriteLine("1) Alta de pedido");
    Console.WriteLine("2) Asignar pedido a cadete");
    Console.WriteLine("3) Cambiar estado de pedido");
    Console.WriteLine("4) Reasignar pedido");
    Console.WriteLine("5) Informe");
    Console.WriteLine("0) Salir");
    Console.Write("Elija una opción: ");

    string entrada = Console.ReadLine();
    if (!int.TryParse(entrada, out opcion)) opcion = -1;

    if (opcion == 1)
        AltaPedido(cad);
    else if (opcion == 2)
        AsignarPedido(cad);
    else if (opcion == 3)
        CambiarEstadoPedido(cad);
    else if (opcion == 4)
        ReasignarPedido(cad);
    else if (opcion == 5)
        Informe(cad);
}



void AltaPedido(Cadeteria cad)
{
    Console.Write("Número de pedido: ");
    int nro = Convert.ToInt32(Console.ReadLine());

    Console.Write("Nombre del cliente: ");
    string nombre = Console.ReadLine();

    Console.Write("Dirección: ");
    string direccion = Console.ReadLine();

    Console.Write("Teléfono: ");
    string tel = Console.ReadLine();

    Console.Write("Datos referencia dirección: ");
    string datosRef = Console.ReadLine();

    Console.Write("Observación del pedido: ");
    string obs = Console.ReadLine();

    cad.AgregarPedido(nro, nombre, direccion, tel, datosRef, obs);
    Console.WriteLine("Pedido agregado con estado Pendiente (sin cadete asignado).");
}

void AsignarPedido(Cadeteria cad)
{
    Console.Write("Número de pedido a asignar: ");
    int nro = Convert.ToInt32(Console.ReadLine());

    Console.Write("Id del cadete: ");
    int idCadete = Convert.ToInt32(Console.ReadLine());

   
    if (cad.AsignarCadete(nro, idCadete))
        Console.WriteLine("Pedido asignado correctamente.");
    else
        Console.WriteLine("No se pudo asignar (verifique nro/id o disponibilidad).");
}

void CambiarEstadoPedido(Cadeteria cad)
{
    Console.Write("Número de pedido a modificar: ");
    int nro = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine("1) Entregado");
    Console.WriteLine("2) Cancelado");
    Console.Write("Elija estado: ");
    int opcion = Convert.ToInt32(Console.ReadLine());

    EstadoPedido nuevoEstado = EstadoPedido.Pendiente;
    if (opcion == 1) nuevoEstado = EstadoPedido.Entregado;
    if (opcion == 2) nuevoEstado = EstadoPedido.Cancelado;

    if (cad.MarcarEstado(nro, nuevoEstado))
        Console.WriteLine("Estado cambiado con éxito.");
    else
        Console.WriteLine("No se pudo cambiar el estado (verificar transición válida).");
}

void ReasignarPedido(Cadeteria cad)
{
    Console.Write("Número de pedido a reasignar: ");
    int nro = Convert.ToInt32(Console.ReadLine());

    Console.Write("Nuevo Id de cadete: ");
    int idCadete = Convert.ToInt32(Console.ReadLine());

    if (cad.ReasignarPedido(nro, idCadete))
        Console.WriteLine("Pedido reasignado correctamente.");
    else
        Console.WriteLine("No se pudo reasignar (verifique nro/id o disponibilidad).");
}

void Informe(Cadeteria cad)
{
    var todos = cad.GetPedidos();

    int total = todos.Count;
    int pend = 0, asig = 0, entr = 0, canc = 0;

    
    for (int i = 0; i < todos.Count; i++)
    {
        var e = todos[i].GetEstado();
        if (e == EstadoPedido.Pendiente) pend++;
        else if (e == EstadoPedido.Asignado) asig++;
        else if (e == EstadoPedido.Entregado) entr++;
        else if (e == EstadoPedido.Cancelado) canc++;
    }

    Console.WriteLine("\n===== INFORME GENERAL =====");
    Console.WriteLine("Total de pedidos: " + total);
    Console.WriteLine("Pendientes: " + pend);
    Console.WriteLine("Asignados:  " + asig);
    Console.WriteLine("Entregados: " + entr);
    Console.WriteLine("Cancelados: " + canc);

    
    Console.WriteLine("\n----- Por cadete -----");

    var cadetes = cad.GetCadetes();
    int totalGanado = 0;
    int maxEntregas = -1;
    string nombreTop = "";

    for (int i = 0; i < cadetes.Count; i++)
    {
        var c = cadetes[i];
        int cPend = 0, cAsig = 0, cEnt = 0, cCan = 0;

        
        for (int j = 0; j < todos.Count; j++)
        {
            var p = todos[j];
            var asigACad = p.GetCadeteAsignado();
            if (asigACad != null && asigACad.GetId() == c.GetId())
            {
                var e = p.GetEstado();
                if (e == EstadoPedido.Pendiente) cPend++;
                else if (e == EstadoPedido.Asignado) cAsig++;
                else if (e == EstadoPedido.Entregado) cEnt++;
                else if (e == EstadoPedido.Cancelado) cCan++;
            }
        }

        int jornal = cad.JornalACobrar(c.GetId()); 
        totalGanado += jornal;

        Console.WriteLine("Cadete " + c.GetId() + " - " + c.GetNombre());
        Console.WriteLine("  Pend:" + cPend + "  Asig:" + cAsig + "  Ent:" + cEnt + "  Canc:" + cCan);
        Console.WriteLine("  Jornal a cobrar: $" + jornal);

        if (cEnt > maxEntregas)
        {
            maxEntregas = cEnt;
            nombreTop = c.GetNombre();
        }
    }

    double tasaEntrega = total > 0 ? (double)entr * 100.0 / (double)total : 0.0;

    Console.WriteLine("\n----- Indicadores -----");
    Console.WriteLine("Tasa de entrega: " + tasaEntrega.ToString("0.0") + "%");
    Console.WriteLine("Cadete con más entregas: " + nombreTop + " (" + maxEntregas + ")");
    Console.WriteLine("Total a pagar (todos los cadetes): $" + totalGanado);
}
