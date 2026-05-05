using System;

public class Dokter : TenagaMedis 
{
    public string Spesialis { get; set; }

    public Dokter(string nama, int umur, string nip, string spesialis) : base(nama, umur, nip)
    {
        this.Spesialis = spesialis;
    }

    public void Periksa(Pasien p)
    {
        Console.WriteLine($"Dokter {Nama} memeriksa {p.Nama}");
    }
}