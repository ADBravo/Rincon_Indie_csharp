namespace RinconIndie.Web.Models;

// Datos fijos de la página de inicio (equivalente a data/gameData.js del front de React).

public record Game(
    int Id,
    string Title,
    string Image,
    double Rating,
    string Category,
    string Description,
    string Author,
    string Date,
    string Views,
    string Developer,
    string Price,
    string ReviewUrl);

public record GameCategory(string Name, string Icon, int Count, string[] Games);

public record BlogPost(
    int Id,
    string Title,
    string Excerpt,
    string Author,
    string Date,
    string Image,
    string Game,
    string Category);

public static class GameData
{
    public static readonly Game[] FeaturedGames =
    [
        new(
            Id: 1,
            Title: "Stardew Valley",
            Image: "https://cdn.cloudflare.steamstatic.com/steam/apps/413150/header.jpg",
            Rating: 4.9,
            Category: "Simulation",
            Description: "Construye la granja de tus sueños en este relajante simulador de vida rural",
            Author: "FarmReviewer",
            Date: "15 Jul 2025",
            Views: "45.2K",
            Developer: "ConcernedApe",
            Price: "$14.99",
            ReviewUrl: "https://vandal.elespanol.com/analisis/pc/stardew-valley/35166#p-13"),
        new(
            Id: 2,
            Title: "Hollow Knight",
            Image: "https://cdn.cloudflare.steamstatic.com/steam/apps/367520/header.jpg",
            Rating: 4.8,
            Category: "Metroidvania",
            Description: "Una épica aventura en un reino subterráneo lleno de misterios y desafíos",
            Author: "IndieExplorer",
            Date: "12 Jul 2025",
            Views: "78.4K",
            Developer: "Team Cherry",
            Price: "$14.99",
            ReviewUrl: "https://www.hobbyconsolas.com/reviews/analisis-hollow-knight-nintendo-switch-268805"),
        new(
            Id: 3,
            Title: "Celeste",
            Image: "https://cdn.cloudflare.steamstatic.com/steam/apps/504230/header.jpg",
            Rating: 4.7,
            Category: "Platformer",
            Description: "Un desafiante plataformas sobre superar obstáculos internos y externos",
            Author: "PlatformMaster",
            Date: "10 Jul 2025",
            Views: "52.8K",
            Developer: "Maddy Makes Games",
            Price: "$19.99",
            ReviewUrl: "https://www.vidaextra.com/analisis/analisis-de-celeste-el-sumun-de-los-plataformas-en-2d"),
        new(
            Id: 4,
            Title: "A Hat in Time",
            Image: "https://cdn.cloudflare.steamstatic.com/steam/apps/253230/header.jpg",
            Rating: 4.6,
            Category: "Adventure",
            Description: "Una adorable aventura 3D inspirada en los clásicos juegos de plataformas",
            Author: "CuteGamer",
            Date: "8 Jul 2025",
            Views: "41.7K",
            Developer: "Gears for Breakfast",
            Price: "$29.99",
            ReviewUrl: "https://as.com/meristation/2017/10/27/analisis/1509090300_170254.html"),
        new(
            Id: 5,
            Title: "Hades",
            Image: "https://cdn.cloudflare.steamstatic.com/steam/apps/1145360/header.jpg",
            Rating: 4.6,
            Category: "Roguelike",
            Description: "Escapa del inframundo en este roguelike de acción con narrativa épica",
            Author: "IndieExpert",
            Date: "6 Jul 2025",
            Views: "34.7K",
            Developer: "Supergiant Games",
            Price: "$24.99",
            ReviewUrl: "https://vandal.elespanol.com/analisis/pc/hades/68641#p-13"),
        new(
            Id: 6,
            Title: "Cuphead",
            Image: "https://cdn.cloudflare.steamstatic.com/steam/apps/268910/header.jpg",
            Rating: 4.5,
            Category: "Run and Gun",
            Description: "Un desafiante juego de disparos con arte inspirado en los años 30",
            Author: "RetroGamer",
            Date: "4 Jul 2025",
            Views: "67.3K",
            Developer: "Studio MDHR",
            Price: "$19.99",
            ReviewUrl: "https://vandal.elespanol.com/analisis/xbone/cuphead/24773#p-79"),
    ];

    public static readonly GameCategory[] Categories =
    [
        new("Simulación & Gestión", "🛠️", 32, ["Stardew Valley", "Papers, Please", "Coffee Talk"]),
        new("Aventura Metroidvania", "🦇", 28, ["Hollow Knight", "Ori and the Blind Forest", "Axiom Verge"]),
        new("Plataformas de Precisión", "🎯", 45, ["Celeste", "Super Meat Boy", "Shovel Knight"]),
        new("Mundo Abierto & Exploración", "🌄", 38, ["A Hat in Time", "Night in the Woods", "Firewatch"]),
        new("Roguelike & Acción", "🎲", 34, ["Hades", "Cult of the Lamb", "Risk of Rain 2"]),
        new("Run & Gun Frenético", "💣", 18, ["Cuphead", "Gunfire Reborn", "Enter the Gungeon"]),
    ];

    public static readonly BlogPost[] RecentPosts =
    [
        new(
            Id: 1,
            Title: "Stardew Valley: Guía completa para principiantes",
            Excerpt: "Todo lo que necesitas saber para comenzar tu aventura agrícola perfecta en Pelican Town...",
            Author: "FarmGuide",
            Date: "18 Jul 2025",
            Image: "https://cdn.cloudflare.steamstatic.com/steam/apps/413150/header.jpg",
            Game: "Stardew Valley",
            Category: "Guía"),
        new(
            Id: 2,
            Title: "Hollow Knight: Secretos del reino de Hallownest",
            Excerpt: "Descubre todos los secretos ocultos y jefes opcionales en esta obra maestra indie...",
            Author: "KnightExpert",
            Date: "16 Jul 2025",
            Image: "https://cdn.cloudflare.steamstatic.com/steam/apps/367520/header.jpg",
            Game: "Hollow Knight",
            Category: "Análisis"),
        new(
            Id: 3,
            Title: "Hades: Estrategias para escapar del inframundo",
            Excerpt: "Domina el combate y las construcciones para lograr tu primera fuga exitosa...",
            Author: "RoguelikePro",
            Date: "14 Jul 2025",
            Image: "https://cdn.cloudflare.steamstatic.com/steam/apps/1145360/header.jpg",
            Game: "Hades",
            Category: "Tips"),
        new(
            Id: 4,
            Title: "Celeste: La historia detrás de la montaña",
            Excerpt: "Explora los temas profundos de salud mental y superación personal en este indie aclamado...",
            Author: "StoryAnalyst",
            Date: "12 Jul 2025",
            Image: "https://cdn.cloudflare.steamstatic.com/steam/apps/504230/header.jpg",
            Game: "Celeste",
            Category: "Análisis"),
    ];
}
