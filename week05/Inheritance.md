
## What is inheritance and why is it important?
## Explain the meaning of Inheritance.
Inheritance is where a new class absorbs the properties and behaviors of an existing one.  

## Highlight a benefit of Inheritance.
Like a master template, inheritance simplifies maintenance by writing a main rule once in a base class, and the other class follow. It make code much easier to update and keeps it organized.

## Provide an application of Inheritance.
An example could be a Product Catalog with the base Product class handling common attributes like ID and price, while derived classes like Book or Electronics add specific details like author or specs.

## Use a code example of Inheritance from the program you wrote.
```csharp
public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base(
            "Breathing Activity",
            "This activity will help you relax by breathing in and out slowly.")
    {
    }
```

`: Activity` means `BreathingActivity` inherits from the base class `Activity`