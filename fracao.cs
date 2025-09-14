public class Fracao
{
    public int Numerador { get; set; }
    public int Denominador { get; set; }

    public Fracao(int num, int den)
    {
        ArgumentOutOfRangeException.ThrowIfZero(den);
        ArgumentOutOfRangeException.ThrowIfNegative(den);

        int mdc = MDC.CalcularMDC(num, den);
        num /= mdc;
        den /= mdc;
        Numerador = num;
        Denominador = den;
    }

    public static class MDC
{
    public static int CalcularMDC(int a, int b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);

        if (a == 0 && b == 0) return 1;

        while (b != 0)
        {
            int tmp = a % b;
            a = b;
            b = tmp;
        }

        return a == 0 ? 1 : a;
    }
}

    public Fracao(int num) : this(num, 1) { }

    public Fracao(string fracao)
    {
        string[] partes = fracao.Split('/');
        int num = int.Parse(partes[0]);
        int den = int.Parse(partes[1]);

        int mdc = MDC.CalcularMDC(num, den);
        num /= mdc;
        den /= mdc;
        Numerador = num;
        Denominador = den;
    }

    public Fracao(double numero)
    {
        int sinal = Math.Sign(numero);
        numero = Math.Abs(numero);

        if (numero == 0)
        {
            Numerador = 0;
            Denominador = 1;
            return;
        }

        if (numero == Math.Floor(numero))
        {
            Numerador = sinal * (int)numero;
            Denominador = 1;
            return;
        }

        int den = 1;
        while (Math.Floor(numero) != numero)
        {
            numero *= 10;
            den *= 10;
        }

        int num = sinal * (int)numero;

        int mdc = MDC.CalcularMDC(num, den);
        num /= mdc;
        den /= mdc;
        Numerador = num;
        Denominador = den;
    }

    public string Somar(int outroNumero)
    {
        int novoNumerador = Numerador + (outroNumero * Denominador);
        int novoDenominador = Denominador;

        int mdc = MDC.CalcularMDC(novoNumerador, novoDenominador);
        novoNumerador /= mdc;
        novoDenominador /= mdc;

        return $"{novoNumerador}/{novoDenominador}";
    }

    public static Fracao operator +(Fracao a, Fracao b)
    {
        int novoNumerador = (a.Numerador * b.Denominador) + (b.Numerador * a.Denominador);
        int novoDenominador = a.Denominador * b.Denominador;

        int mdc = MDC.CalcularMDC(novoNumerador, novoDenominador);
        novoNumerador /= mdc;
        novoDenominador /= mdc;

        a.Numerador = novoNumerador;
        a.Denominador = novoDenominador;

        return new Fracao(novoNumerador, novoDenominador);
    }

    public static Fracao operator +(Fracao a, int b) => a + new Fracao(b);
    public static Fracao operator +(int a, Fracao b) => new Fracao(a) + b;
    public static Fracao operator +(double a, Fracao b) => new Fracao(a) + b;
    public static Fracao operator +(Fracao a, double b) => a + new Fracao(b);
    public static Fracao operator +(Fracao a, string b) => a + new Fracao(b);
    public static Fracao operator +(string a, Fracao b) => new Fracao(a) + b;

    public static bool operator ==(Fracao a, Fracao b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        return a.Numerador == b.Numerador && a.Denominador == b.Denominador;
    }

    public static bool operator ==(Fracao a, int b) => a == new Fracao(b);
    public static bool operator ==(int a, Fracao b) => new Fracao(a) == b;

    public static bool operator !=(Fracao a, Fracao b) => !(a == b);
    public static bool operator !=(Fracao a, int b) => !(a == b);
    public static bool operator !=(int a, Fracao b) => !(a == b);

    public static bool operator <(Fracao a, Fracao b) => (a.Numerador * b.Denominador) < (b.Numerador * a.Denominador);
    public static bool operator >(Fracao a, Fracao b) => b < a;
    public static bool operator <=(Fracao a, Fracao b) => !(b < a);
    public static bool operator >=(Fracao a, Fracao b) => !(a < b);

    public override bool Equals(object? obj)
    {
        if (obj == null || GetType() != obj.GetType()) return false;
        Fracao outra = (Fracao)obj;
        return Numerador == outra.Numerador && Denominador == outra.Denominador;
    }

    public override int GetHashCode() => HashCode.Combine(Numerador, Denominador);

    public override string ToString() => $"{Numerador}/{Denominador}";

    public bool IsPropria => Math.Abs(Numerador) < Math.Abs(Denominador);
    public bool IsImpropria => Math.Abs(Numerador) > Math.Abs(Denominador);
    public bool IsAparente => Numerador % Denominador == 0;
    public bool IsUnitaria => Numerador == 1;
}

class Program
{
    static void Main()
    {
        //Testes 
    }
}
