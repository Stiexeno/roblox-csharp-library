using RobloxCSharp.RobloxApi;

// Binding for Luau's built-in `math` library. C#'s System.Math is NOT
// lowered by the transpiler — `System.Math.Sqrt(x)` passes through verbatim
// and explodes at runtime ("attempt to index nil with 'Math'"). This stub
// is named to match the Luau global exactly: marked [RobloxBuiltin], the
// transpiler emits no require() for it, so `math.sqrt(x)` at a call site
// resolves to the engine's real `math.sqrt` with zero indirection.
//
// Constraints this shape works around:
//   - Method names MUST equal the Luau function name 1:1 (the binding is by
//     name). So overloaded Luau functions (random/log/max/min/noise) are
//     exposed at a SINGLE arity; pick the common one and compose for the rest.
//   - Constants are auto-properties { get; } — an expression-bodied getter
//     would lower to a method call `math:pi()` instead of the field `math.pi`.
//   - The bodies (`=> 0`) are dead: they only satisfy the C# compiler and are
//     never emitted at call sites. A stub `math.luau` module is produced and
//     never required — harmless.
//
// No namespace: the binding resolves by the bare type name `math`, and a
// global-namespace stub keeps call sites as `math.x` everywhere without a using.
[RobloxBuiltin]
public static class math
{
	// Constants — auto-properties emit a field read (`math.pi`), not a call.
	public static double pi { get; }
	public static double huge { get; }

	// Rounding / sign.
	public static double abs(double x) => 0;
	public static double ceil(double x) => 0;
	public static double floor(double x) => 0;
	public static double round(double x) => 0;
	public static double sign(double x) => 0;

	// Powers, roots, exponentials, logarithms.
	public static double sqrt(double x) => 0;
	public static double pow(double x, double y) => 0;
	public static double exp(double x) => 0;
	public static double log(double x) => 0;     // natural log; Luau's optional base arg is not exposed (no overloads)
	public static double log10(double x) => 0;

	// Trigonometry (radians).
	public static double sin(double x) => 0;
	public static double cos(double x) => 0;
	public static double tan(double x) => 0;
	public static double asin(double x) => 0;
	public static double acos(double x) => 0;
	public static double atan(double x) => 0;
	public static double atan2(double y, double x) => 0;
	public static double sinh(double x) => 0;
	public static double cosh(double x) => 0;
	public static double tanh(double x) => 0;

	// Angle conversion.
	public static double rad(double degrees) => 0;
	public static double deg(double radians) => 0;

	// Range helpers. max/min are exposed at 2-arity (Luau's are variadic);
	// nest calls for more operands.
	public static double max(double a, double b) => 0;
	public static double min(double a, double b) => 0;
	public static double clamp(double value, double min, double max) => 0;
	public static double fmod(double x, double y) => 0;
	public static double ldexp(double mantissa, double exponent) => 0;

	// Perlin noise (3-arg form; Luau also accepts 1-2 args — not exposed).
	public static double noise(double x, double y, double z) => 0;

	// RNG. Exposed as the inclusive integer-range form (the common game use);
	// `math.random()`'s 0..1 form is unavailable here (no overloads) — for
	// seeded/uniform streams prefer a dedicated Random abstraction.
	public static int random(int min, int max) => 0;
	public static void randomseed(int seed) { }
}
