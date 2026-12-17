namespace ElSilbon.Core;

/// <summary>Two lines of eight syllables, and what they mean.</summary>
public sealed record Verse(string First, string Second, string English);

/// <summary>Two lines that are sung to Juan, and two that could answer them.</summary>
/// <param name="Answer">Rhymes with them, and makes sense.</param>
/// <param name="OnlyRhymes">Rhymes, and is nonsense.</param>
/// <param name="OnlyFits">Makes sense, and doesn't rhyme.</param>
/// <param name="Vowels">Those of the rhyme. Another verse that ends with the same ones nearly rhymes.</param>
/// <param name="IsForAnother">It speaks of one more cup, so it isn't sung with the first.</param>
public sealed record Exchange(Verse Sung, Verse Answer, Verse OnlyRhymes, Verse OnlyFits, string Vowels, bool IsForAnother = false);

/// <summary>
/// The verses. They are our own, in the form that plains singers improvise in: four lines of eight syllables, of which the second and the fourth rhyme.
/// They have not been read by anyone from Venezuela yet.
/// </summary>
public static class VerseBook
{
    /// <summary>For the contest with the singer.</summary>
    public static readonly IReadOnlyList<Exchange> Contest =
    [
        new(new("Buenas noches, caminante,", "¿de dónde viene a esta hora?", "Good evening, traveler. Where do you come from at this hour?"),
            new("Vengo de lejos, maestro,", "me marcho antes de la aurora.", "I come from far away, master, and leave before the dawn."),
            new("La gallina de mi abuela", "es muy buena cantadora.", "My grandmother's hen is a very good singer."),
            new("Vengo de lejos, maestro,", "y voy camino a mi casa.", "I come from far away, master, and am on my way home."), "oa"),
        new(new("Dicen que anda por el monte", "un hombre flaco y muy alto.", "They say there walks in the woods a man both thin and very tall."),
            new("Si lo encuentro en el camino", "le respondo con un salto.", "If I meet him on the road, I'll answer him with a leap."),
            new("La olla de mi comadre", "tiene el asa en lo más alto.", "My neighbor's pot has its handle at the very top."),
            new("Si lo encuentro en el camino", "me escondo entre los arbustos.", "If I meet him on the road, I'll hide among the bushes."), "ao"),
        new(new("Mi caballo y mi sabana", "son toda mi compañía,", "My horse and my savanna are all the company I have,"),
            new("y una copla bien cantada", "me alumbra la noche fría.", "and a verse that is well sung lights up the cold night for me."),
            new("y el zapato de mi hermana", "se cayó en la pulpería.", "and my sister's shoe fell down in the village store."),
            new("y una copla bien cantada", "me alumbra en la oscuridad.", "and a verse that is well sung gives me light in the darkness."), "ia"),
        new(new("La luna se está asomando", "detrás de aquel morichal,", "The moon is peeping out behind that grove of palms,"),
            new("y el que tiene que irse lejos", "ya prepara su animal.", "and whoever has far to go is making his animal ready."),
            new("y la abuela de mi suegra", "le echa al café mucha sal.", "and my mother-in-law's grandmother puts much salt in the coffee."),
            new("y el que tiene que irse lejos", "ya ensilla su buen caballo.", "and whoever has far to go is saddling his good horse."), "a"),
        new(new("El río viene creciendo", "y se lleva la barranca.", "The river is rising and carries the bank away."),
            new("Bonguero, apure la mano", "y empuje con la palanca.", "Boatman, be quick with your hand, and push with the pole."),
            new("Mi prima tiene una mesa", "con una pata muy blanca.", "My cousin has a table with one very white leg."),
            new("Bonguero, apure la mano", "y llévenos a la orilla.", "Boatman, be quick with your hand, and take us to the shore."), "aa"),
        new(new("Madrugada, madrugada,", "qué largo es este camino.", "Small hours, small hours, how long this road is."),
            new("Me falta poco, compadre,", "si me acompaña el destino.", "I have not far to go, my friend, if fate keeps me company."),
            new("El gato de la vecina", "se parece a su padrino.", "The neighbor's cat looks like his godfather."),
            new("Me falta poco, compadre,", "ya casi veo mi puerta.", "I have not far to go, my friend, I can almost see my door."), "io"),
        new(new("Toque el arpa, don Vicente,", "que la noche está serena,", "Play the harp, Don Vicente, for the night is calm,"),
            new("que bailando y conversando", "se nos olvida la pena.", "for with dancing and with talking we forget our sorrow."),
            new("que el perro de mi cuñado", "tiene la barriga llena.", "for my brother-in-law's dog has a full belly."),
            new("que bailando y conversando", "se nos pasan los dolores.", "for with dancing and with talking our pains go away."), "ea"),
        new(new("La garza cruzó el estero,", "blanca, blanca y sin apuro,", "The heron crossed the marsh, white, so white and in no hurry,"),
            new("y yo la seguí mirando", "contra el cielo medio oscuro.", "and I kept on watching her against the half-dark sky."),
            new("y mi suegro en la cocina", "come el queso que está duro.", "and my father-in-law in the kitchen eats the cheese that is hard."),
            new("y yo la seguí mirando", "hasta perderla en la tarde.", "and I kept on watching her till I lost her in the evening."), "uo"),
        new(new("Quien no saluda al que llega", "no merece visitante.", "Who doesn't greet those who arrive does not deserve a guest."),
            new("Gracias por su cortesía;", "que siga el baile adelante.", "Thank you for your courtesy; let the dance go on."),
            new("Mi burro come papeles", "y se cree un estudiante.", "My donkey eats papers, and thinks he is a student."),
            new("Gracias por su cortesía;", "que siga alegre el joropo.", "Thank you for your courtesy; may the joropo go merrily on."), "ae"),
        new(new("Dígame, amigo viajero,", "qué busca por estos llanos.", "Tell me, my friend the traveler, what you seek upon these plains."),
            new("Busco el techo de mi casa", "y abrazar a mis hermanos.", "I seek the roof of my own house, and to embrace my brothers."),
            new("Las cebollas y los ajos", "se pelean con las manos.", "The onions and the garlics are fighting with their hands."),
            new("Busco el techo de mi casa", "y el café de mi cocina.", "I seek the roof of my own house, and the coffee of my kitchen."), "ao"),
        new(new("Si oye un silbido en la noche", "no confíe en la distancia.", "If you hear a whistle at night, don't trust how far away it is."),
            new("Si suena cerca, está lejos:", "lo aprendí desde la infancia.", "If it sounds near, he is far: I learned that as a child."),
            new("Una sopita de auyama", "tiene muy buena fragancia.", "A little pumpkin soup has a very good smell."),
            new("Si suena cerca, está lejos:", "lo sabe toda mi gente.", "If it sounds near, he is far: all my people know it."), "aa"),
    ];

    /// <summary>For declining the host's cup without offending anyone.</summary>
    public static readonly IReadOnlyList<Exchange> Decline =
    [
        new(new("Tómese un trago, compadre,", "que la noche viene fría.", "Have a drink, my friend, for the night is turning cold."),
            new("Se lo agradezco, compadre,", "del monte uno no se fía.", "I thank you for it, my friend, but one can't trust the woods."),
            new("Se me perdió la camisa", "un domingo al mediodía.", "I lost my shirt one Sunday at noon."),
            new("Se lo agradezco, compadre,", "pero me espera el camino.", "I thank you for it, my friend, but the road is waiting for me."), "ia"),
        new(new("Una copita, don Juan,", "para alegrar el camino.", "A little cup, Don Juan, to cheer you on the road."),
            new("Con su música me alegro", "mucho más que con buen vino.", "Your music cheers me much more than any good wine."),
            new("En la torre de la iglesia", "hay un nido de pollino.", "In the tower of the church there is a donkey's nest."),
            new("Con su música me alegro", "y no me hace falta nada.", "Your music cheers me, and I don't need anything more."), "io"),
        new(new("Una copa entre vecinos", "es señal de la amistad.", "A cup among neighbors is a sign of friendship."),
            new("No la desprecio, la guardo", "para volver de verdad.", "I don't scorn it, I keep it, so that I truly come back."),
            new("Las arañas en el techo", "viven con tranquilidad.", "The spiders in the roof live in peace and quiet."),
            new("No la desprecio, la guardo", "para la próxima fiesta.", "I don't scorn it, I keep it for the next celebration."), "a"),
        new(new("Otra más, que está servida,", "no me la deje en la mesa.", "One more, it is poured already, don't leave it on my table."),
            new("Quien bebe más de la cuenta", "pierde el rumbo y la cabeza.", "Who drinks more than he should loses his way and his head."),
            new("La tortuga de mi abuelo", "tiene fama de traviesa.", "My grandfather's turtle is known to be naughty."),
            new("Quien bebe más de la cuenta", "no regresa con su gente.", "Who drinks more than he should doesn't come back to his people."), "ea", IsForAnother: true),
        new(new("Brinde conmigo, valiente,", "que la vida es un instante.", "Drink with me, brave man, for life is but a moment."),
            new("Por eso mismo, mi amigo,", "quiero seguir adelante.", "For that very reason, my friend, I want to go on."),
            new("El sapo de la laguna", "quiere ser un elefante.", "The toad of the lagoon wants to be an elephant."),
            new("Por eso mismo, mi amigo,", "quiero llegar a mi casa.", "For that very reason, my friend, I want to get home."), "ae"),
        new(new("No me diga que se marcha", "sin probar el aguardiente.", "Don't tell me you are leaving without tasting the spirits."),
            new("Me lo tomo a mi regreso,", "con mi madre y con mi gente.", "I'll drink it when I come back, with my mother and my people."),
            new("El lorito de mi tía", "se ha comido medio puente.", "My aunt's little parrot has eaten half a bridge."),
            new("Me lo tomo a mi regreso,", "cuando vuelva por mi burro.", "I'll drink it when I come back to fetch my donkey."), "ee"),
    ];
}
