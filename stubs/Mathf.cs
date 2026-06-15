// Concrete impl is hand-written Lua under runtime/Mathf.luau.
// This C# stub exists so user code typechecks; the bodies never run.
//
// A System.Math-compatible surface that runs on Luau's `math` global.
// Use it as `Mathf.Sqrt(x)`, `Mathf.PI`, etc. — `System.Math` itself is
// not lowered by the transpiler.
//
// Why `Mathf`, not `Math`: the transpiler case-collapses the token `Math.X`
// onto the Luau `math` global (see the RobloxApi `math` stub), silently
// bypassing this wrapper and breaking non-Luau-named members (Ceiling,
// Truncate, E). `Mathf` doesn't collide, so every call routes here.
//
// Single-arity only — the transpiler has no overloads, so System.Math's
// int/long/Log(x,base) overloads are not mirrored; everything is double.
public static class Mathf
{
	public const double PI = 3.1415926535897931;
	public const double E = 2.7182818284590451;
	public const double Tau = 6.2831853071795862;

	public static double Abs(double x) => default;
	public static int Sign(double x) => default;
	public static double Max(double a, double b) => default;
	public static double Min(double a, double b) => default;
	public static double Clamp(double value, double min, double max) => default;

	public static double Floor(double x) => default;
	public static double Ceiling(double x) => default;
	public static double Round(double x) => default;
	public static double Truncate(double x) => default;

	public static double Sqrt(double x) => default;
	public static double Pow(double x, double y) => default;
	public static double Exp(double x) => default;
	public static double Log(double x) => default;
	public static double Log10(double x) => default;
	public static double Log2(double x) => default;

	public static double Sin(double x) => default;
	public static double Cos(double x) => default;
	public static double Tan(double x) => default;
	public static double Asin(double x) => default;
	public static double Acos(double x) => default;
	public static double Atan(double x) => default;
	public static double Atan2(double y, double x) => default;
	public static double Sinh(double x) => default;
	public static double Cosh(double x) => default;
	public static double Tanh(double x) => default;
}
