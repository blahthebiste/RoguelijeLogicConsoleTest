public class CardShop : Encounter {

    int NUMNORMALCARDS = 5;
    int NUMCOMPLEXCARDS = 2;

    List<(int, ActionCard)> ShopOffers; // Maps price to card

    // Note: all cards offered by the shop are removed from their respective pools.
    public CardShop() {
        this.name = "Card Shop";
        this.description = "Sells cards.";
        // Init offers
        ShopOffers = new List<(int, ActionCard)>();
    }

    // This function contains the bulk of the Encounter code, where the player actually goes through it.
    public override void execute() {
        // Shuffle the pools
        CurrentRun.Shuffle(CurrentRun.DraftableCardPool);
        CurrentRun.Shuffle(CurrentRun.ModifierPool);

        // Select normal cards from the draft pool:
        for(int i = 0; i < NUMNORMALCARDS; i++)
        {
            ActionCard offeredCard = CurrentRun.PullDraftableCard();
            int cardPrice = getRandomCardPrice(offeredCard);
            Console.WriteLine("Added "+offeredCard.name+" to shop");
            ShopOffers.Add((cardPrice, offeredCard));
        }

        // Select complex cards from the draft pool:
        for(int i = 0; i < NUMCOMPLEXCARDS; i++)
        {
            ActionCard offeredCard = CurrentRun.PullComplexCard();
            int cardPrice = getRandomCardPrice(offeredCard);
            Console.WriteLine("Added "+offeredCard.name+" to shop");
            ShopOffers.Add((cardPrice, offeredCard));
        }
        

        // TODO: Select offered Modifier:
        //offeredModifier = CurrentRun.ModifierPool[0];

        // Display the cards on offer
        while(true) {
            Console.WriteLine(this.name + ":\t\t\tYou have $"+CurrentRun.Money);
            Console.WriteLine("View a card for purchase by entering its number, or exit:\n");
            
            // Display cards
            int numOffers = 0;
            foreach(var entry in ShopOffers)
            {
                numOffers++;
                Console.WriteLine("\t[Card "+numOffers+"] "+"($"+entry.Item1+") "+entry.Item2.ToString()+"\n");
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
                    ActionCard chosenCard = offer.Item2;
                    while(true) {
                        Console.WriteLine("Would you like to purchase "+chosenCard.name+" for "+price+"? [Y/N]\n");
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
                            CurrentRun.AddCardToCollection(chosenCard);
                            CurrentRun.Money -= price;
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

    // Basic cards are much cheaper.
    public int getRandomCardPrice(ActionCard card) {
        if(card.name.Contains("Basic"))
        {
            return CurrentRun.rng.Next(CurrentRun.minBasicCardPrice, CurrentRun.maxBasicCardPrice+1);
        }
        else
        {
            return CurrentRun.rng.Next(CurrentRun.minAdvancedCardPrice, CurrentRun.maxAdvancedCardPrice+1);
        }
    }
}