namespace EnvanterYonetimi.Services;

using System;
using System.Collections.Generic;
using EnvanterYonetimi.Models;
using EnvanterYonetimi.Repository;

public class IhaService
{
    private readonly IhaRepository _repository = new IhaRepository();

    public void IhaKaydet(Iha iha)
    {
        if (String.IsNullOrWhiteSpace(iha.Model))
        {
            Console.WriteLine("\n[Hata] İHA Model adı boş bırakılamaz.");
            return;
        }

        if (iha.Mezil <= 0)
        {
            Console.WriteLine("\n[Hata] Geçersiz Menzil Değeri! Menzil 0 Dan Büyük Olmalıdır.");
        }
        
        _repository.Ekle(iha);
        Console.WriteLine($"\n[BŞARILI] {iha.Model} envantere başarıyla eklendi.");
    }

    public List<Iha> EnvanterListele()
    {
        return _repository.HepsiniGetir();
    }
}