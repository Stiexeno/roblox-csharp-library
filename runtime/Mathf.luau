-- Mathf — a System.Math-compatible facade over Luau's built-in `math`.
-- The matching C# stub (stubs/Mathf.cs) is for typechecking only; this
-- hand-written module is the real implementation the transpiler emits.
--
-- Constants mirror the C# `const` values exactly so a call site resolves
-- to the same number whether the transpiler inlines the const or reads
-- this field.

local Mathf = {}

Mathf.PI = 3.1415926535897931
Mathf.E = 2.7182818284590451
Mathf.Tau = 6.2831853071795862

function Mathf.Abs(x)
	return math.abs(x)
end

function Mathf.Sign(x)
	return math.sign(x)
end

function Mathf.Max(a, b)
	return math.max(a, b)
end

function Mathf.Min(a, b)
	return math.min(a, b)
end

function Mathf.Clamp(value, min, max)
	return math.clamp(value, min, max)
end

function Mathf.Floor(x)
	return math.floor(x)
end

function Mathf.Ceiling(x)
	return math.ceil(x)
end

function Mathf.Round(x)
	return math.round(x)
end

function Mathf.Truncate(x)
	if x < 0 then
		return math.ceil(x)
	end
	return math.floor(x)
end

function Mathf.Sqrt(x)
	return math.sqrt(x)
end

function Mathf.Pow(x, y)
	return math.pow(x, y)
end

function Mathf.Exp(x)
	return math.exp(x)
end

function Mathf.Log(x)
	return math.log(x)
end

function Mathf.Log10(x)
	return math.log10(x)
end

function Mathf.Log2(x)
	return math.log(x) / math.log(2)
end

function Mathf.Sin(x)
	return math.sin(x)
end

function Mathf.Cos(x)
	return math.cos(x)
end

function Mathf.Tan(x)
	return math.tan(x)
end

function Mathf.Asin(x)
	return math.asin(x)
end

function Mathf.Acos(x)
	return math.acos(x)
end

function Mathf.Atan(x)
	return math.atan(x)
end

function Mathf.Atan2(y, x)
	return math.atan2(y, x)
end

function Mathf.Sinh(x)
	return math.sinh(x)
end

function Mathf.Cosh(x)
	return math.cosh(x)
end

function Mathf.Tanh(x)
	return math.tanh(x)
end

return Mathf
