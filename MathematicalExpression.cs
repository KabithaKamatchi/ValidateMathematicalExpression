using System.Text;

namespace MathematicalExpression
{
	public class MathematicalExpression
	{
		#region Publics
		public double Evaluate(string strExpression)
		{
			List<string> lstPostfixTokens = ConvertToPostfix(strExpression);
			return EvaluatePostfix(lstPostfixTokens);
		}
		#endregion

		#region Privates
		private List<string> ConvertToPostfix(string strExpression)
		{
			Stack<char> stkOperators = new Stack<char>();
			List<string> lstPostfixTokens = new List<string>();
			StringBuilder strCurrentNumber = new StringBuilder();

			for(int i = 0; i < strExpression.Length; i++)
			{
				char currentChar = strExpression[i];

				if(char.IsWhiteSpace(currentChar))
					continue;

				if(char.IsDigit(currentChar) || currentChar == '.')
				{
					strCurrentNumber.Append(currentChar);
				}
				else
				{
					if(strCurrentNumber.Length > 0)
					{
						lstPostfixTokens.Add(strCurrentNumber.ToString());
						strCurrentNumber.Clear();
					}

					if(currentChar == '(')
					{
						stkOperators.Push(currentChar);
					}
					else if(currentChar == ')')
					{
						while(stkOperators.Count > 0 && stkOperators.Peek() != '(')
						{
							lstPostfixTokens.Add(stkOperators.Pop().ToString());
						}

						if(stkOperators.Count == 0)
							throw new Exception("Missing opening parenthesis");

						stkOperators.Pop(); // Remove '('
					}
					else if(IsOperator(currentChar))
					{
						while(stkOperators.Count > 0 && stkOperators.Peek() != '(' &&
						      GetPrecedence(stkOperators.Peek()) >= GetPrecedence(currentChar))
						{
							lstPostfixTokens.Add(stkOperators.Pop().ToString());
						}

						stkOperators.Push(currentChar);
					}
					else
					{
						throw new Exception("Invalid character: " + currentChar);
					}
				}
			}

			if(strCurrentNumber.Length > 0)
			{
				lstPostfixTokens.Add(strCurrentNumber.ToString());
			}

			while(stkOperators.Count > 0)
			{
				char remainingOperator = stkOperators.Pop();
				if(remainingOperator == '(')
					throw new Exception("Missing closing parenthesis");

				lstPostfixTokens.Add(remainingOperator.ToString());
			}

			return lstPostfixTokens;
		}

		private double EvaluatePostfix(List<string> lstPostfixTokens)
		{
			Stack<double> stkEvaluationValues = new Stack<double>();

			foreach(string strPostfixToken in lstPostfixTokens)
			{
				if(double.TryParse(strPostfixToken, out double number))
				{
					stkEvaluationValues.Push(number);
				}
				else
				{
					double rightOperand = stkEvaluationValues.Pop();
					double leftOperand = stkEvaluationValues.Pop();

					switch(strPostfixToken)
					{
						case "+": stkEvaluationValues.Push(leftOperand + rightOperand); break;
						case "-": stkEvaluationValues.Push(leftOperand - rightOperand); break;
						case "*": stkEvaluationValues.Push(leftOperand * rightOperand); break;
						case "/": stkEvaluationValues.Push(leftOperand / rightOperand); break;
						default: throw new Exception("Unknown operator: " + strPostfixToken);
					}
				}
			}

			return stkEvaluationValues.Pop();
		}

		private bool IsOperator(char operatorChar)
		{
			return operatorChar == '+' || operatorChar == '-' || operatorChar == '*' || operatorChar == '/';
		}

		private int GetPrecedence(char operatorChar)
		{
			if(operatorChar == '+' || operatorChar == '-') return 1;
			if(operatorChar == '*' || operatorChar == '/') return 2;
			return 0;
		}
		#endregion
	}
}