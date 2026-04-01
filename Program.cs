using System;
using System.Collections.Generic;

class Vuelo
{
    public string Destino;
    public int Precio;

    public Vuelo(string destino, int precio)
    {
        Destino = destino;
        Precio = precio;
    }
}

class Grafo
{
    private Dictionary<string, List<Vuelo>> adj = new Dictionary<string, List<Vuelo>>();

    public void AgregarCiudad(string ciudad)
    {
        if (!adj.ContainsKey(ciudad))
            adj[ciudad] = new List<Vuelo>();
    }

    public void AgregarVuelo(string origen, string destino, int precio)
    {
        adj[origen].Add(new Vuelo(destino, precio));
    }

    public void MostrarGrafo()
    {
        foreach (var ciudad in adj)
        {
            Console.Write(ciudad.Key + " -> ");
            foreach (var vuelo in ciudad.Value)
            {
                Console.Write($"({vuelo.Destino}, ${vuelo.Precio}) ");
            }
            Console.WriteLine();
        }
    }

    public void RutaMasBarata(string inicio)
    {
        var dist = new Dictionary<string, int>();
        var visitado = new HashSet<string>();

        foreach (var ciudad in adj.Keys)
            dist[ciudad] = int.MaxValue;

        dist[inicio] = 0;

        while (visitado.Count < adj.Count)
        {
            string actual = null;
            int min = int.MaxValue;

            foreach (var ciudad in dist)
            {
                if (!visitado.Contains(ciudad.Key) && ciudad.Value < min)
                {
                    min = ciudad.Value;
                    actual = ciudad.Key;
                }
            }

            visitado.Add(actual);

            foreach (var vuelo in adj[actual])
            {
                int nueva = dist[actual] + vuelo.Precio;
                if (nueva < dist[vuelo.Destino])
                    dist[vuelo.Destino] = nueva;
            }
        }

        Console.WriteLine("Costos mínimos:");
        foreach (var d in dist)
            Console.WriteLine(d.Key + ": $" + d.Value);
    }
}

class Program
{
    static void Main()
    {
        Grafo g = new Grafo();

        g.AgregarCiudad("Quito");
        g.AgregarCiudad("Bogotá");
        g.AgregarCiudad("Lima");
        g.AgregarCiudad("Buenos Aires");

        g.AgregarVuelo("Quito", "Bogotá", 200);
        g.AgregarVuelo("Quito", "Lima", 300);
        g.AgregarVuelo("Bogotá", "Buenos Aires", 400);
        g.AgregarVuelo("Lima", "Buenos Aires", 250);

        g.MostrarGrafo();
        g.RutaMasBarata("Quito");
    }
}
