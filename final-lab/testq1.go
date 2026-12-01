package main

import "fmt"

//Book structure
type Book struct {
	Title  string
	Price  float64
	Copies int
}
// Value
func (b Book) TotalValue() float64 {
	return b.Price * float64(b.Copies)
}
// Pointer
func (b *Book) ApplyDiscount(percent float64) {
	b.Price = b.Price - (b.Price * percent / 100)
}
func main() {
	book1 := Book{"Go Program", 500, 10}
	book2 := Book{"Python progra", 400, 5}

// Print total
	fmt.Println("Book 1:", book1.Title)
	fmt.Println("Total Value:", book1.TotalValue())

	fmt.Println("\nBook 2:", book2.Title)
	fmt.Println("Total Value:", book2.TotalValue())
// Apply 10% discount on first book
	book1.ApplyDiscount(10)

	fmt.Println("\nAfter 10% Discount:")
	fmt.Println("New Price:", book1.Price)
	fmt.Println("New Total Value:", book1.TotalValue())
}