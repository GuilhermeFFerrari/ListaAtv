int A = 10;
int B = 20;
int Aux;
Console.WriteLine($"o valor de A é {A}e o valor de B é {B}");
Aux = A;
A = B;
B = Aux;
Console.WriteLine($"o valor de A é {A} e o valor de B é {B}");
Console.ReadLine();