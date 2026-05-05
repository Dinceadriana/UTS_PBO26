using System;

public class Perawat : TenagaMedis
{
    public Perawat(string nama, int umur, string spesialisasi) : base(nama, umur, spesialisasi)
    {
    }

    public void CekPasien()
    {
        Console.WriteLine($"{Nama} sedang mengecek kondisi pasien.");
    }

    public override void Aktivitas()
    {
        Console.WriteLine($"{Nama} sedang membantu pelayanan pasien.");
    }
}