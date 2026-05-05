using System;

public class PasienDewasa : Pasien
{
    public PasienDewasa(string nama, int umur, string keluhan) : base(nama, umur, keluhan)
    {
    }

    public void Konsultasi()
    {
        Console.WriteLine($"{Nama} sedang konsultasi dengan dokter.");
    }

    public override void Aktivitas()
    {
        Console.WriteLine($"{Nama} sedang menunggu konsultasi.");
    }
}