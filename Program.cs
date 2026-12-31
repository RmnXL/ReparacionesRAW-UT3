using System;
using System.Collections;
using System.Collections.Generic;

// Reparaciones RAW - UT3
// Ampliación de la aplicación de la UT2 con métodos estáticos y
// estructuras de datos: arrays, List<T>, ArrayList, Dictionary y matriz.
// Solo se utilizan los recursos trabajados en clase (UT3, segundo PDF):
// métodos estáticos con parámetros y return, arrays, List<T>, ArrayList,
// Dictionary, matrices, bucles for/foreach/do-while, if y switch no es
// necesario en esta versión.

class Program
{
    static void Main()
    {
        // Catálogo principal: dos arrays paralelos.
        // El mismo índice identifica una reparación y su precio.
        // La opción 2 del menú corresponde a la posición 1 de ambos arrays.
        string[] nombresReparaciones = { "Cambiar pantalla", "Cambiar batería", "Limpieza y revisión general" };
        decimal[] preciosReparaciones = { 60m, 40m, 25m };

        // Complementos: dos arrays paralelos con el mismo criterio.
        string[] nombresComplementos = { "Protector de pantalla", "Copia de seguridad de los datos", "Funda" };
        decimal[] preciosComplementos = { 8m, 10m, 12m };

        // Modalidades: dos arrays paralelos.
        // La modalidad urgente requiere un dato adicional (teléfono).
        string[] nombresModalidades = { "Reparación normal", "Reparación urgente (en el día)" };
        decimal[] preciosModalidades = { 0m, 15m };

        // Historial de la sesión: ArrayList de fichas.
        // Cada ficha es un ArrayList con datos de distinto tipo:
        // [0] número (int), [1] cliente (string), [2] índice de reparación (int),
        // [3] índice de modalidad (int), [4] total (decimal).
        ArrayList historial = new ArrayList();

        // Justificantes por número de operación: la clave es el número.
        Dictionary<int, string> justificantes = new Dictionary<int, string>();

        // Informe de actividad: matriz [reparación, modalidad].
        // Cada fila es una categoría y cada columna una modalidad.
        int[,] informe = new int[3, 2];

        int opcion;
        do
        {
            MostrarMenuPrincipal();
            opcion = LeerOpcion("Selecciona una opción: ", 0, 4);

            if (opcion == 1)
            {
                NuevaOperacion(nombresReparaciones, preciosReparaciones,
                    nombresComplementos, preciosComplementos,
                    nombresModalidades, preciosModalidades,
                    historial, justificantes, informe);
            }
            else if (opcion == 2)
            {
                MostrarResumen(historial);
            }
            else if (opcion == 3)
            {
                MostrarHistorial(historial, justificantes);
            }
            else if (opcion == 4)
            {
                MostrarInforme(informe, nombresReparaciones, nombresModalidades);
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
        Console.WriteLine("3. Historial");
        Console.WriteLine("4. Informe de actividad");
        Console.WriteLine("0. Salir");
        Console.WriteLine();
    }

    // Pide una opción numérica y la devuelve validada.
    // Recibe el mensaje y los límites del intervalo.
    // Si está fuera de rango, avisa y vuelve a pedirla.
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

    // Pide un texto obligatorio y lo devuelve.
    // Vuelve a pedirlo si está vacío o solo contiene espacios.
    // Se reutiliza con mensajes distintos (nombre, teléfono...).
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

    #region Catálogos: reparación, modalidad y complementos

    // Recorre el catálogo de reparaciones y devuelve el índice elegido.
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

    // Recorre el catálogo de modalidades y devuelve el índice elegido.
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

    // Suma los precios de los complementos seleccionados.
    static decimal CalcularTotalComplementos(List<int> seleccion, decimal[] precios)
    {
        decimal total = 0;
        for (int i = 0; i < seleccion.Count; i++)
        {
            total += precios[seleccion[i]];
        }
        return total;
    }

    // Gestiona la selección de complementos en una List<int>.
    // Permite añadir y quitar, evita duplicados con Contains,
    // muestra la cantidad y el total provisional tras cada cambio
    // y devuelve la selección, que puede estar vacía.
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

    // Aplica la fórmula de la UT2: precio base + modalidad + complementos,
    // con un ajuste condicionado (10 % de descuento si el subtotal es
    // mayor o igual que 100 €). Devuelve el total.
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

    // Muestra el desglose del cálculo antes de confirmar el cobro.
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

    // Valida el pago: vuelve a pedir el importe completo cuando es
    // insuficiente y devuelve el importe entregado ya válido.
    // Los importes se muestran con dos decimales.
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

    // Prepara y devuelve el texto del justificante con el número, la
    // persona, la reparación, los complementos, la modalidad y sus datos
    // adicionales, el desglose y, al haber cobro, el importe entregado
    // y el cambio.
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

    #region Registro de operaciones

    // Registra una operación confirmada una sola vez: crea su ficha en
    // el ArrayList del historial, guarda su justificante en el
    // diccionario con su número como clave e incrementa la celda de la
    // matriz del informe.
    static void RegistrarOperacion(ArrayList historial, Dictionary<int, string> justificantes, int[,] informe, int numero, string cliente, int indiceReparacion, int indiceModalidad, decimal total, string justificante)
    {
        ArrayList ficha = new ArrayList();
        ficha.Add(numero);
        ficha.Add(cliente);
        ficha.Add(indiceReparacion);
        ficha.Add(indiceModalidad);
        ficha.Add(total);
        historial.Add(ficha);

        justificantes.Add(numero, justificante);

        informe[indiceReparacion, indiceModalidad]++;
    }

    // Coordina una operación completa de la UT2: pide los datos, elige
    // reparación y modalidad, gestiona complementos, calcula el total,
    // muestra el desglose, valida el pago, prepara el justificante y
    // registra la operación al confirmarla.
    static void NuevaOperacion(string[] nombresReparaciones, decimal[] preciosReparaciones, string[] nombresComplementos, decimal[] preciosComplementos, string[] nombresModalidades, decimal[] preciosModalidades, ArrayList historial, Dictionary<int, string> justificantes, int[,] informe)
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

        RegistrarOperacion(historial, justificantes, informe, numero, nombreCliente, indiceReparacion, indiceModalidad, total, justificante);

        Console.WriteLine();
        Console.WriteLine(justificante);
    }

    #endregion

    #region Resumen, historial, informe y cierre

    // Suma los totales de todas las fichas del historial.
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

    // Resumen de la sesión a partir de los registros guardados:
    // número de operaciones, suma, media y mayor total con su cliente.
    // En caso de empate se conserva la primera operación.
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

    // Historial en orden de registro (de más antigua a más nueva) y
    // consulta de justificantes por número. Comprueba la clave antes
    // de consultarla y avisa si la operación no existe.
    static void MostrarHistorial(ArrayList historial, Dictionary<int, string> justificantes)
    {
        Console.WriteLine();
        Console.WriteLine("=================");
        Console.WriteLine("  Historial");
        Console.WriteLine("=================");

        if (historial.Count == 0)
        {
            Console.WriteLine("Todavía no se han realizado pedidos");
            return;
        }

        for (int i = 0; i < historial.Count; i++)
        {
            ArrayList ficha = (ArrayList)historial[i];
            Console.WriteLine("Pedido " + ficha[0] + " - Cliente: " + ficha[1] + " - Total: " + ((decimal)ficha[4]).ToString("F2") + "€");
        }

        int numero;
        do
        {
            numero = LeerOpcion("Introduce el número de justificante (0 para volver al menú): ", 0, 9999);
            if (numero != 0)
            {
                if (justificantes.ContainsKey(numero))
                {
                    string texto;
                    justificantes.TryGetValue(numero, out texto);
                    Console.WriteLine();
                    Console.WriteLine(texto);
                }
                else
                {
                    Console.WriteLine("No se ha encontrado una operación con ese número.");
                }
            }
        } while (numero != 0);
    }

    // Informe de actividad: recuento por categoría (reparación) y
    // modalidad con dos bucles. Muestra los totales de cada categoría,
    // de cada modalidad y de toda la sesión.
    static void MostrarInforme(int[,] informe, string[] nombresReparaciones, string[] nombresModalidades)
    {
        Console.WriteLine();
        Console.WriteLine("=================");
        Console.WriteLine("  Informe de actividad");
        Console.WriteLine("=================");

        int[] totalesCategoria = new int[informe.GetLength(0)];
        int[] totalesModalidad = new int[informe.GetLength(1)];
        int totalSesion = 0;

        for (int f = 0; f < informe.GetLength(0); f++)
        {
            for (int c = 0; c < informe.GetLength(1); c++)
            {
                Console.WriteLine(nombresReparaciones[f] + " - " + nombresModalidades[c] + ": " + informe[f, c]);
                totalesCategoria[f] += informe[f, c];
                totalesModalidad[c] += informe[f, c];
                totalSesion += informe[f, c];
            }
        }

        Console.WriteLine();
        Console.WriteLine("Totales por categoría:");
        for (int f = 0; f < totalesCategoria.Length; f++)
        {
            Console.WriteLine(nombresReparaciones[f] + ": " + totalesCategoria[f]);
        }
        Console.WriteLine("Totales por modalidad:");
        for (int c = 0; c < totalesModalidad.Length; c++)
        {
            Console.WriteLine(nombresModalidades[c] + ": " + totalesModalidad[c]);
        }
        Console.WriteLine("Total de la sesión: " + totalSesion);
    }

    // Cierre del programa: número de operaciones y total acumulado.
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
