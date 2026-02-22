using System.Threading.Channels;

Console.WriteLine("MENÚ");
Console.WriteLine("1. Estudiante");
Console.WriteLine("2. Docente");
Console.WriteLine("3. Tecnico IT");
Console.WriteLine("4. Visitante");
int opciones = int.Parse(Console.ReadLine());
double hora; int dia; string carnet; string autorizacion; string usb; string acompañado;

switch (opciones)
{
    case 1:
        Console.WriteLine("Ingrese el dia de visita (1-7)");
        dia = int.Parse(Console.ReadLine());
        if (dia >= 1 && dia <= 7)
        {
            Console.WriteLine("Ingrese la hora de llegada (reloj de 24 hrs)");
            hora = double.Parse(Console.ReadLine());
            if (hora >= 7 && hora <= 18)
            {
                Console.WriteLine("¿Tiene carnet vigente?");
                carnet = Console.ReadLine();
                if (carnet == "SI" || carnet == "si")
                {
                    Console.WriteLine("¿Trae usb?");
                    usb = Console.ReadLine();
                    if (usb =="SI" || usb == "si")
                    {
                        Console.WriteLine("¿Viene acompañado?");
                        acompañado = Console.ReadLine();
                        if (acompañado == "SI" ||acompañado == "si")
                        {
                            Console.WriteLine("ACCESO ACEPTADO");
                        }
                        else
                        {
                            Console.WriteLine("No puede ingresar usb si no tiene un acompañante");
                        }
                    }
                    else
                    {
                        Console.WriteLine("ACCESO ACEPTADO");
                    }
                }
                else
                {
                    Console.WriteLine("Carnet no valido");
                }
            }
            else
            {
                Console.WriteLine("Fuera del rango de ingreso");
            }
        }else
        {
            Console.WriteLine("Dia no valido");
        }
        break;
    case 2:
        Console.WriteLine("Ingrese el dia de visita (1-7)");
        dia = int.Parse(Console.ReadLine());
        if (dia >= 1 && dia <= 7)
        {
            Console.WriteLine("Ingrese la hora de llegada (reloj de 24 hrs)");
            hora = double.Parse(Console.ReadLine());
            if (hora >= 7 && hora <= 18)
            {
                Console.WriteLine("¿Tiene carnet vigente?");
                carnet = Console.ReadLine();
                if (carnet == "SI" || carnet == "si")
                {
                    Console.WriteLine("ACCESO ACEPTADO");
                }
                else
                {
                    Console.WriteLine("Carnet no valido");
                }
            }
            else
            {
                Console.WriteLine("Fuera del rango de ingreso");
            }
        }
        else
        {
            Console.WriteLine("Dia no valido");
        }
        break;
    case 3: //tecnico
        Console.WriteLine("¿Tiene autorizacion?");
        autorizacion = Console.ReadLine();
        if (autorizacion == "SI" || autorizacion == "si")
        {
            Console.WriteLine("ACCESO ACEPTADO");
        }
        else
        {
            Console.WriteLine("ACCESO DENEGADO");
        }
        break;
    case 4: //visitante
        Console.WriteLine("Ingrese el dia de visita (1-7)");
        dia = int.Parse(Console.ReadLine());
        if (dia >= 1 && dia <= 7)
        {
            Console.WriteLine("Ingrese la hora de llegada (reloj de 24 hrs)");
            hora = double.Parse(Console.ReadLine());
            if (hora >= 7 && hora <= 18)
            {
                Console.WriteLine("¿Viene acompañado?");
                carnet = Console.ReadLine();
                if (carnet == "SI" || carnet == "si")
                {
                    Console.WriteLine("¿Tiene autorizacion?");
                    autorizacion = Console.ReadLine();
                    if (autorizacion == "si" || autorizacion =="SI")
                    {
                        Console.WriteLine("ACCESO ACEPTADO");
                    }
                    else
                    {
                        Console.WriteLine("ACCESO DENEGADO");
                    }
                }
                else
                {
                    Console.WriteLine("Sin acompañante no puede ingresar");
                }
            }
            else
            {
                Console.WriteLine("Fuera del rango de ingreso");
            }
        }
        else
        {
            Console.WriteLine("Dia no valido");
        }
        break;
    default:
        Console.WriteLine("Opcion no valida");
        break;
}