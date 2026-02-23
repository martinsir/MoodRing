using System.ComponentModel;
using static MoodRing.Program.MoodRing;

namespace MoodRing
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, Mood Ring!");
            //forretningslogikken og præsentationslaget.

            Console.WriteLine(FindMyMood());
        }

        public class MoodRing
        {
            private static Random rnd = new Random();
            public static Moods FindMyMood()
            {

                Moods[] moods = (Moods[])Enum.GetValues(typeof(Moods));

                return moods[rnd.Next(moods.Length)];

                //pick random mood

                //Console.ForegroundColor = ConsoleColor.Red;
                //Console.WriteLine("You're angry!");
                //return Moods.Angry;

            }
            static void DrawRing(Moods mood)
            {
                // choose color
                // draw ring ANSCI
            }
            public enum Moods
            {
                [Description("The person is stressed and tense. Black is the sign of someone who is overworked and harried.")]
                Black,

                [Description("This person is very frustrated, possibly bored, and may even be confused.")]
                White,

                [Description("The individual is experiencing lower level stress and is feeling anxious and nervous. If someone is just beginning to feel uncomfortable or stressed, this is the first color sign. If the stress level heightens, the mood ring shifts to the color black.")]
                Gray,

                [Description("Nervousness is setting this person on edge. There could be an overwhelming sense of restlessness and anticipation. If a person’s mind is whirling with all kinds of nervous thoughts, a mood ring will turn this hue.")]
                Brown,

                [Description("Someone who is feeling a range of emotions will often see her mood ring change to an amber color. These emotions can be as simple as feeling surprised or as complex as being upset or nervous.")]
                Amber,

                [Description("The person is feeling creative, and her thoughts may be wandering.")]
                Yellow,

                [Description("This is a color of uncertainty. It can indicate the beginning stages of arousal and interest.")]
                Pink,

                [Description("The wearer may be feeling a bit dare-devilish and eager to try something new and exciting.")]
                Orange,

                [Description("When a mood ring turns red, this means the person’s heart rate is elevated. This color is a sign of high energy. This can be romantic passion or fiery anger.")]
                Red,

                [Description("This is a calm color and reveals the person isn’t feeling any stress or nervousness. In fact, the person is in a good place and feels comfortable with her surroundings.")]
                Green,

                [Description("This is a sign of contentment and peace. The person is alert but relaxed.")]
                BlueGreen,

                [Description("The mood is one of fun and relaxation. This person is in a good place with her emotions and is feeling happy and social.")]
                Blue,

                [Description("The happy mood shifts to a higher level, often signifying interest in love and romance.")]
                DarkBlue,

                [Description("There’s a sense of purpose and genuine clarity. This person knows what she wants and is willing to go for it.")]
                Purple
            }
        }
    }
}
