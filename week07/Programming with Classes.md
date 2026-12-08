## Abstraction

I think of abstraction as focusing on what an object can do while hiding the details of how it does it. In my resume program, I loop through the jobs and call `DisplayJob()` on each one. The calling code doesn’t have to manage the details of displaying a job; it just uses the method. Abstraction makes the program easier to work with because the internal implementation can change without requiring changes everywhere that uses it. It also gives different parts of a program a clear, way to interact.

## Encapsulation

Encapsulation means keeping data and the behavior that uses it together, while controlling how other code can access that data. In my scripture program, the `Word` class keeps `_text` and `_isHidden` private and provides methods such as `Hide()` and `GetDisplayText()`. Other parts of the program use those methods instead of changing the word’s state directly. This helps protect the object from unintended changes. It also means I can change how a word is stored or displayed without changing all the code that uses `Word`.

## Inheritance

Inheritance lets a specialized class reuse common data and behavior from a more general base class. In my exercise tracking program, `Running`, `Cycling`, and `Swimming` derive from `Activity`. The base class contains shared information like the date and activity duration, while each derived class stores its own specific information, such as running distance, cycling speed, or swimming laps. This avoids repeating shared code. If another activity is added later, the common structure can be reused and implement only what is specific to that activity.

## Polymorphism

Polymorphism lets me use a shared type or method while allowing the specific object to determine what behavior occurs. In my Eternal Quest program, I can store different goal types as `Goal` objects and call `RecordEvent()` on the selected goal. The specific goal class provides its own implementation of that method. This keeps the code that records an event from needing separate logic for every goal type. If a new kind of goal is added, it can provide its own behavior while still working with the same general goal-handling code.