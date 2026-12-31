namespace ElSilbon.Core;

/// <summary>One page about the legend and the art.</summary>
public sealed record AboutPage(string Title, IReadOnlyList<string> Lines);

/// <summary>What is told, what is documented, what is guessed and what is ours. The sources themselves, with links, are in docs/culture.md.</summary>
public static class About
{
    public static readonly IReadOnlyList<AboutPage> Pages =
    [
        new("The legend",
        [
            "El Silbón, the Whistler, is a ghost of the Venezuelan and Colombian llanos, the great plains. He carries a bag of bones and whistles seven rising notes.",
            "As it is told: when the whistle is loud he is far away, and when it is faint he is near. Whips, chili and dogs drive him off.",
            "He sits down at a house's door and counts his bones. If somebody hears him, nothing happens. If nobody does, one of the family dies.",
            "In most tellings he goes after drunkards and womanizers. The story warns. It doesn't praise drink, and neither does this game.",
            "We found him first in books of 1948 and 1950. The people of the plains told of ghosts long before: a traveler wrote of them in 1862.",
            "Our night is set at about 1890. Tellings differ, about his height for one. This is only one way to tell it.",
        ]),
        new("What is documented, and what we made up",
        [
            "DOCUMENTED: the palm-roofed houses, the clothes, the harp, small guitar and maracas, and the singers who answer each other in verse.",
            "DOCUMENTED: long boats pushed with a pole, muleteers, the garrocha of the cattlemen, and musicians walking by night with a lantern.",
            "GUESSED: colors and patterns of the clothes, the lone hut, the log across the caño, the words on the road signs, Juan's mother and his dogs.",
            "INVENTED: all the verses and the harp's tune, the villages' names, the prices, and a boat that leaves every hour.",
            "INVENTED: that he can't cross a river, and that he grows with what Juan has drunk.",
            "TOLD ELSEWHERE: a light by night over a buried jar of gold coins, in Trujillo and Carabobo. We found nothing about it from the plains. GUESSED: how the jar looks.",
            "The animals and their hours are real. Their voices are made from descriptions, not from recordings.",
            "Nobody from Venezuela has read the verses or checked the pictures yet. If you know the llanos and something is wrong, please tell us.",
        ]),
        new("Our sources",
        [
            "Ramón Páez, Wild Scenes in South America, 1862: clothes, houses, dances and ghosts in Guárico and Apure.",
            "Carl Sachs, Aus den Llanos (From the Llanos), 1879: a German doctor, a guest at several joropos (country dances).",
            "Isabel Aretz and Manuel Pérez Vila, \"Vestido\" (Dress), in the Diccionario de Historia de Venezuela (Dictionary of Venezuelan History).",
            "The Avril brothers, photographs of Guanare, 1896, for the magazine El Cojo Ilustrado.",
            "An engraving of musicians at night, after Ramón Bolet Peraza or Anton Goering, 1870s.",
            "Drawings by Martín Tovar y Tovar, 1862, and paintings by Eloy Palacios, about 1900.",
            "Páez and Sachs look down on poor and dark-skinned people in places. We took what they saw, not how they judged it.",
        ]),
        new("The art, the sounds and the program",
        [
            "Every picture, every sound, the harp's tune and all the verses were made for this game by Claude, an AI made by Anthropic.",
            "The style owes much to painters of Venezuela: the patterned plants to Feliciano Carvallo, the blue night to Armando Reverón, and the stripes of his whistle to Carlos Cruz-Diez and Jesús Soto. Nothing is copied.",
            "No picture, photograph or recording of anybody else is in the game. The old pictures on the page before were only looked at.",
            "The game runs on the Godot Engine and on Microsoft's .NET, which are both free software under the MIT license.",
            "Godot also contains the work of many others. They are listed in its file COPYRIGHT.txt.",
            "The next page is Godot's own license.",
        ]),
    ];
}
