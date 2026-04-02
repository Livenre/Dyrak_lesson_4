using System;
using System.Collections.Generic;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

Random rnd = new Random();

List<Card> CreateDeck(string[] suit, string[] name)
{
    List<Card> newDeck = new List<Card>();

    for (int i = 0; i < suit.Length; i++)
    {
        for (int j = 0; j < name.Length; j++)
        {
            newDeck.Add(new Card(name[j], suit[i], j));
        }
    }
    return newDeck;
}

void ShuffleDeck(List<Card> deck)
{
    for (int i = 0; i < deck.Count; i++)
    {
        int r = rnd.Next(0, deck.Count);

        Card temp = deck[i];
        deck[i] = deck[r];
        deck[r] = temp;
    }
}

void ShowCards(List<Card> hand, bool showNumbers = false)
{
    if (hand.Count == 0) return;

    string[] lines = new string[5] { "", "", "", "", "" };
    string numbers = "";

    for (int i = 0; i < hand.Count; i++)
    {
        Card card = hand[i];

        string left = card.Name.PadRight(2);
        string right = card.Name.PadLeft(2);
        string suit = card.Suit;

        lines[0] += "┌─────┐ ";
        lines[1] += $"│{left}   │ ";
        lines[2] += $"│  {suit} │ ";
        lines[3] += $"│   {right}│ ";
        lines[4] += "└─────┘ ";

        if (showNumbers)
        {
            numbers += $"   {i + 1}    ";
        }
    }

    for (int i = 0; i < 5; i++)
    {
        Console.WriteLine(lines[i]);
    }

    if (showNumbers)
    {
        Console.WriteLine(numbers);
    }
    Console.WriteLine();
}

void Rozdacha(List<Card> deck, List<Card> player, List<Card> bot, int maxCards)
{
    while (player.Count < maxCards && deck.Count > 0)
    {
        player.Add(deck[0]);
        deck.RemoveAt(0);
    }

    while (bot.Count < maxCards && deck.Count > 0)
    {
        bot.Add(deck[0]);
        deck.RemoveAt(0);
    }
}

void WhichTrump(List<Card> deck, List<Card> playerCards, List<Card> botCards)
{
    Card trumpCard = deck[0];
    string trumpSuit = trumpCard.Suit;
    deck.RemoveAt(0);
    deck.Add(trumpCard);

    for (int i = 0; i < deck.Count; i++)
    {
        if (deck[i].Suit == trumpSuit)
        {
            deck[i].Trump = true;
        }
    }

    for (int i = 0; i < playerCards.Count; i++)
    {
        if (playerCards[i].Suit == trumpSuit)
        {
            playerCards[i].Trump = true;
        }
    }

    for (int i = 0; i < botCards.Count; i++)
    {
        if (botCards[i].Suit == trumpSuit)
        {
            botCards[i].Trump = true;
        }
    }
}

int WhoStepFirst(List<Card> hand, string trumpSuit)
{
    int minPower = 6346741;
    foreach (Card card in hand)
    {
        if (card.Suit == trumpSuit && card.Power < minPower)
        {
            minPower = card.Power;
        }
    }
    return minPower;
}

bool CanBeat(Card attackCard, Card defenseCard)
{
    if (attackCard.Suit == defenseCard.Suit)
    {
        return defenseCard.Power > attackCard.Power;
    }
    else if (defenseCard.Trump)
    {
        return true;
    }
    return false;
}

bool CanToss(Card cardToToss, List<Card> tableCards)
{
    foreach (Card tableCard in tableCards)
    {
        if (tableCard.Name == cardToToss.Name)
        {
            return true;
        }
    }
    return false;
}

bool BotDefend(List<Card> botHand, List<Card> tableCards)
{
    Card attackCard = tableCards[tableCards.Count - 1];

    for (int i = 0; i < botHand.Count; i++)
    {
        if (CanBeat(attackCard, botHand[i]))
        {
            Card defenseCard = botHand[i];
            tableCards.Add(defenseCard);
            botHand.RemoveAt(i);

            Console.WriteLine("\nБот відбивається картою:");
            ShowCards(new List<Card> { defenseCard });
            return true;
        }
    }

    Console.WriteLine("\nБот не може відбитися і бере карти!");
    return false;
}

void BotAttack(List<Card> botHand, List<Card> tableCards)
{
    Card attackCard = botHand[0];
    tableCards.Add(attackCard);
    botHand.RemoveAt(0);

    Console.WriteLine("\nБот ходить картою:");
    ShowCards(new List<Card> { attackCard });
}

bool BotToss(List<Card> botHand, List<Card> tableCards)
{
    for (int i = 0; i < botHand.Count; i++)
    {
        if (CanToss(botHand[i], tableCards))
        {
            Card tossCard = botHand[i];
            tableCards.Add(tossCard);
            botHand.RemoveAt(i);

            Console.WriteLine("\nБот підкидає карту:");
            ShowCards(new List<Card> { tossCard });
            return true;
        }
    }
    return false;
}

bool PlayerDefend(List<Card> playerHand, List<Card> tableCards)
{
    Card attackCard = tableCards[tableCards.Count - 1];

    Console.WriteLine("Ващі карти для захисту:");
    ShowCards(playerHand, true);

    Console.WriteLine("Введіть номер карти, щоб відбитися, або '0', щоб взяти карти:");

    while (true)
    {
        string input = Console.ReadLine();
        if (int.TryParse(input, out int choice))
        {
            if (choice == 0)
            {
                return false;
            }
            if (choice >= 1 && choice <= playerHand.Count)
            {
                Card defenseCard = playerHand[choice - 1];

                if (CanBeat(attackCard, defenseCard))
                {
                    tableCards.Add(defenseCard);
                    playerHand.RemoveAt(choice - 1);

                    Console.WriteLine("\nВи відбилися картою:");
                    ShowCards(new List<Card> { defenseCard });
                    return true;
                }
                else
                {
                    Console.WriteLine("Ця карта не б'є атакуючу! Вибери іншу або введи 0, щоб взяти.");
                }
            }
            else
            {
                Console.WriteLine("Неправильний номер карти.");
            }
        }
        else
        {
            Console.WriteLine("Будь ласка, введи число.");
        }
    }
}

void PlayerTurn(List<Card> playerHand, List<Card> tableCards)
{
    Console.WriteLine("Ваш хід!\nВаші карти:");
    ShowCards(playerHand, true);
    Console.WriteLine("Введіть номер карти:");

    int choice;
    while (true)
    {
        string input = Console.ReadLine();
        if (int.TryParse(input, out choice) && choice >= 1 && choice <= playerHand.Count)
        {
            break;
        }
        Console.WriteLine("Помилка! Введіть правильний номер карти:");
    }

    int cardIndex = choice - 1;
    Card playedCard = playerHand[cardIndex];

    tableCards.Add(playedCard);
    playerHand.RemoveAt(cardIndex);

    Console.WriteLine("\nВи походили картою:");
    ShowCards(new List<Card> { playedCard });
}

bool PlayerToss(List<Card> playerHand, List<Card> tableCards)
{
    bool hasCardsToToss = false;
    foreach (Card card in playerHand)
    {
        if (CanToss(card, tableCards)) hasCardsToToss = true;
    }

    if (!hasCardsToToss)
    {
        Console.WriteLine("\nВам нічого підкинути.");
        return false;
    }

    Console.WriteLine("-_-_- Можете підкинути карту! -_-_-");
    Console.WriteLine("Ващі карти:");
    ShowCards(playerHand, true);

    Console.WriteLine("Введіть номер карти для підкидання або '0', щоб пасанути:");

    while (true)
    {
        string input = Console.ReadLine();
        if (int.TryParse(input, out int choice))
        {
            if (choice == 0) return false;

            if (choice >= 1 && choice <= playerHand.Count)
            {
                Card tossCard = playerHand[choice - 1];

                if (CanToss(tossCard, tableCards))
                {
                    tableCards.Add(tossCard);
                    playerHand.RemoveAt(choice - 1);

                    Console.WriteLine("\nВи підкинули:");
                    ShowCards(new List<Card> { tossCard });
                    return true;
                }
                else
                {
                    Console.WriteLine("Цю карту не можна підкинути! Введи іншу або 0.");
                }
            }
            else
            {
                Console.WriteLine("Неправильний номер карти.");
            }
        }
    }
}

bool Win(List<Card> deck, List<Card> playerHand, List<Card> botHand)
{
    if (deck.Count > 0)
    {
        return false;
    }

    if (playerHand.Count == 0 && botHand.Count == 0)
    {
        Console.WriteLine("\n_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
        Console.WriteLine(" НІЧИЯ!");
        Console.WriteLine("_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
        return true;
    }
    else if (playerHand.Count == 0)
    {
        Console.WriteLine("\n_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
        Console.WriteLine(" ПЕРЕМОГА! Ви перемогли! Бот дура.");
        Console.WriteLine("_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
        return true;
    }
    else if (botHand.Count == 0)
    {
        Console.WriteLine("\n_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
        Console.WriteLine(" ПОРАЗКА! Бот переміг. Ти дурняха!");
        Console.WriteLine("_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
        return true;
    }

    return false;
}

void Game()
{
    string[] suits = { "♥️", "♠️", "♦️", "♣️" };
    string[] names = { "6", "7", "8", "9", "10", "В", "Д", "К", "Т" };

    List<Card> deck = CreateDeck(suits, names);
    List<Card> playerCards = new List<Card>();
    List<Card> botCards = new List<Card>();

    List<Card> table = new List<Card>();
    List<Card> bita = new List<Card>();

    ShuffleDeck(deck);

    Console.WriteLine("\n-_-_- Початок Гри -_-_-");

    Rozdacha(deck, playerCards, botCards, 6);
    Console.WriteLine("\n");

    string trump = deck[0].Suit;

    Console.WriteLine("Козирь гри: " + trump + "\n");
    WhichTrump(deck, playerCards, botCards);

    bool isPlayerTurn = true;

    int playerMinTrump = WhoStepFirst(playerCards, trump);
    int botMinTrump = WhoStepFirst(botCards, trump);

    if (botMinTrump < playerMinTrump)
    {
        isPlayerTurn = false;
        Console.WriteLine("Бот ходить першим, у нього менший козир!");
    }
    else if (playerMinTrump < botMinTrump)
    {
        Console.WriteLine("Ви ходите першим, у вас менший козир!");
    }
    else
    {
        Console.WriteLine("Ні у кого немає козирів. Ваш ход.");
    }

    while (true)
    {
        Console.WriteLine("\n_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
        Console.WriteLine($"В колоді залишилось карт: {deck.Count}");
        Console.WriteLine("_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-\n");

        if (isPlayerTurn)
        {
            PlayerTurn(playerCards, table);
            bool botTookCards = false;

            while (true)
            {
                bool botDefended = BotDefend(botCards, table);

                if (!botDefended)
                {
                    botTookCards = true;
                    Console.WriteLine("\nБот не зміг відбитися і змушений взяти карти!");

                    while (botCards.Count > 0 && table.Count < 12)
                    {
                        Console.WriteLine("\n-_-_- Підкинь боту навздогін! -_-_-");
                        bool tossed = PlayerToss(playerCards, table);

                        if (!tossed)
                        {
                            break;
                        }
                    }

                    break;
                }

                Console.WriteLine("\nКарти на столі:");
                ShowCards(table);

                bool playerTossed = PlayerToss(playerCards, table);

                if (!playerTossed)
                {
                    break;
                }
            }

            if (botTookCards)
            {
                Console.WriteLine("\n-_-_- Бот забирає карти! -_-_-");
                botCards.AddRange(table);
                table.Clear();
                isPlayerTurn = true;
            }
            else
            {
                Console.WriteLine("\n-_-_- Бита! -_-_-");
                bita.AddRange(table);
                table.Clear();
                isPlayerTurn = false;
            }
        }
        else
        {
            BotAttack(botCards, table);
            bool playerTookCards = false;

            while (true)
            {
                bool playerDefended = PlayerDefend(playerCards, table);

                if (!playerDefended)
                {
                    playerTookCards = true;

                    while (BotToss(botCards, table) && table.Count < 6) { }

                    break;
                }

                Console.WriteLine("\nКарти на столі після вашого захисту:");
                ShowCards(table);

                bool botTossed = BotToss(botCards, table);

                if (!botTossed)
                {
                    Console.WriteLine("\nБот каже: Бита!");
                    break;
                }
            }

            if (playerTookCards)
            {
                Console.WriteLine("\n-_-_- Ви забираєте карти! -_-_-");
                playerCards.AddRange(table);
                table.Clear();
                isPlayerTurn = false;
            }
            else
            {
                Console.WriteLine("\n-_-_- Бита! -_-_-");
                bita.AddRange(table);
                table.Clear();
                isPlayerTurn = true;
            }
        }

        Rozdacha(deck, playerCards, botCards, 6);

        if (Win(deck, playerCards, botCards))
        {
            break;
        }

        Console.WriteLine("\nНатисни Enter, щоб продовжити...");
        Console.ReadLine();
    }
}

Game();

public class Card
{
    public string Name { get; set; }
    public string Suit { get; set; }
    public int Power { get; set; }
    public bool Trump { get; set; }

    public Card(string name, string suit, int power)
    {
        Name = name;
        Suit = suit;
        Power = power;
        Trump = false;
    }
}
