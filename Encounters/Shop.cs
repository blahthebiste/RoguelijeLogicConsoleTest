public class Shop : Encounter {

    List<EquipmentItem> offeredItems;
    ActionCard? offeredCard;
    Modifier? offeredModifier;
    int minTier1ItemPrice = 50;
    int maxTier1ItemPrice = 90;
    int minTier2ItemPrice = 190;
    int maxTier2ItemPrice = 250;
    int minTier3ItemPrice = 360;
    int maxTier3ItemPrice = 740;
    int cardPrice;
    int minBasicCardPrice = 1;
    int minAdvancedCardPrice = 25;
    int maxBasicCardPrice = 9;
    int maxAdvancedCardPrice = 55;
    int modifierPrice;
    int minModifierPrice = 20;
    int maxModifierPrice = 40;
    List<int> ItemPriceList;

    Dictionary<int, object> ShopOffers;

    public Shop() {
        this.name = "Shop";
        this.description = "Purchase items, cards, and modifiers.";
        // Init offers
        offeredItems = new List<EquipmentItem>();
        ItemPriceList = new List<int>();
        ShopOffers = new Dictionary<int, object>();
    }

    // This function contains the bulk of the Encounter code, where the player actually goes through it.
    public override void execute() {
        // Shuffle the pools
        CurrentRun.Shuffle(CurrentRun.DraftableCardPool);
        // TODO: CurrentRun.Shuffle(CurrentRun.ModifierPool);
        // CurrentRun.DraftableCardPool[0] is our offered card
        
        // Generate 3 items. getRandomItemFromPool always gives us an item, even if the pool was exhausted (Rubber Duck)
        while(offeredItems.Count < 3) {
            EquipmentItem itemOffer = CurrentRun.getRandomItemFromPool(1, true); // For now, offered items are removed from the pool
            if(itemOffer.price != null) {
                ItemPriceList.Add(itemOffer.price.GetValueOrDefault()); // Price is not null, but have to convert anyways (grr)
            }
            else
            {
                // For null prices, just use default values:
                int itemPrice = getRandomItemPrice(itemOffer);
                ItemPriceList.Add(itemPrice);
            }
            offeredItems.Add(itemOffer);
            Console.WriteLine("Added "+itemOffer.name+" to shop");
        }

        // Select offered card
        offeredCard = CurrentRun.DraftableCardPool[0];
        cardPrice = getRandomCardPrice(offeredCard);
        Console.WriteLine("Added "+offeredCard.name+" to shop");

        // Select offered Modifier:
        CurrentRun.Shuffle(CurrentRun.ModifierPool);
        offeredModifier = CurrentRun.ModifierPool[0];
        modifierPrice = getRandomModifierPrice(offeredModifier);
        Console.WriteLine("Added "+offeredModifier.name+" to shop");

        // Display the items on offer
        while(true) {
            Console.WriteLine(this.name + ":\t\t\tYou have $"+CurrentRun.Money);
            Console.WriteLine("View an item for purchase by entering its number, or exit:\n");
            int itemCount = 0;
            ShopOffers = new Dictionary<int, object>(); // Reset offers
            // Display items
            foreach(EquipmentItem item in offeredItems) {
                itemCount++;
                Console.WriteLine("\t[Item "+itemCount+"] "+"($"+ItemPriceList[itemCount-1]+") "+item.ToString()+"\n");
                ShopOffers.Add(itemCount, item);
            }
            
            // Display card
            if(offeredCard != null) {
                itemCount++;
                Console.WriteLine("\t[Card "+itemCount+"] "+"($"+cardPrice+") "+offeredCard.ToString()+"\n");
                ShopOffers.Add(itemCount, offeredCard);
            }

            // Display Modifier
            if(offeredModifier != null) {
                itemCount++;
                Console.WriteLine("\t[Modifier "+itemCount+"] "+"($"+modifierPrice+") "+offeredModifier.ToString()+"\n");
                ShopOffers.Add(itemCount, offeredModifier);
            }

            if(itemCount <= 0) {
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
            if(int.TryParse(cmd.ToLower().Trim(), out int itemSelection)) {
                // If they entered a valid number, ask them if they wish to purchase:
                if(itemSelection <= itemCount && itemSelection > 0) {
                    object chosenOffer = ShopOffers[itemSelection];
                    if(chosenOffer is EquipmentItem) {
                        EquipmentItem chosenItem = (EquipmentItem)chosenOffer;
                        while(true) {
                            Console.WriteLine("Would you like to purchase "+chosenItem.name+" for "+ItemPriceList[itemSelection-1]+"? [Y/N]\n");
                            Console.Write("\n> ");
                            string? cmd2 = Console.ReadLine();
                            if(cmd2 == null) continue;
                            if(cmd2.ToLower().Trim() == "n" || cmd2.ToLower().Trim() == "no") {
                                break;
                            }
                            if(cmd2.ToLower().Trim() == "y" || cmd2.ToLower().Trim() == "yes") {
                                if(CurrentRun.Money < ItemPriceList[itemSelection-1]) {
                                    Console.WriteLine("You cannot afford that!");
                                    break;    
                                }
                                
                                CurrentRun.Inventory.Add(chosenItem);
                                CurrentRun.Money -= (int)ItemPriceList[itemSelection-1]!;
                                Console.WriteLine("Got "+chosenItem.name);
                                offeredItems.Remove(chosenItem);
                                break;
                            }

                        }
                    }
                    if(chosenOffer is ActionCard) {
                        ActionCard chosenCard = (ActionCard)chosenOffer;
                        while(true) {
                            Console.WriteLine("Would you like to purchase "+chosenCard.name+" for "+cardPrice+"? [Y/N]\n");
                            Console.Write("\n> ");
                            string? cmd2 = Console.ReadLine();
                            if(cmd2 == null) continue;
                            if(cmd2.ToLower().Trim() == "n" || cmd2.ToLower().Trim() == "no") {
                                break;
                            }
                            if(cmd2.ToLower().Trim() == "y" || cmd2.ToLower().Trim() == "yes") {
                                if(CurrentRun.Money < cardPrice) {
                                    Console.WriteLine("You cannot afford that!");
                                    break;    
                                }
                                
                                CurrentRun.DraftCard(chosenCard);
                                CurrentRun.Money -= cardPrice;
                                Console.WriteLine("Got "+chosenCard.name);
                                offeredCard = null;
                                break;
                            }

                        }
                    }
                    if(chosenOffer is Modifier) {
                        Modifier chosenModifier = (Modifier)chosenOffer;
                        while(true) {
                            Console.WriteLine("Would you like to purchase "+chosenModifier.name+" for "+modifierPrice+"? [Y/N]\n");
                            Console.Write("\n> ");
                            string? cmd2 = Console.ReadLine();
                            if(cmd2 == null) continue;
                            if(cmd2.ToLower().Trim() == "n" || cmd2.ToLower().Trim() == "no") {
                                break;
                            }
                            if(cmd2.ToLower().Trim() == "y" || cmd2.ToLower().Trim() == "yes") {
                                if(CurrentRun.Money < modifierPrice) {
                                    Console.WriteLine("You cannot afford that!");
                                    break;    
                                }
                                
                                CurrentRun.Inventory.Add(chosenModifier);
                                CurrentRun.Money -= modifierPrice;
                                Console.WriteLine("Got "+chosenModifier.name);
                                offeredModifier = null;
                                break;
                            }

                        }
                    }
                }
                else {
                    Console.WriteLine("Must enter a number between 1 and "+itemCount+".\n");
                }
            }
            else {
                Console.WriteLine("Must enter a number between 1 and "+itemCount+", or 'exit' to leave the shop.\n");
            }
        }
    }

    // Generate a random price based on the given item tier.
    public int getRandomItemPrice(EquipmentItem item) {
        switch(item.tier)
        {
            case 1:
                return CurrentRun.rng.Next(minTier1ItemPrice, maxTier1ItemPrice+1);
            case 2:
                return CurrentRun.rng.Next(minTier2ItemPrice, maxTier2ItemPrice+1);
            case 3:
                return CurrentRun.rng.Next(minTier3ItemPrice, maxTier3ItemPrice+1);
            default:
                Console.WriteLine("ERROR: item has no tier!");
                return 9999;
        }
    }

    // Basic cards are much cheaper.
    public int getRandomCardPrice(ActionCard card) {
        if(card.name.Contains("Basic"))
        {
            return CurrentRun.rng.Next(minBasicCardPrice, maxBasicCardPrice+1);
        }
        else
        {
            return CurrentRun.rng.Next(minAdvancedCardPrice, maxAdvancedCardPrice+1);
        }
    }

    // Eventually this will take into account the modifier's rarity, but for now just roll rng
    public int getRandomModifierPrice(Modifier mod) {
        // TODO
        return CurrentRun.rng.Next(minModifierPrice, maxModifierPrice+1);
    }
}