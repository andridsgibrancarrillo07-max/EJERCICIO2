Console.WriteLine("EJERCICIO_1");                                    //Numero de la practica
Console.WriteLine("CÁLCULO DEL PROMEDIO DE TRES CALIFICACIONES");    //Nombre del ejercicio
Console.WriteLine();                                                 //Instruccion para dejar un espacio en blanco en la consola,Console es una instrucción 
                                                                     // todo lo que este en parectesis ejemplo ("Ingrese la primera calificación: ") puede escribirse de cualquiere maner, con asentos pero debe de llevar comillar para que se no se marque como un error
Console.Write("Ingrese la primera calificación: ");    // console.Write es para que tengamos una linea de codigo extra
double calificacion1 = Convert.ToDouble(Console.ReadLine());  // Después se coloca un = y se le pone un convert.ToDouble Así cambia el número a decimal Entre paréntesis va lo que vamos a guardar entre la variable (Console.ReadLine)

Console.Write("Ingrese la segunda calificación: ");
double calificacion2 = Convert.ToDouble(Console.ReadLine());  // Double se utiliza para poder ingresar nuemos eneteros y desimales (siempre escribirbel valor en numero no en letras) y asi sera con la calif 2 y 3

Console.Write("Ingrese la tercera calificación: ");          // Ponemos la variable tal como se declaró, + es para sumar entre paréntesis y después / para dividir entre 3 Console.writeLine para dejar espacio entre líneas
double calificacion3 = Convert.ToDouble(Console.ReadLine());

double promedio = (calificacion1 + calificacion2 + calificacion3) / 3.0;  //Ahora haremos la suma de las calificaciones

Console.WriteLine();
Console.WriteLine($"El promedio de las tres calificaciones es: {promedio:F2}");
if (promedio < 70)
{ 
    Console.WriteLine("El estudiante ha reprobado.");
}
else
{
    Console.WriteLine("El estudiante ha aprobado");
}


