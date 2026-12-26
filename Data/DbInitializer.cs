using System.Linq;
using GodzillaRater.Models;

namespace GodzillaRater.Data;

public static class DbInitializer
{
    public static void Initialize(AppDbContext db)
    {
        db.Database.EnsureCreated();

        if (db.Films.Any())
        {
            return;
        }

        db.Films.AddRange(
            // Showa
            new Film { Title = "Godzilla", Year = 1954, Era = Era.Showa, Description = "The original that started it all.", PosterPath = "Showa/Gojira_1954_Japanese_poster.jpg"},
            new Film { Title = "Godzilla Raids Again", Year = 1955, Era = Era.Showa, Description = "Godzilla returns and fights Anguirus.", PosterPath = "Showa/Godzilla Raids Again 1955.jpg"},
            new Film { Title = "King Kong vs. Godzilla", Year = 1962, Era = Era.Showa, Description = "Two icons clash.", PosterPath = "Showa/King Kong vs. Godzilla 1962.jpg"},
            new Film { Title = "Mothra vs. Godzilla", Year = 1964, Era = Era.Showa, Description = "Godzilla faces the giant moth.", PosterPath = "Showa/Mothra vs Godzilla 1964.jpg"},
            new Film { Title = "Ghidorah, the Three-Headed Monster", Year = 1964, Era = Era.Showa, Description = "Godzilla, Rodan and Mothra face King Ghidorah.", PosterPath = "Showa/Ghidorah, the Three-Headed Monster 1964.jpg"},
            new Film { Title = "Invasion of Astro-Monster", Year = 1965, Era = Era.Showa, Description = "Aliens borrow Godzilla and Rodan.", PosterPath = "Showa/Invasion_of_Astro-Monster_Theatrical_Poster 1965.jpg"},
            new Film { Title = "Ebirah, Horror of the Deep", Year = 1966, Era = Era.Showa, Description = "Godzilla battles a giant lobster on a remote island.", PosterPath = "Showa/Ebirah, Horror of the Deep 1966.jpeg"},
            new Film { Title = "Son of Godzilla", Year = 1967, Era = Era.Showa, Description = "Godzilla gets a son, Minilla.", PosterPath = "Showa/Son of Godzilla 1967.jpg"},
            new Film { Title = "Destroy All Monsters", Year = 1968, Era = Era.Showa, Description = "Earth's monsters unite against aliens.", PosterPath = "Showa/Destroy All Monsters 1968.jpg"},
            new Film { Title = "All Monsters Attack", Year = 1969, Era = Era.Showa, Description = "A lonely boy dreams of Monster Island.", PosterPath = "Showa/All Monsters Attack.jpg"},
            new Film { Title = "Godzilla vs. Hedorah", Year = 1971, Era = Era.Showa, Description = "Godzilla fights a pollution monster.", PosterPath = "Showa/Godzilla vs Hedorah 1971.jpg"},
            new Film { Title = "Godzilla vs. Gigan", Year = 1972, Era = Era.Showa, Description = "Godzilla and Anguirus face Gigan and King Ghidorah.", PosterPath = "Showa/Godzilla vs. Gigan 1972.jpg"},
            new Film { Title = "Godzilla vs. Megalon", Year = 1973, Era = Era.Showa, Description = "Godzilla teams up with robot hero Jet Jaguar.", PosterPath = "Showa/Godzilla vs. Megalon 1973.jpg"},
            new Film { Title = "Godzilla vs. Mechagodzilla", Year = 1974, Era = Era.Showa, Description = "A robotic double of Godzilla appears.", PosterPath = "Showa/Godzilla vs. Mechagodzilla 1974.jpg"},
            new Film { Title = "Terror of Mechagodzilla", Year = 1975, Era = Era.Showa, Description = "The last Showa film.", PosterPath = "Showa/Terror of Mechagodzilla 1975.jpeg"},

            // Heisei
            new Film { Title = "The Return of Godzilla", Year = 1984, Era = Era.Heisei, Description = "A darker reboot of the series.", PosterPath = "Heisei/The Return of Godzilla 1984.jpg"},
            new Film { Title = "Godzilla vs. Biollante", Year = 1989, Era = Era.Heisei, Description = "Godzilla meets a plant-based monster.", PosterPath = "Heisei/Godzilla vs. Biollante 1989.jpg"},
            new Film { Title = "Godzilla vs. King Ghidorah", Year = 1991, Era = Era.Heisei, Description = "Time travelers change Godzilla's history.", PosterPath = "Heisei/Godzilla vs. King Ghidorah 1991.jpg"},
            new Film { Title = "Godzilla vs. Mothra", Year = 1992, Era = Era.Heisei, Description = "Godzilla clashes with Mothra and Battra.", PosterPath = "Heisei/Godzilla vs. Mothra 1992.jpg"},
            new Film { Title = "Godzilla vs. Mechagodzilla II", Year = 1993, Era = Era.Heisei, Description = "Humans build a new robot to stop Godzilla.", PosterPath = "Heisei/Godzilla vs. Mechagodzilla II 1993.jpg"},
            new Film { Title = "Godzilla vs. SpaceGodzilla", Year = 1994, Era = Era.Heisei, Description = "A crystal-powered clone arrives from space.", PosterPath = "Heisei/Godzilla vs. SpaceGodzilla 1994.jpg"},
            new Film { Title = "Godzilla vs. Destoroyah", Year = 1995, Era = Era.Heisei, Description = "The Heisei series reaches its end.", PosterPath = "Heisei/Godzilla vs. Destoroyah 1995.jpg"},

            // Millennium
            new Film { Title = "Godzilla 2000: Millennium", Year = 1999, Era = Era.Millennium, Description = "The start of the Millennium series.", PosterPath = "Millennium/Godzilla 2000 Millennium 1999.jpg"},
            new Film { Title = "Godzilla vs. Megaguirus", Year = 2000, Era = Era.Millennium, Description = "Giant insects threaten Tokyo.", PosterPath = "Millennium/Godzilla vs. Megaguirus 2000.jpg"},
            new Film { Title = "Godzilla, Mothra and King Ghidorah: Giant Monsters All-Out Attack", Year = 2001, Era = Era.Millennium, Description = "Ancient guardians rise to stop Godzilla.", PosterPath = "Millennium/Godzilla, Mothra and King Ghidorah Giant Monsters All-Out Attack 2001.jpg"},
            new Film { Title = "Godzilla Against Mechagodzilla", Year = 2002, Era = Era.Millennium, Description = "A new Mechagodzilla is built from the 1954 skeleton.", PosterPath = "Millennium/Godzilla Against Mechagodzilla 2002.jpg"},
            new Film { Title = "Godzilla: Tokyo S.O.S.", Year = 2003, Era = Era.Millennium, Description = "A direct sequel with Mothra and Mechagodzilla.", PosterPath = "Millennium/Godzilla Tokyo S.O.S. 2003.jpg"},
            new Film { Title = "Godzilla: Final Wars", Year = 2004, Era = Era.Millennium, Description = "Dozens of monsters in an action-packed anniversary film.", PosterPath = "Millennium/Godzilla Final Wars 2004.jpg"},

            // Reiwa
            new Film { Title = "Shin Godzilla", Year = 2016, Era = Era.Reiwa, Description = "A bureaucratic nightmare meets a monster.", PosterPath = "Reiwa/Shin Godzilla 2016.jpg"},
            new Film { Title = "Godzilla Minus One", Year = 2023, Era = Era.Reiwa, Description = "Post-war Japan faces Godzilla.", PosterPath = "Reiwa/Godzilla Minus One 2023.jpg"},
            new Film { Title = "Godzilla Minus Zero", Year = 2026, Era = Era.Reiwa, Description = "Continuing the minus-continuity.", PosterPath = "Reiwa/Godzilla Minus Zero 2026.jpg"},

            // TriStar
            new Film { Title = "Godzilla", Year = 1998, Era = Era.TriStar, Description = "The American take from TriStar.", PosterPath = "TriStar/Godzilla 1998.jpg"},

            // MonsterVerse
            new Film { Title = "Godzilla", Year = 2014, Era = Era.MonsterVerse, Description = "The first MonsterVerse film.", PosterPath = "MonsterVerse/Godzilla 2014.jpg"},
            new Film { Title = "Godzilla: King of the Monsters", Year = 2019, Era = Era.MonsterVerse, Description = "Titans awaken.", PosterPath = "MonsterVerse/Godzilla King of the Monsters 2019.jpg"},
            new Film { Title = "Godzilla vs. Kong", Year = 2021, Era = Era.MonsterVerse, Description = "The two titans finally face off.", PosterPath = "MonsterVerse/Godzilla vs. Kong 2021.jpg"},
            new Film { Title = "Godzilla x Kong: The New Empire", Year = 2024, Era = Era.MonsterVerse, Description = "Godzilla and Kong join forces.", PosterPath = "MonsterVerse/Godzilla x Kong The New Empire.jpg"}
        );

        db.SaveChanges();
    }
}