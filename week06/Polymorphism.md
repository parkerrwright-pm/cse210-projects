## What is polymorphism and why is it important?

Polymorphism lets you trigger specific behaviors using a single command. By allowing different classes to be treated as instances of the same general class. This is important because it increases code flexibility and reusability. Letting systems handle new object types without altering existing code.

## Provide an application of Polymorphism.

Like a payment processing system that defines a general payment interface with a way to support different methods like credit cards, Apple Pay and ACH seamlessly without the need to separate logic for each type.

## Use a code example of Polymorphism from the program you wrote. 

```csharp
Goal goal = _goals[choice - 1];

long earned = goal.RecordEvent();
```
