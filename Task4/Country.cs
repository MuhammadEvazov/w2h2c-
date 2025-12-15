using System;

namespace Task4;

public class Country
{
    private string _name;

    private string _capital;

    private int _population;

    private string _oficialLanguage;

    public void SetName(string name)
    {
        _name = name;
    }

    public string GetName()
    {
        return _name;
    }

    public void SetCapital(string capital)
    {
        _capital = capital;
    }

    public string GetCapital()
    {
        return _capital;
    }

    public void SetPopularion(int population)
    {
        _population = population;
    }

    public int GetPopulation()
    {
        return _population;
    }

    public void SetOfficialLanguage(string language)
    {
        _oficialLanguage = language;
    }

    public string GetOfficialLanguage()
    {
        return _oficialLanguage;
    }

    public Country(string name, string capital, int population, string officialLanguage)
    {
        _name = name;
        _capital = capital;
        _population = population;
        _oficialLanguage = officialLanguage;
    }
}
