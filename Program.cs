using System;
using System.Collections.Generic;


List<Pasien> daftarPasien = new List<Pasien>();

daftarPasien.Add(new PasienDewasa("Budi", 25, "sakit perut"));
daftarPasien.Add(new PasienAnak("Andi", 5, "demam", "Ibu Ani"));

foreach (var p in daftarPasien)
{
    p.Aktivitas();
    p.CekKeluhan();
    if (p is PasienAnak anak)
    {
        anak.CekKeluhan();
    }
    Console.WriteLine();
}
