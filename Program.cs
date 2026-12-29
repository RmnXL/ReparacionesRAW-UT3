using System;
using System.Collections;
using System.Collections.Generic;

// Reparaciones RAW - UT3 (avance 1: modularización)
// Se extraen métodos estáticos de la aplicación de la UT2 y se
// introducen arrays paralelos, List<T> y ArrayList.
// Todavía no se guardan justificantes por número ni se hace informe.

class Program
{
    static void Main()
    {
        // Catálogo principal: dos arrays paralelos.
        string[] nombresReparaciones = { "Cambiar pantalla", "Cambiar batería", "Limpieza y revisión general" };
        decimal[] preciosReparaciones = { 60m, 40m, 25m };

        // Complementos: dos arrays paralelos.
        string[] nombresComplementos = { "Protector de pantalla", "Copia de seguridad de los datos", "Funda" };
        decimal[] preciosComplementos = { 8m, 10m, 12m };

        // Modalidades: dos arrays paralelos.
        string[] nombresModalidades = { "Reparación normal", "Reparación urgente (en el día)" };
        decimal[] preciosModalidades = { 0m, 15m };

        // Historial: ArrayList de fichas con datos de distinto tipo.
        ArrayList historial = new ArrayList();

        int opcion;
        do
        {
            MostrarMenuPrincipal();
            opcion = LeerOpcion("Selecciona una opción: ", 0, 2);

            if (opcion == 1)
            {
                NuevaOperacion(nombresReparaciones, preciosReparaciones,
                    nombresComplementos, preciosComplementos,
                    nombresModalidades, preciosModalidades, historial);
            }
            else if (opcion == 2)
            {
                MostrarResumen(historial);
            }
            else if (opcion == 0)
            {
                MostrarCierre(historial);
            }
        } while (opcion != 0);
    }

    #region Menú y lectura de datos

    static void MostrarMenuPrincipal()
    {
        Console.WriteLine();
        Console.WriteLine("===================");
        Console.WriteLine(" Reparaciones RAW");
        Console.WriteLine("===================");
        Console.WriteLine();
        Console.WriteLine("1. Nueva operación");
        Console.WriteLine("2. Resumen de la sesión");
        Console.WriteLine("0. Salir");
        Console.WriteLine();
    }

    static int LeerOpcion(string mensaje, int minimo, int maximo)
    {
        int opcion;
        do
        {
            Console.Write(mensaje);
            opcion = int.Parse(Console.ReadLine()!);
            if (opcion < minimo || opcion > maximo)
            {
                Console.WriteLine("Elige una opción (número) entre " + minimo + " y " + maximo);
            }
        } while (opcion < minimo || opcion > maximo);
        return opcion;
    }

    static string LeerTextoObligatorio(string mensaje)
    {
        string texto;
        do
        {
            Console.Write(mensaje);
            texto = Console.ReadLine() ?? "";
            if (texto.Trim() == "")
            {
                Console.WriteLine("El texto no puede estar vacío.");
            }
        } while (texto.Trim() == "");
        return texto;
    }

    #endregion

    #region Catálogos

    static int ElegirReparacion(string[] nombres, decimal[] precios)
    {
        Console.WriteLine();
        Console.WriteLine("Tipo de reparación:");
        for (int i = 0; i < nombres.Length; i++)
        {
            Console.WriteLine((i + 1) + ". " + nombres[i] + ": " + precios[i].ToString("F2") + "€");
        }
        int opcion = LeerOpcion("Seleccione una opción: ", 1, nombres.Length);
        return opcion - 1;
    }

    static int ElegirModalidad(string[] nombres, decimal[] precios)
    {
        Console.WriteLine();
        Console.WriteLine("Modalidad:");
        for (int i = 0; i < nombres.Length; i++)
        {
            Console.WriteLine((i + 1) + ". " + nombres[i] + ": " + precios[i].ToString("F2") + "€");
        }
        int opcion = LeerOpcion("Seleccione una opción: ", 1, nombres.Length);
        return opcion - 1;
    }

    static decimal CalcularTotalComplementos(List<int> seleccion, decimal[] precios)
    {
        decimal total = 0;
        for (int i = 0; i < seleccion.Count; i++)
        {
            total += precios[seleccion[i]];
        }
        return total;
    }

    static List<int> GestionarComplementos(string[] nombres, decimal[] precios)
    {
        List<int> seleccion = new List<int>();
        int opcion;
        do
        {
            Console.WriteLine();
            Console.WriteLine("Complementos:");
            for (int i = 0; i < nombres.Length; i++)
            {
                Console.WriteLine((i + 1) + ". Añadir " + nombres[i] + ": " + precios[i].ToString("F2") + "€");
            }
            Console.WriteLine("4. Quitar un complemento");
            Console.WriteLine("0. Terminar");
            Console.WriteLine("Cantidad: " + seleccion.Count + " - Total provisional: " + CalcularTotalComplementos(seleccion, precios).ToString("F2") + "€");

            opcion = LeerOpcion("Seleccione una opción: ", 0, 4);

            if (opcion >= 1 && opcion <= nombres.Length)
            {
                int indice = opcion - 1;
                if (seleccion.Contains(indice))
                {
                    Console.WriteLine("Ese complemento ya está añadido. No se permiten duplicados.");
                }
                else
                {
                    seleccion.Add(indice);
                    Console.WriteLine("Producto añadido: " + nombres[indice]);
                }
            }
            else if (opcion == 4)
            {
                if (seleccion.Count == 0)
                {
                    Console.WriteLine("No hay complementos para quitar.");
                }
                else
                {
                    Console.WriteLine("Complementos seleccionados:");
                    for (int i = 0; i < seleccion.Count; i++)
                    {
                        Console.WriteLine((i + 1) + ". " + nombres[seleccion[i]]);
                    }
                    int quitar = LeerOpcion("Seleccione el complemento a quitar (1-" + seleccion.Count + "): ", 1, seleccion.Count);
                    int indiceQuitar = seleccion[quitar - 1];
                    seleccion.Remove(indiceQuitar);
                    Console.WriteLine("Complemento quitado: " + nombres[indiceQuitar]);
                }
            }

            Console.WriteLine("Cantidad: " + seleccion.Count + " - Total provisional: " + CalcularTotalComplementos(seleccion, precios).ToString("F2") + "€");
        } while (opcion != 0);
        return seleccion;
    }

    #endregion

    #region Cálculo, cobro y justificante

    static decimal CalcularTotal(decimal precioBase, decimal precioModalidad, List<int> complementos, decimal[] preciosComplementos)
    {
        decimal subtotal = precioBase + precioModalidad + CalcularTotalComplementos(complementos, preciosComplementos);
        decimal descuento = 0;
        if (subtotal >= 100)
        {
            descuento = subtotal / 10;
        }
        return subtotal - descuento;
    }

    static void MostrarDesglose(decimal precioBase, decimal precioModalidad, List<int> complementos, decimal[] preciosComplementos, decimal total)
    {
        decimal subtotal = precioBase + precioModalidad + CalcularTotalComplementos(complementos, preciosComplementos);
        decimal descuento = subtotal - total;
        Console.WriteLine();
        Console.WriteLine("Desglose:");
        Console.WriteLine("Reparación: " + precioBase.ToString("F2") + "€");
        if (precioModalidad > 0)
        {
            Console.WriteLine("Modalidad urgente: " + precioModalidad.ToString("F2") + "€");
        }
        for (int i = 0; i < complementos.Count; i++)
        {
            Console.WriteLine("Complemento: " + preciosComplementos[complementos[i]].ToString("F2") + "€");
        }
        Console.WriteLine("Subtotal: " + subtotal.ToString("F2") + "€");
        Console.WriteLine("Descuento: " + descuento.ToString("F2") + "€");
        Console.WriteLine("Total: " + total.ToString("F2") + "€");
    }

    static decimal ValidarPago(decimal total)
    {
        decimal importeEntregado;
        do
        {
            Console.WriteLine();
            Console.WriteLine("Total a pagar: " + total.ToString("F2") + "€");
            Console.Write("Importe entregado: ");
            importeEntregado = Convert.ToDecimal(Console.ReadLine());
            if (importeEntregado < total)
            {
                Console.WriteLine("Importe insuficiente. Introduzca el importe de nuevo.");
            }
        } while (importeEntregado < total);
        return importeEntregado;
    }

    static string PrepararJustificante(int numero, string cliente, int indiceReparacion, string[] nombresReparaciones, List<int> complementos, string[] nombresComplementos, int indiceModalidad, string[] nombresModalidades, string telefono, decimal total, decimal importeEntregado, decimal cambio)
    {
        string texto = "";
        texto += "===================\n";
        texto += " Reparaciones RAW\n";
        texto += "===================\n";
        texto += "\n";
        texto += "Pedido número: " + numero + "\n";
        texto += "Cliente: " + cliente + "\n";
        texto += "Reparación: " + nombresReparaciones[indiceReparacion] + "\n";
        texto += "Modalidad: " + nombresModalidades[indiceModalidad] + "\n";
        if (indiceModalidad == 1)
        {
            texto += "Teléfono de contacto: " + telefono + "\n";
        }
        if (complementos.Count > 0)
        {
            texto += "Complementos:\n";
            for (int i = 0; i < complementos.Count; i++)
            {
                texto += "- " + nombresComplementos[complementos[i]] + "\n";
            }
        }
        else
        {
            texto += "Complementos: ninguno\n";
        }
        texto += "Total: " + total.ToString("F2") + "€\n";
        texto += "Importe entregado: " + importeEntregado.ToString("F2") + "€\n";
        texto += "Cambio: " + cambio.ToString("F2") + "€\n";
        return texto;
    }

    #endregion

    #region Registro, resumen y cierre

    static void RegistrarOperacion(ArrayList historial, int numero, string cliente, int indiceReparacion, int indiceModalidad, decimal total)
    {
        ArrayList ficha = new ArrayList();
        ficha.Add(numero);
        ficha.Add(cliente);
        ficha.Add(indiceReparacion);
        ficha.Add(indiceModalidad);
        ficha.Add(total);
        historial.Add(ficha);
    }

    static void NuevaOperacion(string[] nombresReparaciones, decimal[] preciosReparaciones, string[] nombresComplementos, decimal[] preciosComplementos, string[] nombresModalidades, decimal[] preciosModalidades, ArrayList historial)
    {
        Console.WriteLine();
        Console.WriteLine("Nuevo pedido");
        Console.WriteLine();

        string nombreCliente = LeerTextoObligatorio("Introduzca nombre: ");
        int indiceReparacion = ElegirReparacion(nombresReparaciones, preciosReparaciones);
        int indiceModalidad = ElegirModalidad(nombresModalidades, preciosModalidades);

        string telefono = "";
        if (indiceModalidad == 1)
        {
            telefono = LeerTextoObligatorio("Añade teléfono de contacto: ");
        }

        List<int> complementos = GestionarComplementos(nombresComplementos, preciosComplementos);
        decimal total = CalcularTotal(preciosReparaciones[indiceReparacion], preciosModalidades[indiceModalidad], complementos, preciosComplementos);
        MostrarDesglose(preciosReparaciones[indiceReparacion], preciosModalidades[indiceModalidad], complementos, preciosComplementos, total);

        decimal importeEntregado = ValidarPago(total);
        decimal cambio = importeEntregado - total;
        Console.WriteLine("Cambio: " + cambio.ToString("F2") + "€");

        int numero = historial.Count + 1;
        string justificante = PrepararJustificante(numero, nombreCliente, indiceReparacion, nombresReparaciones, complementos, nombresComplementos, indiceModalidad, nombresModalidades, telefono, total, importeEntregado, cambio);

        RegistrarOperacion(historial, numero, nombreCliente, indiceReparacion, indiceModalidad, total);

        Console.WriteLine();
        Console.WriteLine(justificante);
    }

    static decimal CalcularRecaudacion(ArrayList historial)
    {
        decimal suma = 0;
        for (int i = 0; i < historial.Count; i++)
        {
            ArrayList ficha = (ArrayList)historial[i];
            suma += (decimal)ficha[4];
        }
        return suma;
    }

    static void MostrarResumen(ArrayList historial)
    {
        Console.WriteLine();
        Console.WriteLine("=================");
        Console.WriteLine("  Resumen de la sesión");
        Console.WriteLine("=================");

        if (historial.Count == 0)
        {
            Console.WriteLine("Todavía no se han realizado pedidos");
            return;
        }

        decimal recaudacion = CalcularRecaudacion(historial);
        decimal importeMedio = recaudacion / historial.Count;
        decimal pedidoMasCaro = 0;
        string clientePedidoMasCaro = "";

        for (int i = 0; i < historial.Count; i++)
        {
            ArrayList ficha = (ArrayList)historial[i];
            decimal total = (decimal)ficha[4];
            string cliente = (string)ficha[1];
            if (i == 0 || total > pedidoMasCaro)
            {
                pedidoMasCaro = total;
                clientePedidoMasCaro = cliente;
            }
        }

        Console.WriteLine("Pedidos realizados: " + historial.Count);
        Console.WriteLine("Recaudación: " + recaudacion.ToString("F2") + "€");
        Console.WriteLine("Importe medio: " + importeMedio.ToString("F2") + "€");
        Console.WriteLine("Pedido más caro: " + pedidoMasCaro.ToString("F2") + "€");
        Console.WriteLine("Cliente del pedido más caro: " + clientePedidoMasCaro);
    }

    static void MostrarCierre(ArrayList historial)
    {
        Console.WriteLine();
        Console.WriteLine("Cerrando Reparaciones RAW...");
        Console.WriteLine("Pedidos realizados: " + historial.Count);
        Console.WriteLine("Recaudación final: " + CalcularRecaudacion(historial).ToString("F2") + "€");
        Console.WriteLine("Hasta pronto.");
    }

    #endregion
}
