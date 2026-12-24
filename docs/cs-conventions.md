# C# conventions

Follow standard Unity C# naming conventions and best practices:
- All code must be written in **English** and descriptive.
- **Classes, Structs, Enums, Interfaces, Methods, Properties, and Events:** `PascalCase` (prefix interfaces with `I`, e.g., `IDamageable`).
- **Local Variables, Private Fields & Method Parameters:** `camelCase` (e.g., `int currentScore`).
- **Serialized Fields:** Prefer `[SerializeField] private` over `public` fields for Inspector exposure (e.g., `[SerializeField] private int maxHealth;`).
- **Constants & Static Readonly Fields:** `UPPER_SNAKE_CASE` (e.g., `private const int MAX_HEALTH = 100;`).
- **Test Methods:** `MethodName_StateUnderTest_ExpectedBehavior` (e.g., `CalculateDamage_HullIsWeak_ReturnsDoubleDamage`). Update test method names when the tested method name changes.
- **Formatting:**
	- Use Allman style braces (opening brace on a new line).
	- Separate different methods, as well as groups of fields and properties, with blank lines.
	- Always leave a blank line at the end of the file.

### Example
- ✅ Right:
```csharp
public class AirshipController : MonoBehaviour
{
	[SerializeField] private float maxSpeed = 10f;
	[SerializeField] private float maxAltitude = 100f;

	public float Speed { get; private set; }
	public float Altitude { get; private set; }

	private const string SPEED_PARAM = "Speed";
	private const string ALTITUDE_PARAM = "Altitude";

	private void Update()
	{
		HandleMovement();
	}

	private void HandleMovement()
	{
		// Movement logic here
	}

	public void SetSpeed(float speed)
	{
		// Speed logic here
	}
}

```
- ❌ Wrong:
```
public class airship_controller : MonoBehaviour
{
	public float MaxSpeed = 10f;
	private const string sp = "Speed";
	public float speed { get; private set; }
	[SerializeField] private float _maxAltitude = 100f;
	public double a { get; private set; }
	private const string altitude_param = "Altitude";

	public void set_speed(float x)
	{
		// Speed logic here
	}

	private void Update()
	{
		HandleMovement();
	}

	private void handleMovement()
	{
		// Movement logic here
	}
}
```
