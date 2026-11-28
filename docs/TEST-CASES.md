# Test Cases

Run these on the presentation laptop before the demo. Mark Pass/Fail and note the date. Start with a **fresh database** if you want the exact numbers: in SQL Server Object Explorer, delete `FossCoffeeDB`, then run the app again.

| # | Module | Steps | Expected result | Pass? |
|---|---|---|---|---|
| 1 | Setup | Run the app on a PC that has never run it | Login screen appears; `FossCoffeeDB` exists with 10 tables | |
| 2 | Login | Sign in as `admin` / `wrongpass` | "Incorrect username or password." Password box clears | |
| 3 | Login | Sign in as `admin` / `demo1234` | Overview opens; sidebar shows all 8 pages | |
| 4 | Roles | Sign out, sign in as `cashier` | Only New order, Transactions, Account are visible | |
| 5 | POS | Search "mocha" | Only drinks with "mocha" in the name show | |
| 6 | POS | Filter category "Hot Brew" | Only Hot Brew shows; its only size is Solo ₱39 | |
| 7 | POS | Iced Mocha · Grande · Coffee Jelly · qty 2 | Preview and cart show ₱128.00 | |
| 8 | POS | Add Strawberry · Buy 1 Take 1 · qty 1 | Total ₱187.00, "3 item(s) · 4 cup(s)" | |
| 9 | POS | Select a cart line, press + then − then Remove | Quantity and total update; line is removed | |
| 10 | POS | Press Complete order with an empty cart | Button is disabled / warning shown, nothing saved | |
| 11 | Checkout | Rebuild the order from #7–8 and complete it | Transactions opens and shows the receipt: subtotal ₱157, add-ons ₱30, total ₱187 | |
| 12 | Inventory | Open Inventory | 16 oz Cups 298, 12 oz Cups 298, Dome Lids 596, Straws 596 | |
| 13 | Persistence | Close the app completely and open it again | Sale from #11 is still in Transactions; stock from #12 unchanged | |
| 14 | Inventory | Edit "12 oz Cups" → quantity 1, save; try selling 1 Buy 1 Take 1 | Checkout is blocked: "Not enough 12 oz Cups in stock…"; nothing is saved | |
| 15 | Inventory | Restock 12 oz Cups by 100 | Quantity becomes 101; row is no longer highlighted | |
| 16 | Inventory | Add supply "Caramel Syrup", L, 2, reorder 3 | New row appears highlighted as Low stock; Overview lists it | |
| 17 | Inventory | Delete "Caramel Syrup" (confirm Yes) | Row disappears | |
| 18 | Expenses | Add ₱30 "Ice" today | Row appears; Overview shows Expenses today ₱30 | |
| 19 | Expenses | Try amount 0 or empty category | Warning shown; dialog stays open | |
| 20 | Expenses | Edit the ₱30 expense to ₱40, then delete it | Grid and reports update each time | |
| 21 | Reports | Today | Gross ₱187, Expenses as recorded, Profit = Gross − Expenses | |
| 22 | Reports | Custom range with end before start | Warning "End date must be on or after the start date." | |
| 23 | Reports | Export CSV | File opens in Excel with daily rows and totals | |
| 24 | Menu | Change Iced Mocha Grande to ₱55 | POS shows the new price; the old receipt from #11 still shows ₱49 | |
| 25 | Menu | Uncheck Available for Iced Mocha | It disappears from the POS menu | |
| 26 | Menu | Add drink "Spanish Latte" in Cold Brew | Appears in POS with Grande / Eiffel / Buy 1 Take 1 | |
| 27 | Menu | Add a second "Spanish Latte" in Cold Brew | Warning: a drink with that name already exists | |
| 28 | Account | Change password with wrong current password | Warning; password unchanged | |
| 29 | Account | Change cashier password to a new 8+ character one | Sign out and sign in with the new password works | |
| 30 | Receipt | Open any receipt → Save as TXT / Print | TXT file saved; print dialog opens | |
