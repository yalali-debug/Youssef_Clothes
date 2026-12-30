using System;
using System.Collections;
using System.Collections.Generic;

class Program
{
    static string[] productos =
    {
        "Camisetas",
        "Abrigos",
        "Pantalones",
        "Sudaderas",
        "Zapatillas"
    };

    static double[] precioBase = {15 , 100 , 25 , 25 , 100};
    static double[] suplementosTallaGrande = {10 , 20 , 5, 10 , 20};

    static string[, ] tallasDisponibles =
    {
        {"S / M" , "L / XL"},
        {"S / M" , "L / XL"},
        {"35 - 39", "40 - 44"},
        {"S / M", "L /XL"},
        {"35 - 40 ", " 41 - 44"}
    };

    // EXTRAS 

    static string[] nombresExtras =
    {
        "Bolsa de regalo", 
        "Pack de calcetines",
        "Personalizacion"
    };

    static double[] preciosExtras = {3, 5, 8};

    // MODALIDADES

    static string[] modalidades =
    {
        "Compra normal",
        "Compra preparada para regalo"
    };

    static double[] preciosModalidades = {0, 2};

    // ESTRUCTURAS PARA GUARDAR LAS VENTAS

    static List<double> totalVentas = new List<double>();
    static List<string> ClientesVentas = new List<string>();
    static List<int> productosVentas = new List<int>();
    static List<int> modalidadesVentas = new List<int>();

    static ArrayList justificantes = new ArrayList();

    // FILAS: PRODUCTOS / COLUMNAS: MODALIDADES

    static int[,] informeVentas = new int[5, 2];

    static int numeroOperacion = 0;
    static double recaudacionTotal = 0;
    static double ventaMasCara = 0;
    static string ClientesVentasMasCara = "";

    static void Main()
    {
        int opcion = -1;

        while (opcion != 0)
        {
            MostrarMenu();

            opcion = LeerOpcion("Selecciona una opcion: ", 0, 5);

            switch (opcion)
            {
                case 1:
                    RegistrarCompra();
                    break;
                case 2: 
                    ConsultarBalance();
                    break;
                case 3: 
                    MostrarHistorial();
                    break;
                case 4: 
                    ConsultarJustificante();
                    break;
                case 5:
                    MostrarInforme();
                    break;

                case 0: 
                    Console.WriteLine("\nCerrando tienda...");

                    if (numeroOperacion > 0)
                    {
                        Console.WriteLine("Operaciones realizadas: " + numeroOperacion);
                        Console.WriteLine("Recaudacion total: " + recaudacionTotal.ToString("F2") + " €");
                    }
                    else
                    {
                        Console.WriteLine("No se han realizado compras. ");
                    }
                    Console.WriteLine("Gracias por utilizar Youssef Clothes. ");
                    break;
            }
        }
    }

    static void MostrarMenu()
    {
        Console.WriteLine();
        Console.WriteLine("====================================================");
        Console.WriteLine("====================================================");
        Console.WriteLine("                YOUSSEF CLOTHES            ");
        Console.WriteLine("====================================================");
        Console.WriteLine("====================================================");
        Console.WriteLine("1. Registrar compra");
        Console.WriteLine("2. Consultar balance de tienda");
        Console.WriteLine("3. Mostrar historial de compras");
        Console.WriteLine("4. Consultar justificante");
        Console.WriteLine("5. Mostrar informe de ventas");
        Console.WriteLine("0. Cerrar tienda");
        Console.WriteLine("====================================================");
        Console.WriteLine("====================================================");
}

    static int LeerOpcion(string mensaje , int minimo , int maximo)
    {
        int opcion;

        do
        {
            Console.Write(mensaje);

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                opcion = minimo - 1;
            }
            if (opcion < minimo || opcion > maximo)
            {
                Console.WriteLine("Opcion no valida. ");
            }
        }while (opcion < minimo || opcion > maximo);

        return opcion;
    }

    static string LeerTextoObligatorio(string mensaje)
    {
        string texto = "";

        do
        {
            Console.Write(mensaje);
            texto = Console.ReadLine();

            if (texto.Trim() == "")
            {
                Console.WriteLine("Este campo no puede estar vacio. ");
            }
        }while (texto.Trim() == "");
        
        return texto;
    }

    static int SeleccionarProducto()
    {
        Console.WriteLine("\n--- CATALOGO DE PRODUCTOS ---");

        for (int i = 0; i < productos.Length; i++)
        {
            Console.WriteLine((i + 1) + ". " + productos[i]);
        }

        int producto = LeerOpcion(
            "Selecciona un producto: ", 1, productos.Length
        );

        int indiceProducto = producto - 1;

        return indiceProducto;
    }

    static List<int> GestionarExtras()
    {
        List<int> extrasSeleccionados = new List<int>();

        double totalExtras = 0;
        int opcionExtra = -1;

   while (opcionExtra != 0)
        {
            Console.WriteLine("\n--- EXTRAS DISPONIBLES ---");

            for (int i = 0; i < nombresExtras.Length; i++)
            {
                Console.WriteLine(
                    (i + 1) + ". " + nombresExtras[i] + 
                    " - " + preciosExtras[i] + " €"
                );
            }

            Console.WriteLine("4. Eliminar un extra");
            Console.WriteLine("0. Terminar seleccion");

            opcionExtra = LeerOpcion("Selecciona una opcion: ", 0, 4);

            if (opcionExtra >= 1 & opcionExtra <= 3)
            {
                int indiceExtra = opcionExtra - 1;

                if (!extrasSeleccionados.Contains(indiceExtra))
                {
                    extrasSeleccionados.Add(indiceExtra);

                    totalExtras += preciosExtras[indiceExtra];
                    Console.WriteLine("Extra añadido correctamente. ");

                    Console.WriteLine("Cantidad de extras: " + extrasSeleccionados.Count);
                    Console.WriteLine("Todavia provisional: " + totalExtras.ToString("F2") + " €");
                }
                else
                {
                    Console.WriteLine("Este extra ya esta seleccionado. ");
                }
            }
            else if (opcionExtra == 4)
            {
                if (extrasSeleccionados.Count > 0)
                {
                    Console.WriteLine("\nExtras seleccionados: ");

                    for (int i = 0; i < extrasSeleccionados.Count; i++)
                    {
                        int indice = extrasSeleccionados[i];

                        Console.WriteLine(
                            (indice + 1) + ". " + nombresExtras[indice]
                        );
                    }

                    int eliminar = LeerOpcion(
                        "Introduce el numero del extra que deseas eliminar",
                        1,
                        3
                    );

                    int indiceEliminar = eliminar - 1;

                    if (extrasSeleccionados.Remove(indiceEliminar))
                    {
                        totalExtras -= preciosExtras[indiceEliminar];

                        Console.WriteLine("Extra eliminado. ");

                        Console.WriteLine("Cantidad de extras: " + extrasSeleccionados.Count);
                        Console.WriteLine("Total provisional: " + totalExtras.ToString("F2") + " €");
                    }
                    else
                    {
                        Console.WriteLine("No tienes seleccionado ese extra. ");
                    }
                }

                else
                {
                    Console.WriteLine("No hay extras seleccionados. ");
                }
            }
        }

        return extrasSeleccionados;
    }
    static void RegistrarCompra()
    {
        Console.WriteLine("\n==== REGISTRAR COMPRA ====");

        string nombreCliente = LeerTextoObligatorio(
            "Introduce el nombre del cliente: "
        );

        Console.WriteLine("\nCliente registrado: " + nombreCliente);

        // SELECCION DE PRODUCTO

        int indiceProducto = SeleccionarProducto();

        string nombreProducto = productos[indiceProducto];
        // SELECCION DE TALLA 

        Console.WriteLine("\nTallas disponibles");

        Console.WriteLine("1. " + tallasDisponibles[indiceProducto, 0]);
        Console.WriteLine("2. " + tallasDisponibles[indiceProducto, 1]);

        int opcionTalla = LeerOpcion("Selecciona una talla: ", 1, 2);

        string tallaEscogida = 
            tallasDisponibles[indiceProducto, opcionTalla - 1];
        
        double precio = precioBase[indiceProducto];

        if (opcionTalla == 2)
        {
            precio += suplementosTallaGrande[indiceProducto];
        }

        Console.WriteLine("\nProducto seleccionado: " + nombreProducto);
        Console.WriteLine("Talla seleccionada: " + tallaEscogida);
        Console.WriteLine("Precio del producto: " + precio.ToString("F2") + " €");

        // SELECCION DE EXTRAS

        List<int> extrasSeleccionados = GestionarExtras();

        double totalExtras = 0;

        for (int i = 0; i < extrasSeleccionados.Count; i++)
        {
            int indice = extrasSeleccionados[i];
            totalExtras += preciosExtras[indice];
        }

        int cantidadExtras = extrasSeleccionados.Count;

       

        // MODALIDAD DE COMPRA 

        Console.WriteLine("\n--- MODALIDAD DE COMPRA ---");
        Console.WriteLine("1. Compra normal ");
        Console.WriteLine("2. Compra preparada para regalo");

        int opcionModalidad = LeerOpcion(
            "Selecciona una modalidad: ", 1, 2
        );

        int indiceModalidad = opcionModalidad - 1;

        string tipoCompra = modalidades[indiceModalidad];

        double precioRegalo = preciosModalidades[indiceModalidad];

        // CALCULO DEL PRECIO

        double subtotal = precio + totalExtras;
        double descuento = 0;

        if (subtotal >= 100)
        {
            descuento = subtotal * 0.05;
        }
        double totalPagar = CalcularTotal(
            subtotal, descuento, precioRegalo
        );

        // RESUMEN DE LA COMPRA 

        Console.WriteLine("\n====== RESUMEN DE COMPRA ======");
        Console.WriteLine("Cliente: " + nombreCliente);
        Console.WriteLine("Producto: " + nombreProducto);
        Console.WriteLine("Talla: " + tallaEscogida);
        Console.WriteLine("Precio producto: " + precio.ToString("F2") + " €");

        Console.WriteLine("\nExtras seleccionados: ");

        if (extrasSeleccionados.Count == 0)
        {
            Console.WriteLine("Sin extras. ");
        }
        else
        {
            for (int i = 0; i < extrasSeleccionados.Count; i++)
            {
                int indice = extrasSeleccionados[i];

                Console.WriteLine(
                    nombresExtras[indice] + " - " + 
                    preciosExtras[indice].ToString("F2") + " €"
                );
            }
        }

        Console.WriteLine("Cantidad de extras: " + cantidadExtras);
        Console.WriteLine("Total extras: " + totalExtras.ToString("F2") +  " €");
        Console.WriteLine("Modalidad: " + tipoCompra);
        Console.WriteLine("Preparacion para regalo: " + precioRegalo.ToString("F2") + " €");
        Console.WriteLine("Subtotal: " + subtotal.ToString("F2") + " €" );
        Console.WriteLine("Descuento: " + descuento.ToString("F2") + " €");
        Console.WriteLine("===========================================================");
        Console.WriteLine("===========================================================");
        Console.WriteLine("TOTAL PAGAR: " + totalPagar.ToString("F2") + " €");
        Console.WriteLine("===========================================================");
        Console.WriteLine("===========================================================");


        // PAGO 

        double dineroEntregado = PedirPago(totalPagar);

        // EGISTRO DE LA OPERACION

        numeroOperacion++;

        recaudacionTotal += totalPagar;

        if (totalPagar > ventaMasCara)
        {
            ventaMasCara = totalPagar;
            ClientesVentasMasCara = nombreCliente;
        }

        totalVentas.Add(totalPagar);
        ClientesVentas.Add(nombreCliente);
        productosVentas.Add(indiceProducto);
        modalidadesVentas.Add(indiceModalidad);

        informeVentas[indiceProducto, indiceModalidad]++;

        // CREACION DEL JUSTIFICANTE

        string justificante = GenerarJustificante(
            numeroOperacion,
            nombreCliente,
            nombreProducto,
            tallaEscogida,
            precio,
            cantidadExtras,
            totalExtras,
            tipoCompra,
            subtotal,
            descuento,
            totalPagar,
            dineroEntregado
        );

        justificantes.Add(justificante);

        Console.WriteLine("\n" + justificante);
        Console.WriteLine("\nCompra registrada correctamente. ");
     
    }

    // METODO: CALCULAR TOTAL

    static double CalcularTotal(
        double subtotal,
        double descuento,
        double precioRegalo
    )
    {
        double totalPagar = subtotal - descuento + precioRegalo;

        return totalPagar;
    }

    // METODO: PEDIR PAGO

    static double PedirPago(double totalPagar)
    {
        double dineroEntregado;

        do
        {
            Console.WriteLine("\nIntroduce el dinero entregado: ");

            if (!double.TryParse(Console.ReadLine(), out dineroEntregado))
            {
                dineroEntregado = 0;
            }

            if (dineroEntregado < totalPagar)
            {
                Console.WriteLine("El dinero entregado es insuficiente. ");
            }
        }while (dineroEntregado < totalPagar);

        double cambio = dineroEntregado - totalPagar;

        Console.WriteLine(
            "Dinero entregado: " + dineroEntregado.ToString("F2") + " €"
        );

        Console.WriteLine(
            "Cambio: " + cambio.ToString("F2") + " €"
        );

        Console.WriteLine("Pago realizado correctamente. ");

        return dineroEntregado;
    }

    // METODO: GENERAR JUSTIFICANTE

    static string GenerarJustificante(
        int numeroOperacion,
        string nombreCliente,
        string nombreProducto,
        string tallaEscogida,
        double precio,
        int cantidadExtras,
        double totalExtras,
        string tipoCompra,
        double subtotal,
        double descuento,
        double totalPagar,
        double dineroEntregado
    )
    {
        double cambio = dineroEntregado - totalPagar;

        string justificante = "";

        justificante += "\n==========================================";
        justificante += "\n==========================================";
        justificante += "\n              YOUSSEF CLOTHES             ";
        justificante += "\n==========================================";
        justificante += "\n==========================================";
        justificante += "\nNumero de operacion: " + numeroOperacion;
        justificante += "\nCliente: " + nombreCliente;
        justificante += "\nProducto: " + nombreProducto;
        justificante += "\nTalla: " + tallaEscogida;
        justificante += "\nPrecio: " + precio.ToString("F2") + " €";
        justificante += "\nExtras: " + cantidadExtras;
        justificante += "\nTotal extras: " + totalExtras.ToString("F2") + " €";
        justificante += "\nModalidad. " + tipoCompra;
        justificante += "\nSubtotal: " + subtotal.ToString("F2") + " €";
        justificante += "\nDescuento: " + descuento.ToString("F2") + " €";
        justificante += "\nTotal a  pagar: " + totalPagar.ToString("F2") + " €";
        justificante += "\nDinero entregado: " + dineroEntregado.ToString("F2") + " €";
        justificante += "\nCambio: " + cambio.ToString("F2") + " €";
        justificante += "\n==========================================";
        justificante += "\n==========================================";

        return justificante;
    }

    static void ConsultarBalance()
    {
        Console.WriteLine("\n==== BALANCE DE TIENDA =====");

        if (totalVentas.Count == 0)
        {
            Console.WriteLine("Todavia no hay operaciones registradas. ");

            return;
        }

        double sumaVentas = 0;

        for (int i = 0; i < totalVentas.Count; i++)
        {
            sumaVentas += totalVentas[i];
        }

        double mediaVentas = sumaVentas / totalVentas.Count;

        Console.WriteLine("Operaciones realizadas: " + numeroOperacion);
        Console.WriteLine("Recaudacion total: " + recaudacionTotal.ToString("F2") + " €");
        Console.WriteLine("Media de ventas: " + mediaVentas.ToString("F2") + " €");
        Console.WriteLine("Venta mas cara: " + ventaMasCara.ToString("F2") + " €");
        Console.WriteLine("Cliente de la venta mas cara: " + ClientesVentasMasCara);
    }
    static void MostrarHistorial()
    {
        Console.WriteLine("\n==== HISOTRIAL DE COMPRAS ====");

        if(ClientesVentas.Count == 0)
        {
            Console.WriteLine("No hay compras registradas. ");
            return;
        }

        for (int i = 0; i < ClientesVentas.Count; i++)
        {
            Console.WriteLine("\nOperacion numero: " + (i + 1));
            Console.WriteLine("Cliente: " + ClientesVentas[i]);
            Console.WriteLine("Total: " + totalVentas[i].ToString("F2") + " €");
            Console.WriteLine("Producto: " + productos[productosVentas[i]]);
        }
    }
    static void ConsultarJustificante()
    {
        Console.WriteLine("\n==== CONSULTAR JUSTIFICANTE ====");

        if (justificantes.Count == 0)
        {
            Console.WriteLine("No hay justificantes disponibles. ");
            return;
        }

        int numero = LeerOpcion(
            "Introduce el numero de operacion: ",
            1,
            justificantes.Count
        );

        Console.WriteLine(justificantes[numero - 1]);
    }
    
    static void MostrarInforme()
    {
        Console.WriteLine("\n==== INFORME DE VENTAS ====");
        
        int totalGeneral = 0;

        Console.WriteLine("\nVENTAS POR PRODUCTO Y MODALIDAD");

        for (int fila = 0; fila < informeVentas.GetLength(0); fila++)
        {
            int totalProducto = 0;

            Console.WriteLine("\nProducto: " + productos[fila]);

            for (int columna = 0; columna < informeVentas.GetLength(1); columna++)
            {
                Console.WriteLine(
                    modalidades[columna] + ": " +
                    informeVentas[fila, columna]
                );

                totalProducto += informeVentas[fila, columna];
            }

            Console.WriteLine("Total de producto: " + totalProducto);

            totalGeneral += totalProducto;
        }

        Console.WriteLine("\nTotal de operaciones: " + totalGeneral);

        int totalNormal = 0;
        int totalRegalo = 0;

        for (int fila = 0; fila < informeVentas.GetLength(0); fila++)
        {
            totalNormal += informeVentas[fila, 0];
            totalRegalo += informeVentas[fila, 1];
        }

        Console.WriteLine("Compras normales: " + totalNormal);
        Console.WriteLine("Compras para regalo: " + totalRegalo);
    }
}