using System;

class Urzadzenie
{
	public string Nazwa;
	public string Model;
	public string Producent;
	public int Rok_produkcji;
	public string Opis;
	public string Funkcje;
	private bool dzialanie;
	public Urzadzenie(string nazwa, string model, string producent, int rok_produkcji, string opis, string funkcje)
	{
		this.Nazwa = nazwa;
		this.Model = model;
		this.Producent = producent;
		this.Rok_produkcji = rok_produkcji;
		this.Opis = opis;
		this.Funkcje = funkcje;
		dzialanie = false;
	}
	public void Wlacz()
	{
		dzialanie = true;
		Console.WriteLine("Urzadzenie zostalo wlaczone");
	}

	public void Wylacz()
	{
		dzialanie = false;
		Console.WriteLine("Urzadzenie zostalo wylaczone");
	}

	public void Ustawienia()
	{
		Console.WriteLine("Ustawienia urzadzenia");
	}

	public void Zresetuj()
	{
		Console.WriteLine("Urzadzenie zostalo zresetowane do ustawien fabrycznych");
		dzialanie = false;
	}
}