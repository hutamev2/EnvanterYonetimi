namespace EnvanterYonetimi.Repository;

using System.Collections.Generic;
using EnvanterYonetimi.Models;

public class FuzeRepository
{
    private readonly List<Fuze> _fuzeler = new List<Fuze>();
    private int _counter = 1;
    
    public void Ekle(Fuze fuze)
    {
        fuze.Id = _counter++;
        _fuzeler.Add(fuze);
    }

    public List<Fuze> HepsiniGetir()
    {
        return _fuzeler;
    }
}