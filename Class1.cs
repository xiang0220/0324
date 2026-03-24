using System;

public class Test
{
	private int Mid;
	private int Final;


	public Test(int Mid, int Final)
	{
		this.Mid=Mid;
		this.Final = Final;
	}


	public void setMid(int Mid)
	{
		this.Mid = Mid;
	}

	public int setFinal(int Final)
	{
		this.Final = Final;
	}

    public void GettMid()
	{
		return Mid;
	}

	public int GetFinal()
	{ 
	 return Final;
	}
	public double Getavg()
	{
		return (Mid + Final) / 2.0;
	}

	~Test()
	{
		Console.WriteLine("講解了");
	}
}