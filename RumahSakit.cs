using System;
using System.Collections.Generic;

public class RumahSakit
{
    private List<Orang> daftarOrang = new List<Orang>();

    public void TambahOrang(Orang orang)
    {
        daftarOrang.Add(orang);
    }

    public void DaftarOrang()
    {
        foreach (var orang in daftarOrang)
        {
            orang.InfoOrang();
            orang.Aktivitas();
            Console.WriteLine();
        }
    }
}