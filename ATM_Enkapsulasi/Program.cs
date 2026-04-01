public int Saldo
{
    get { return _saldo; }
    set
    {
        if (value >= 0)
        {
            _saldo = value;
        }
        else
        {
            Console.WriteLine("Saldo tidak boleh negatif.");
        }
    }

}

public rekening(string noRekening)
{
    this._noRekening = noRekening;
}
public void DisplayInfo()
{
    Console.WriteLine("Menampilkan Info...");
    Console.WriteLine($"Saldo saat ini: {Saldo}");
}