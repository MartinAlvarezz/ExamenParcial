namespace DroneInspection;

public class AlgoritmoVuelo
{
    
    private static readonly (int df, int dc)[] Movimientos = new[]
    {
        (-2, -1), (-2, +1),   
        (+2, -1), (+2, +1),   
        (-1, -2), (-1, +2),   
        (+1, -2), (+1, +2)    
    };

    private readonly int _n;
    private readonly int[,] _terreno;     
    private readonly List<(int x, int y)> _secuencia;
    private int _totalAlcanzables;

    public AlgoritmoVuelo(int n)
    {
        _n = n;
        _terreno = new int[n, n];
        _secuencia = new List<(int x, int y)>();

        
        for (int f = 0; f < n; f++)
            for (int c = 0; c < n; c++)
                _terreno[f, c] = -1;
    }

    
    public IReadOnlyList<(int x, int y)> Secuencia => _secuencia;

    
    public int[,] Terreno => _terreno;

    
    public bool Resolver(int inicioX, int inicioY)
    {
        
        _totalAlcanzables = ContarAlcanzables(inicioX, inicioY);

        
        _terreno[inicioX, inicioY] = 0;
        _secuencia.Add((inicioX, inicioY));

        
        if (_totalAlcanzables == 1)
            return true;

        
        return VolarRecursivo(inicioX, inicioY, 1);
    }

  
    private bool VolarRecursivo(int filaActual, int colActual, int pasoActual)
    {
       
        if (pasoActual == _totalAlcanzables)
            return true;

        
        var candidatos = ObtenerCandidatosOrdenados(filaActual, colActual);

        foreach (var (nf, nc) in candidatos)
        {
            
            _terreno[nf, nc] = pasoActual;
            _secuencia.Add((nf, nc));

            
            if (VolarRecursivo(nf, nc, pasoActual + 1))
                return true;

            
            _terreno[nf, nc] = -1;
            _secuencia.RemoveAt(_secuencia.Count - 1);
        }

        return false;
    }

    
    private List<(int f, int c)> ObtenerCandidatosOrdenados(int f, int c)
    {
        var candidatos = new List<(int f, int c, int grado)>();

        foreach (var (df, dc) in Movimientos)
        {
            int nf = f + df;
            int nc = c + dc;

            if (EsValida(nf, nc) && _terreno[nf, nc] == -1)
            {
                int grado = CalcularGrado(nf, nc);
                candidatos.Add((nf, nc, grado));
            }
        }

        
        candidatos.Sort((a, b) => a.grado.CompareTo(b.grado));

        
        return candidatos.Select(c => (c.f, c.c)).ToList();
    }

    
    private int CalcularGrado(int f, int c)
    {
        int grado = 0;
        foreach (var (df, dc) in Movimientos)
        {
            int nf = f + df;
            int nc = c + dc;
            if (EsValida(nf, nc) && _terreno[nf, nc] == -1)
                grado++;
        }
        return grado;
    }

    
    private int ContarAlcanzables(int inicioX, int inicioY)
    {
        bool[,] visitado = new bool[_n, _n];
        var cola = new Queue<(int f, int c)>();

        visitado[inicioX, inicioY] = true;
        cola.Enqueue((inicioX, inicioY));
        int contador = 0;

        while (cola.Count > 0)
        {
            var (f, c) = cola.Dequeue();
            contador++;

            foreach (var (df, dc) in Movimientos)
            {
                int nf = f + df;
                int nc = c + dc;
                if (EsValida(nf, nc) && !visitado[nf, nc])
                {
                    visitado[nf, nc] = true;
                    cola.Enqueue((nf, nc));
                }
            }
        }

        return contador;
    }

    
    private bool EsValida(int f, int c)
    {
        return f >= 0 && f < _n && c >= 0 && c < _n;
    }

    
    public int TotalAlcanzables => _totalAlcanzables;
}
