# Design notes

## Class hierarchy

```
ISellable
├── FarmEntity (abstract): Id, Name, stock, history, Produce()
│   ├── Animal (abstract): Feed(), MakeSound(), CollectProduct()
│   │   ├── Cow         → Milk
│   │   ├── Chicken     → Eggs
│   │   └── Sheep       → Wool
│   └── Crop (abstract): Grow(), Harvest()
│       ├── Wheat       → Grain
│       ├── Corn        → CornCobs
│       └── Vegetables  → Mixed Vegetables
└── Product: an amount of one product type

Exception
└── FarmException (abstract)
    ├── InsufficientFoodException
    ├── CropNotMatureException
    ├── InvalidQuantityException
    └── EntityNotFoundException
```

## OOP structure

- **Abstraction:** `FarmEntity`, `Animal` and `Crop` hold shared behaviour and leave the specifics to subclasses.
- **Inheritance:** each animal and crop supplies only what differs, such as appetite, growing time or yield.
- **Polymorphism:** `Produce()`, `MakeSound()`, `PassDay()` and `Status` are overridden, so farms and reports can treat every entity alike. `Grow()` is also overloaded to take a number of days.
- **Encapsulation:** fields are private. Feed amounts, plot counts, names, sale quantities and harvest timing are validated, and lists are exposed as read-only.
- **Interface:** `ISellable` (the assignment's `Sellable`, named by C# convention) is implemented by `FarmEntity` and `Product`.
- **Composition:** each entity owns its product stock and its list of `Action` records (type, date, quantity). A farm owns its animals, crops, food store, calendar and transactions.

## Design decisions

- **`Produce()` only reports** what an entity would yield now. `CollectProduct()` and `Harvest()` are what change state, so calling `Produce()` never loses a product.
- **Selling an entity** means selling its stocked product, not the animal or field itself.
- **Failed operations change nothing.** For example, feeding checks the food store before the animal's totals change.
- **One common exception base** lets the menu report any farm error and carry on. During day simulation, a hungry animal is logged as a warning and the simulation continues.
- **`ProductType` is a closed set** of instances holding each product's unit, price and handling cost.
- **Actions** include `Collect` and `Grow` in addition to the required `Feed`, `Harvest` and `Sell`.
- **Sheep** need 8 units of feed per kg of wool, so leftover feed carries over to the next day.
- **Vegetables** lose yield for each day they are left unharvested after maturing.
- **Profit** per unit is selling price less handling cost. Net profit also subtracts food bought.
