using UnityEngine;

public static class ScaleDatabase
{
    public struct ScaleInfo
    {
        public string scaleName;
        public int rootMidiOffset; // Semitonos desde Do(0)
        public string[] noteNames;
    }

    public static readonly ScaleInfo[] scales = new ScaleInfo[]
    {
        new ScaleInfo { scaleName = "C (Do Mayor)", rootMidiOffset = 0, noteNames = new string[]{"Do", "Re", "Mi", "Fa", "Sol", "La", "Si"} },
        new ScaleInfo { scaleName = "C# (Do# Mayor)", rootMidiOffset = 1, noteNames = new string[]{"Do#", "Re#", "Fa#", "Sol#", "La#", "Do", "Re"} },
        new ScaleInfo { scaleName = "D (Re Mayor)", rootMidiOffset = 2, noteNames = new string[]{"Re", "Mi", "Fa#", "Sol", "La", "Si", "Do#"} },
        new ScaleInfo { scaleName = "Eb (Mib Mayor)", rootMidiOffset = 3, noteNames = new string[]{"Mib", "Fa", "Sol", "Lab", "Sib", "Do", "Re"} },
        new ScaleInfo { scaleName = "E (Mi Mayor)", rootMidiOffset = 4, noteNames = new string[]{"Mi", "Fa#", "Sol#", "La", "Si", "Do#", "Re#"} },
        new ScaleInfo { scaleName = "F (Fa Mayor)", rootMidiOffset = 5, noteNames = new string[]{"Fa", "Sol", "La", "Sib", "Do", "Re", "Mi"} },
        new ScaleInfo { scaleName = "F# (Fa# Mayor)", rootMidiOffset = 6, noteNames = new string[]{"Fa#", "Sol#", "La#", "Si", "Do#", "Re#", "Mi#"} },
        new ScaleInfo { scaleName = "G (Sol Mayor)", rootMidiOffset = 7, noteNames = new string[]{"Sol", "La", "Si", "Do", "Re", "Mi", "Fa#"} },
        new ScaleInfo { scaleName = "Ab (Lab Mayor)", rootMidiOffset = 8, noteNames = new string[]{"Lab", "Sib", "Do", "Reb", "Mib", "Fa", "Sol"} },
        new ScaleInfo { scaleName = "A (La Mayor)", rootMidiOffset = 9, noteNames = new string[]{"La", "Si", "Do#", "Re", "Mi", "Fa#", "Sol#"} },
        new ScaleInfo { scaleName = "Bb (Sib Mayor)", rootMidiOffset = 10, noteNames = new string[]{"Sib", "Do", "Re", "Mib", "Fa", "Sol", "La"} },
        new ScaleInfo { scaleName = "B (Si Mayor)", rootMidiOffset = 11, noteNames = new string[]{"Si", "Do#", "Re#", "Mi", "Fa#", "Sol#", "La#"} }
    };
}