public class Stand
{
    protected string _namaStand;
    protected string _hargaSewaperhari;
    protected bool _isAvailable;

    public Stand(string namaStand, Double hargaSewaperhari)
    {
        _namaStand = namaStand;
        _hargaSewaperhari = hargaSewaperhari;
        _isAvailable = true;
    }
    public string NamaStand
    {
        get { return _namaStand; }
        set
        {
            if (string.Isnull0rwhitespace(value))
            {
                throw new ArgumentException("Nama stand tidak boleh kosong atau hanya spasi.");
            }
        }
    }
}
