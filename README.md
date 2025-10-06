# 🏦 Banking System Application

A professional console-based banking application built with C# that simulates real banking operations with realistic user experience features.

## ✨ Features

### 🔐 Account Management
- **Dynamic Account Creation** - Users provide their name, system generates unique 5-digit account numbers
- **Input Validation** - Robust validation for all user inputs with helpful error messages
- **Professional User Experience** - Realistic processing delays that simulate actual banking systems

### 💰 Banking Operations
- **Secure Deposits** - Add funds to account with transaction validation
- **Safe Withdrawals** - Withdraw funds with balance verification and overdraft protection
- **Account Balance Inquiry** - View current balance and account information
- **Transaction Processing** - Realistic delays for all financial operations

### 🏗️ Professional Architecture
- **Separation of Concerns** - Clean architecture with separate classes for business logic and user interface
- **Object-Oriented Design** - Proper encapsulation and abstraction
- **Static UI Class** - Reusable interface components
- **Input Validation** - Comprehensive error handling and user feedback

## 🚀 How to Run

### Prerequisites
- .NET 8.0 or higher
- Visual Studio, VS Code, or any C# compatible IDE

### Running the Application
```bash
# Clone the repository
git clone https://github.com/YOUR-USERNAME/BankingSystem.git

# Navigate to project directory
cd BankingSystem

# Run the application
dotnet run
```

## 🎮 User Experience

### Account Creation Flow
```
=== Create New Bank Account ===
Enter your full name: John Doe
Processing your account information...
Generating account number...

Account created successfully for John Doe!
Your assigned account number is: 47382
Press any key to continue to the main menu...
```

### Banking Operations
```
=== Main Menu ===
1. Check Balance
2. Make Deposit
3. Withdraw Funds
4. Exit Menu

Choose an option 1-3.
```

## 🛠️ Technical Implementation

### Project Structure
```
BankingSystem/
├── BankAccount.cs      # Core business logic and data model
├── UserInterface.cs    # Console UI and user interaction
├── Program.cs          # Application entry point
└── README.md          # Project documentation
```

### Key Classes

#### `BankAccount` Class
- Encapsulates account data (name, number, balance)
- Implements deposit and withdrawal business logic
- Provides property accessors for account information
- Handles transaction validation

#### `UserInterface` Static Class
- Manages all console interactions
- Handles account creation with validation
- Processes user menu selections
- Provides realistic processing delays
- Implements input validation and error handling

#### `Program` Class
- Clean application entry point
- Minimal responsibility - delegates to UserInterface

## 🎯 Learning Objectives Demonstrated

- **Object-Oriented Programming** - Classes, encapsulation, properties
- **Separation of Concerns** - Business logic separated from UI
- **Input Validation** - Robust user input handling
- **Error Handling** - Graceful handling of invalid operations
- **User Experience Design** - Realistic delays and feedback
- **Code Organization** - Clean, maintainable project structure

## 🌟 Professional Features

- **Realistic Processing Delays** - Simulates actual banking system response times
- **Comprehensive Input Validation** - Handles edge cases and user errors
- **Professional Error Messages** - Clear, helpful feedback for users
- **Clean Code Architecture** - Follows SOLID principles
- **Industry-Standard Practices** - Professional naming conventions and code organization

## 🔮 Future Enhancements

- [ ] Multiple account support
- [ ] Transaction history
- [ ] Data persistence (file/database storage)
- [ ] Account authentication (PIN/Password)
- [ ] Transfer between accounts
- [ ] Interest calculation
- [ ] Account types (Checking, Savings, etc.)

## 📝 License

This project is open source and available under the [MIT License](LICENSE).

## 👨‍💻 Author

**David Echevarria**  
*Software Developer*

---
*Built with C# .NET 8.0 | Demonstrates professional software development practices*