using System;

public abstract class Figure
{
    public string Nombre { get; set; }

    public Figure(string nombre)
    {
        Nombre = nombre;
    }

    public abstract double CalcularArea();
    public abstract double CalcularPerimetro();

    public override string ToString()
    {
        return $"{Nombre,-12} => Área.....: {CalcularArea():F5}   Perímetro: {CalcularPerimetro():F5}";
    }
}