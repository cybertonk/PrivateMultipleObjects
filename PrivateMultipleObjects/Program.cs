using System;

namespace PrivateMultipleObjects
{
   
    class ComicClub
    {
        private string clubName;
        private string meetingDay;
        private int memberCount;

        public ComicClub()
        {
            clubName = "";
            meetingDay = "";
            memberCount = 0;
        }

        public ComicClub(string clubName, string meetingDay, int memberCount)
        {
            this.clubName = clubName;
            this.meetingDay = meetingDay;
            this.memberCount = memberCount;
        }

        public void setClubName(string name) { clubName = name; }
        public string getClubName() { return clubName; }

        public void setMeetingDay(string day) { meetingDay = day; }
        public string getMeetingDay() { return meetingDay; }

        public void setMemberCount(int count) { memberCount = count; }
        public int getMemberCount() { return memberCount; }

        
        public virtual void addChange()
        {
            Console.Write("Enter club name: ");
            clubName = Console.ReadLine();

            Console.Write("Enter meeting day: ");
            meetingDay = Console.ReadLine();

            Console.Write("Enter number of members: ");
            memberCount = int.Parse(Console.ReadLine());
        }

        public virtual void display()
        {
            Console.WriteLine($"Club Name: {clubName}");
            Console.WriteLine($"Meeting Day: {meetingDay}");
            Console.WriteLine($"Member Count: {memberCount}");
        }
    }

   
    class ComicBookClub : ComicClub
    {
        private string favoritePublisher;
        private string currentStoryArc;

        public ComicBookClub() : base()
        {
            favoritePublisher = "";
            currentStoryArc = "";
        }

        public ComicBookClub(string clubName, string meetingDay, int memberCount,
                             string favoritePublisher, string currentStoryArc)
            : base(clubName, meetingDay, memberCount)
        {
            this.favoritePublisher = favoritePublisher;
            this.currentStoryArc = currentStoryArc;
        }

        public void setFavoritePublisher(string pub) { favoritePublisher = pub; }
        public string getFavoritePublisher() { return favoritePublisher; }

        public void setCurrentStoryArc(string arc) { currentStoryArc = arc; }
        public string getCurrentStoryArc() { return currentStoryArc; }

      
        public override void addChange()
        {
            base.addChange();

            Console.Write("Enter favorite publisher (Marvel, DC, Image, etc.): ");
            favoritePublisher = Console.ReadLine();

            Console.Write("Enter current story arc: ");
            currentStoryArc = Console.ReadLine();
        }

        public override void display()
        {
            base.display();
            Console.WriteLine($"Favorite Publisher: {favoritePublisher}");
            Console.WriteLine($"Current Story Arc: {currentStoryArc}");
        }
    }

   
    class Program
    {
        static void Main(string[] args)
        {
            ComicClub[] clubs = new ComicClub[3];
            ComicBookClub[] comicClubs = new ComicBookClub[3];

            int choice = 0;

            while (choice != 7)
            {
                Console.WriteLine("\n--- Comic Club Management Menu ---");
                Console.WriteLine("1. Add/Change Base Comic Club");
                Console.WriteLine("2. Display Base Comic Club");
                Console.WriteLine("3. Add/Change Comic Book Club");
                Console.WriteLine("4. Display Comic Book Club");
                Console.WriteLine("5. Add All Base Comic Clubs");
                Console.WriteLine("6. Add All Comic Book Clubs");
                Console.WriteLine("7. Exit");
                Console.Write("Enter choice: ");

                choice = int.Parse(Console.ReadLine());
                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter index (0-2): ");
                        int i1 = int.Parse(Console.ReadLine());
                        if (clubs[i1] == null) clubs[i1] = new ComicClub();
                        clubs[i1].addChange();
                        break;

                    case 2:
                        Console.Write("Enter index (0-2): ");
                        int i2 = int.Parse(Console.ReadLine());
                        if (clubs[i2] != null) clubs[i2].display();
                        else Console.WriteLine("No data at this index.");
                        break;

                    case 3:
                        Console.Write("Enter index (0-2): ");
                        int i3 = int.Parse(Console.ReadLine());
                        if (comicClubs[i3] == null) comicClubs[i3] = new ComicBookClub();
                        comicClubs[i3].addChange();
                        break;

                    case 4:
                        Console.Write("Enter index (0-2): ");
                        int i4 = int.Parse(Console.ReadLine());
                        if (comicClubs[i4] != null) comicClubs[i4].display();
                        else Console.WriteLine("No data at this index.");
                        break;

                    case 5:
                        for (int i = 0; i < clubs.Length; i++)
                        {
                            clubs[i] = new ComicClub();
                            Console.WriteLine($"\nEntering Base Comic Club #{i + 1}");
                            clubs[i].addChange();
                        }
                        break;

                    case 6:
                        for (int i = 0; i < comicClubs.Length; i++)
                        {
                            comicClubs[i] = new ComicBookClub();
                            Console.WriteLine($"\nEntering Comic Book Club #{i + 1}");
                            comicClubs[i].addChange();
                        }
                        break;

                    case 7:
                        Console.WriteLine("Exiting program...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }
}
