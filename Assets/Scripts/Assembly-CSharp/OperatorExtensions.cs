public static class OperatorExtensions
{
	public static string String(this Operator op)
	{
		return op switch
		{
			Operator.Addition => "+", 
			Operator.Subtraction => "-", 
			Operator.Multiplication => "X", 
			Operator.Division => "÷", 
			_ => "WHAT THE HECK DID YOU DO?!?!?!", 
		};
	}

	public static int Length(this Operator op)
	{
		return 4;
	}
}
