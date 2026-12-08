// Base class
[<AbstractClass>]
type Shape() =
    abstract member Area: unit -> float

// Derived class: Circle
type Circle(radius: float) =
    inherit Shape()

    override this.Area() =
        3.14 * radius * radius

// Derived class: Rectangle
type Rectangle(length: float, width: float) =
    inherit Shape()

    override this.Area() =
        length * width

// Main program
[<EntryPoint>]
let main argv =

    let circle = Circle(5.0)
    let rectangle = Rectangle(10.0, 4.0)

    printfn "Circle Area: %f" (circle.Area())
    printfn "Rectangle Area: %f" (rectangle.Area())

    // Polymorphism
    let shapes: Shape list = [circle; rectangle]

    printfn "\nPolymorphism:"
    for shape in shapes do
        printfn "Area: %f" (shape.Area())

    0