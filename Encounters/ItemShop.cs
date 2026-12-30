public class ItemShop : Encounter {

    int NUMTIER1ITEMS = 3;
    int NUMTIER2ITEMS = 1;

    List<(int, EquipmentItem)> ShopOffers; // Maps price to EquipmentItem

    public ItemShop() {
        this.name = "Item Shop";
        this.description = "Sells items.";
        // Init offers
        ShopOffers = new List<(int, EquipmentItem)>();
    }

    // This function contains the bulk of the Encounter code, where the player actually goes through it.
    public override void execute() {

        // Select tier 1 items from the pool:
        for(int i = 0; i < NUMTIER1ITEMS; i++)
        {
            EquipmentItem itemOffer = CurrentRun.getRandomItemFromPool(1, true); // For now, offered items are removed from the pool
            int itemPrice = getRandomItemPrice(itemOffer);
            Console.WriteLine("Added "+itemOffer.name+" to shop");
            ShopOffers.Add((itemPrice, itemOffer));
        }

        // Select tier 2 items from the pool:
        for(int i = 0; i < NUMTIER2ITEMS; i++)
        {
            EquipmentItem itemOffer = CurrentRun.getRandomItemFromPool(2, true); // For now, offered items are removed from the pool
            int itemPrice = getRandomItemPrice(itemOffer);
            Console.WriteLine("Added "+itemOffer.name+" to shop");
            ShopOffers.Add((itemPrice, itemOffer));
        }

        // Display the items on offer
        while(true) {
            Console.WriteLine(this.name + ":\t\t\tYou have $"+CurrentRun.Money);
            Console.WriteLine("View an item for purchase by entering its number, or exit:\n");
            
            // Display items
            int numOffers = 0;
            foreach(var entry in ShopOffers)
            {
                numOffers++;
                Console.WriteLine("\t[Item "+numOffers+"] "+"($"+entry.Item1+") "+entry.Item2.ToString()+"\n");
            }

            if(numOffers <= 0) {
                // No more offers left
                Console.WriteLine("Shop is empty. Exiting shop.");
                return;
            }

            Console.Write("\n> ");
            string? cmd = Console.ReadLine();
            if(cmd == null) continue;
            if(cmd.ToLower().Trim() == "exit" || cmd.ToLower().Trim() == "quit") {
                Console.WriteLine("");
                Console.WriteLine("Exiting shop.");
                return;
            }
            if(int.TryParse(cmd.ToLower().Trim(), out int selection)) {
                // If they entered a valid number, ask them if they wish to purchase:
                if(selection <= numOffers && selection > 0) {
                    var offer = ShopOffers[selection-1];
                    int price = offer.Item1;
                    EquipmentItem chosenItem = offer.Item2;
                    while(true) {
                        Console.WriteLine("Would you like to purchase "+chosenItem.name+" for "+price+"? [Y/N]\n");
                        Console.Write("\n> ");
                        string? cmd2 = Console.ReadLine();
                        if(cmd2 == null) continue;
                        if(cmd2.ToLower().Trim() == "n" || cmd2.ToLower().Trim() == "no") {
                            break;
                        }
                        if(cmd2.ToLower().Trim() == "y" || cmd2.ToLower().Trim() == "yes") {
                            if(CurrentRun.Money < price) {
                                Console.WriteLine("You cannot afford that!");
                                break;    
                            }
                            CurrentRun.Inventory.Add(chosenItem);
                            CurrentRun.Money -= price;
                            Console.WriteLine("Got "+chosenItem.name);
                            ShopOffers.Remove(offer);
                            break;
                        }

                    }
                }
                else {
                    Console.WriteLine("Must enter a number between 1 and "+numOffers+".\n");
                }
            }
            else {
                Console.WriteLine("Must enter a number between 1 and "+numOffers+", or 'exit' to leave the shop.\n");
            }
        }
    }

    // Generate a random price based on the given item tier.
    public int getRandomItemPrice(EquipmentItem item) {
        switch(item.tier)
        {
            case 1:
                return CurrentRun.rng.Next(CurrentRun.minTier1ItemPrice, CurrentRun.maxTier1ItemPrice+1);
            case 2:
                return CurrentRun.rng.Next(CurrentRun.minTier2ItemPrice, CurrentRun.maxTier2ItemPrice+1);
            case 3:
                return CurrentRun.rng.Next(CurrentRun.minTier3ItemPrice, CurrentRun.maxTier3ItemPrice+1);
            default:
                Console.WriteLine("ERROR: item has unexpected tier "+item.tier+"!");
                return 9999;
        }
    }
}