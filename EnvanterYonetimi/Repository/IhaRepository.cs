namespace EnvanterYonetimi.Repository;

using System.Collections.Generic;
using EnvanterYonetimi.Models;

public class IhaRepository
{
    private readonly List<Iha> _ihalar = new List<Iha>();
    private int _counter = 1;

    public void Ekle(Iha yeniIha)
    {
        yeniIha.Id = _counter++;
        _ihalar.Add(yeniIha);
    }

    public List<Iha> HepsiniGetir()
    {
        return _ihalar;
    }
}