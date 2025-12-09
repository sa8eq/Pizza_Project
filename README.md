# Pizza Order System 🍕

A Windows Forms application built with C# that allows users to customize and place pizza orders with real-time price calculation.

## Features

### Pizza Customization
- **Size Selection**: Choose from Small, Medium, or Large pizzas
- **Toppings**: Select from 6 different toppings:
  - Extra Cheese
  - Mushrooms
  - Tomatoes
  - Onion
  - Olives
  - Green Peppers
- **Crust Type**: Choose between Thin Crust or Thick Crust
- **Dining Option**: Select Dine In or Take Away

### Real-Time Updates
- Live price calculation as you customize your order
- Order summary display showing:
  - Selected size
  - Chosen toppings (formatted with line breaks for readability)
  - Crust type
  - Dining preference
  - Total price

### Order Management
- **Place Order**: Confirm and submit your order with a confirmation dialog
- **Reset**: Clear all selections and start a new order
- Form controls are disabled after order placement to prevent modifications

## Getting Started

### Prerequisites
- Visual Studio 2019 or later
- .NET Framework 4.7.2 or higher
- Windows OS

### Installation

1. Clone the repository:
```bash
git clone https://github.com/yourusername/pizza-project.git
```

2. Open the solution file `Pizza_Project.sln` in Visual Studio

3. Build the solution (Ctrl + Shift + B)

4. Run the application (F5)

## Usage

1. **Select Pizza Size**: Click on one of the size radio buttons (Small/Medium/Large)

2. **Add Toppings**: Check the boxes for desired toppings (multiple selections allowed)

3. **Choose Crust Type**: Select either Thin Crust or Thick Crust

4. **Select Dining Option**: Choose Dine In or Take Away

5. **Review Order**: Check the order summary panel on the right side showing:
   - Size
   - Toppings list
   - Crust type
   - Where to eat
   - Total price

6. **Place Order**: Click the "Place Order" button and confirm in the dialog

7. **Reset**: Click the "Reset" button to start a new order

## Project Structure

```
Pizza_Project/
│
├── Form1.cs                 # Main form logic
├── Form1.Designer.cs        # Form UI design (auto-generated)
├── Program.cs              # Application entry point
└── README.md               # This file
```

## Key Methods

- `CalculateSizePrice()`: Returns the price based on selected pizza size
- `CalculateToppingsPrice()`: Calculates total cost of selected toppings
- `CalculateCrustTypePrice()`: Returns the price for selected crust type
- `CalculateTotalPrice()`: Sums up all components for final price
- `UpdateToppings()`: Updates the toppings display with formatting
- `UpdateSize()`: Updates size display and recalculates price
- `UpdateCrustType()`: Updates crust type display and recalculates price

## Configuration

Prices are stored in the `Tag` property of each control. To modify prices:
1. Open Form1 in Design view
2. Select the control (radio button or checkbox)
3. Set the `Tag` property to the desired price value

## Screenshots

*Add screenshots of your application here*

## Future Enhancements

- [ ] Add delivery option
- [ ] Implement order history
- [ ] Add promotional codes/discounts
- [ ] Export order receipt
- [ ] Multiple pizza orders in one transaction
- [ ] Save/load order templates

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Author

Your Name - [Your GitHub Profile](https://github.com/yourusername)

## Acknowledgments

- Built as a learning project for Windows Forms development
- Inspired by real-world pizza ordering systems
