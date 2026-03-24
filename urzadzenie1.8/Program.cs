class Program
{
	static void Main(string[] args)
	{
		Urzadzenie urzadzenie1 = new Urzadzenie("Xbox","One","Xbox",2016,"Konsola ktora sprawi ze bediziesz lepszy w grze fc26","Siec, Multiplayer");
		urzadzenie1.Wlacz();
		urzadzenie1.Ustawienia();
		urzadzenie1.Zresetuj();
		urzadzenie1.Wylacz();
	}
}