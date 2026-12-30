# Farm Management System

A small console app for running a farm: add animals and crops, feed them, harvest, sell what they produce and check how much money you've made. Written in C#.

## How to run it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/Isaac-Zimba-J/FarmMgt.git
cd FarmMgt
dotnet run
```

Name your farm, then choose from the menu by typing a number. `0` exits.

## Good to know

- Buy food before feeding your animals.
- Crops can only be harvested once they're ready. Grow them, or let some days pass.
- Animals are fed automatically while days pass, as long as there's food.
- You can run more than one farm (option 10).
- Nothing is saved when you close the app.

## More

- [Design notes](DESIGN.md): class hierarchy and design decisions
- [Sample output](SAMPLE_OUTPUT.md): a full example session
