// (a) Functio applies another function twice
let applyTwice f x =
    f (f x)

let result1 = applyTwice (fun x -> x * 3) 5

printfn "Apply Twice Result: %d" result1


// (b) Curried function and partial app
let add x y = x + y

let addTen = add 10

let numbers = [1; 2; 3]

let result2 = List.map addTen numbers

printfn "Add Ten Result: %A" result2


// (c) Pipe operator
let result3 =
    [1 .. 6]
    |> List.filter (fun x -> x % 2 <> 0)
    |> List.map (fun x -> x * x)
    |> List.sum

printfn "Sum of Odd Squares: %d" result3