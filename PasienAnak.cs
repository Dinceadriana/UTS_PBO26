using System;

public class PasienAnak : Pasien
{
    public string NamaWali { get; set; }

    public PasienAnak(string nama, int umur, string keluhan, string namaWali) 
        : base(nama, umur, keluhan)
    {
        this.NamaWali = namaWali;
    }

    public override void CekKeluhan()
    {
        Console.WriteLine($"{Nama} (Anak) sedang menangis {Keluhan}, Wali: {NamaWali}");
    }

    }
