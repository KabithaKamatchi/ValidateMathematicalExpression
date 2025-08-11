using System;
using MathematicalExpression;

class Program
{
	static void Main()
	{
		Console.WriteLine("Enter a math expression:");
		string strInput = Console.ReadLine();

		var objEvaluator = new MathematicalExpression.MathematicalExpression();
		double numResult = objEvaluator.Evaluate(strInput);

		Console.WriteLine("Answer: " + numResult);
	}
}