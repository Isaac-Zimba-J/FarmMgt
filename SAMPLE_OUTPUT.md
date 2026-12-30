# Sample output

From a real run. The menu is shown once and left out afterwards. The run covers adding animals and crops, feeding (including with no food), growing, harvesting (including too early), selling (including more than is in stock), simulating days and the farm report.

```text
=== Farm Management System ===
Name your farm: Sunny Acres

--- Sunny Acres | 2026-12-30 | Food: 0 ---
 1. Add animal            7. Sell products
 2. Add crop              8. Simulate days passing
 3. Buy food              9. Farm report
 4. Feed animal          10. Manage farms
 5. Grow crop            11. Hear the animals
 6. Harvest crop          0. Exit
Choose an option: 1
1. Cow  2. Chicken  3. Sheep: 1
Name: Bella
Moo! Bella joined the farm with ID 1.

--- Sunny Acres | 2026-12-30 | Food: 0 ---
Choose an option: 1
1. Cow  2. Chicken  3. Sheep: 2
Name: Coco
Cluck cluck! Coco joined the farm with ID 2.

--- Sunny Acres | 2026-12-30 | Food: 0 ---
Choose an option: 1
1. Cow  2. Chicken  3. Sheep: 3
Name: Dolly
Baa! Dolly joined the farm with ID 3.

--- Sunny Acres | 2026-12-30 | Food: 0 ---
Choose an option: 2
1. Wheat  2. Corn  3. Vegetables: 1
Field name: North Field
Number of plots: 2
North Field planted with ID 4. Ready in 10 days.

--- Sunny Acres | 2026-12-30 | Food: 0 ---
Choose an option: 2
1. Wheat  2. Corn  3. Vegetables: 3
Field name: Patch
Number of plots: 1
Patch planted with ID 5. Ready in 5 days.

--- Sunny Acres | 2026-12-30 | Food: 0 ---
Choose an option: 4
[1] Cow        Bella          Eaten today: 0/10        Stock: 0 litres of Milk
[2] Chicken    Coco           Eaten today: 0/2         Stock: 0 Eggs
[3] Sheep      Dolly          Eaten today: 0/4         Stock: 0 kg of Wool
Animal ID: 1
Amount (can eat 10 more today): 10
Error: Not enough food: 10 units needed, only 0 in store.

--- Sunny Acres | 2026-12-30 | Food: 0 ---
Choose an option: 3
Units of food to buy: 100
Bought for $25.00.

--- Sunny Acres | 2026-12-30 | Food: 100 ---
Choose an option: 4
[1] Cow        Bella          Eaten today: 0/10        Stock: 0 litres of Milk
[2] Chicken    Coco           Eaten today: 0/2         Stock: 0 Eggs
[3] Sheep      Dolly          Eaten today: 0/4         Stock: 0 kg of Wool
Animal ID: 1
Amount (can eat 10 more today): 10
Moo! Bella has been fed.
Collected 20 litres of Milk.

--- Sunny Acres | 2026-12-30 | Food: 90 ---
Choose an option: 4
[1] Cow        Bella          Eaten today: 10/10       Stock: 20 litres of Milk
[2] Chicken    Coco           Eaten today: 0/2         Stock: 0 Eggs
[3] Sheep      Dolly          Eaten today: 0/4         Stock: 0 kg of Wool
Animal ID: 2
Amount (can eat 2 more today): 2
Cluck cluck! Coco has been fed.
Collected 2 Eggs.

--- Sunny Acres | 2026-12-30 | Food: 88 ---
Choose an option: 6
[4] Wheat      North Field    Day 0/10, 2 plot(s)      Stock: 0 kg of Grain
[5] Vegetables Patch          Day 0/5, 1 plot(s)       Stock: 0 kg of Mixed Vegetables
Crop ID: 4
Error: North Field is not ready to harvest: 10 more day(s) of growth needed.

--- Sunny Acres | 2026-12-30 | Food: 88 ---
Choose an option: 5
[4] Wheat      North Field    Day 0/10, 2 plot(s)      Stock: 0 kg of Grain
[5] Vegetables Patch          Day 0/5, 1 plot(s)       Stock: 0 kg of Mixed Vegetables
Crop ID: 5
Days of growth: 5
[5] Vegetables Patch          READY, 1 plot(s)         Stock: 0 kg of Mixed Vegetables

--- Sunny Acres | 2026-12-30 | Food: 88 ---
Choose an option: 6
[4] Wheat      North Field    Day 0/10, 2 plot(s)      Stock: 0 kg of Grain
[5] Vegetables Patch          READY, 1 plot(s)         Stock: 0 kg of Mixed Vegetables
Crop ID: 5
Harvested 20 kg of Mixed Vegetables. The field has been replanted.

--- Sunny Acres | 2026-12-30 | Food: 88 ---
Choose an option: 7
[1] Cow        Bella          Eaten today: 10/10       Stock: 20 litres of Milk
[2] Chicken    Coco           Eaten today: 2/2         Stock: 2 Eggs
[3] Sheep      Dolly          Eaten today: 0/4         Stock: 0 kg of Wool
[4] Wheat      North Field    Day 0/10, 2 plot(s)      Stock: 0 kg of Grain
[5] Vegetables Patch          Day 0/5, 1 plot(s)       Stock: 20 kg of Mixed Vegetables
Sell products from ID: 1
Quantity (20 in stock): 20
Sold! Profit: $22.00

--- Sunny Acres | 2026-12-30 | Food: 88 ---
Choose an option: 7
[1] Cow        Bella          Eaten today: 10/10       Stock: 0 litres of Milk
[2] Chicken    Coco           Eaten today: 2/2         Stock: 2 Eggs
[3] Sheep      Dolly          Eaten today: 0/4         Stock: 0 kg of Wool
[4] Wheat      North Field    Day 0/10, 2 plot(s)      Stock: 0 kg of Grain
[5] Vegetables Patch          Day 0/5, 1 plot(s)       Stock: 20 kg of Mixed Vegetables
Sell products from ID: 5
Quantity (20 in stock): 20
Sold! Profit: $30.00

--- Sunny Acres | 2026-12-30 | Food: 88 ---
Choose an option: 7
[1] Cow        Bella          Eaten today: 10/10       Stock: 0 litres of Milk
[2] Chicken    Coco           Eaten today: 2/2         Stock: 2 Eggs
[3] Sheep      Dolly          Eaten today: 0/4         Stock: 0 kg of Wool
[4] Wheat      North Field    Day 0/10, 2 plot(s)      Stock: 0 kg of Grain
[5] Vegetables Patch          Day 0/5, 1 plot(s)       Stock: 0 kg of Mixed Vegetables
Sell products from ID: 4
Quantity (0 in stock): 10
Error: Cannot sell 10: only 0 kg of Grain in stock.

--- Sunny Acres | 2026-12-30 | Food: 88 ---
Choose an option: 8
Days to simulate: 3
2026-12-30  Bella was already full.
2026-12-30  Coco was already full.
2026-12-30  Dolly ate 4 unit(s).
2026-12-31  Bella ate 10 unit(s) and gave 20 litres of Milk.
2026-12-31  Coco ate 2 unit(s) and gave 2 Eggs.
2026-12-31  Dolly ate 4 unit(s) and gave 1 kg of Wool.
2027-01-01  Bella ate 10 unit(s) and gave 20 litres of Milk.
2027-01-01  Coco ate 2 unit(s) and gave 2 Eggs.
2027-01-01  Dolly ate 4 unit(s).
It is now 2027-01-02. Crops:
[4] Wheat      North Field    Day 3/10, 2 plot(s)      Stock: 0 kg of Grain
[5] Vegetables Patch          Day 3/5, 1 plot(s)       Stock: 0 kg of Mixed Vegetables

--- Sunny Acres | 2027-01-02 | Food: 52 ---
Choose an option: 9

========== FARM REPORT: Sunny Acres ==========
Date: 2027-01-02   Food in store: 52 units

--- Animals ---
[1] Cow        Bella          Eaten today: 0/10        Stock: 40 litres of Milk
      2026-12-30  Feed     x10
      2026-12-30  Collect  x20
      2026-12-30  Sell     x20
      2026-12-31  Feed     x10
      2026-12-31  Collect  x20
      2027-01-01  Feed     x10
      2027-01-01  Collect  x20
[2] Chicken    Coco           Eaten today: 0/2         Stock: 6 Eggs
      2026-12-30  Feed     x2
      2026-12-30  Collect  x2
      2026-12-31  Feed     x2
      2026-12-31  Collect  x2
      2027-01-01  Feed     x2
      2027-01-01  Collect  x2
[3] Sheep      Dolly          Eaten today: 0/4         Stock: 1 kg of Wool
      2026-12-30  Feed     x4
      2026-12-31  Feed     x4
      2026-12-31  Collect  x1
      2027-01-01  Feed     x4

--- Crops ---
[4] Wheat      North Field    Day 3/10, 2 plot(s)      Stock: 0 kg of Grain
[5] Vegetables Patch          Day 3/5, 1 plot(s)       Stock: 0 kg of Mixed Vegetables
      2026-12-30  Grow     x5
      2026-12-30  Harvest  x20
      2026-12-30  Sell     x20

--- Transactions ---
2026-12-30  Bella          sold 20 litres of Milk, profit $22.00
2026-12-30  Patch          sold 20 kg of Mixed Vegetables, profit $30.00

--- Money ---
Profit from sales: $52.00
Spent on food:     $25.00
Net profit:        $27.00

--- Sunny Acres | 2027-01-02 | Food: 52 ---
Choose an option: 0
Goodbye!
```
