-- Entry point for the Library plugin. Stateless utility modules; each is
-- required on demand. No DI bindings, no boot tail.

return {
	Mathf = require(script.Mathf),
}
