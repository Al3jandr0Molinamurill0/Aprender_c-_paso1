// Esto es un casting implícito de un entero a un doble.
int valor = 200;
double total = valor;
Console.WriteLine("Implicito: " + total);

// Esto es un casting explícito de un doble a un entero.
double precio = 500.23;
int descuento = (int)precio;
Console.WriteLine("Explicito: " + descuento);

// Ejemplo adicional de casting implícito de char a int.
char letra = 'A';
int codigoAsci = letra; // Casting implícito de char a int
Console.WriteLine("Código ASCII de " + letra + " es: " + codigoAsci);

// El conver.toint32 hace un cambio
string palabra = "123456";
int numero = Convert.ToInt32(palabra);
Console.WriteLine(numero);

// Convierte el texto decimal aun decimal 
string textodecimal = "150.60";
double valor3 = Convert.ToDouble(textodecimal);
Console.WriteLine(valor3);
Console.ReadKey();