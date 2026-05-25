namespace EnvanterYonetimi.Services;

using System;
using System.Collections.Generic;
using EnvanterYonetimi.Models;
using EnvanterYonetimi.Repository;

public class FuzeService
{
    private readonly FuzeRepository _repository = new FuzeRepository();

    public void FuzeKaydet(Fuze fuze)
    {
        if (String.IsNullOrWhiteSpace(fuze.Model))
        {
            Console.WriteLine("\n[HATA] Füze Adı Boş Bırakılmaz");
            return;
        }

        if (fuze.Menzil <= 0)
        {
            Console.WriteLine("\n[HATA] Füze menzili 0 dan buyuk olmalıdır");
            return;
        }
        
        _repository.Ekle(fuze);
        Console.WriteLine("\n[BAŞARILI] Füze envantere eklendi");
    }

    public List<Fuze> EnvanterListele()
    {
        return _repository.HepsiniGetir();
    }
}