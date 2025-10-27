// The Code:You module's intended way
int currentAssignments = 5;

int sophia1 = 93;
int sophia2 = 87;
int sophia3 = 98;
int sophia4 = 95;
int sophia5 = 100;

int nicolas1 = 80;
int nicolas2 = 83;
int nicolas3 = 82;
int nicolas4 = 88;
int nicolas5 = 85;

int zahirah1 = 84;
int zahirah2 = 96;
int zahirah3 = 73;
int zahirah4 = 85;
int zahirah5 = 79;

int jeong1 = 90;
int jeong2 = 92;
int jeong3 = 98;
int jeong4 = 100;
int jeong5 = 97;

int sophiaSum = sophia1 + sophia2 + sophia3 + sophia4 + sophia5;
int nicolasSum = nicolas1 + nicolas2 + nicolas3 + nicolas4 + nicolas5;
int zahirahSum = zahirah1 + zahirah2 + zahirah3 + zahirah4 + zahirah5;
int jeongSum = jeong1 + jeong2 + jeong3 + jeong4 + jeong5;

decimal sophiaScore = (decimal) sophiaSum / currentAssignments;
decimal nicolasScore = (decimal) nicolasSum / currentAssignments;
decimal zahirahScore = (decimal) zahirahSum / currentAssignments;
decimal jeongScore = (decimal)jeongSum / currentAssignments;

Console.WriteLine("Student\t\tGrade\n");
Console.WriteLine("Sophia:\t\t" + sophiaScore + "\tA");
Console.WriteLine("Nicolas:\t" + nicolasScore + "\tB");
Console.WriteLine("Zahirah:\t" + zahirahScore + "\tB");
Console.WriteLine("Jeong:\t\t" + jeongScore + "\tA");

/*
Console.WriteLine(" ");

// My own way in order to refamiliarize myself a bit with dictionaries
//Intitalize Dictionary
Dictionary<String, int[]> studentData = new Dictionary<string, int[]>();
studentData.Add("Sophia", [93, 87, 98, 95, 100]);
studentData.Add("Nicholas", [80, 83, 82, 88, 85]);
studentData.Add("Zahriah", [84, 96, 73, 85, 79]);
studentData.Add("Jeong", [90, 93, 98, 100, 97]);

Console.WriteLine("Student\t\tGrade\n");
//Loop each dictionary Entry to separately calculate scores
foreach (String student in studentData.Keys)
{
    int scoreSum = 0;
    foreach (int score in studentData[student])
    {
        scoreSum += score;
    }
    decimal scoreTotal = (decimal)scoreSum / (decimal)studentData[student].Length;

    String letterGrade;
    if (scoreTotal < 70m)
    {
        letterGrade = "F";
    } else if (scoreTotal >= 70m && scoreTotal < 80m)
    {
        letterGrade = "C";
    } else if (scoreTotal >= 80m && scoreTotal < 90m)
    {
        letterGrade = "B";
    } else
    {
        letterGrade = "A";
    }

    Console.WriteLine(String.Format("{0, -16}{1, -8}{2}", student + ":", scoreTotal, letterGrade));
}
*/