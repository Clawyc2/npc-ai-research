using System.Collections.Generic;

namespace Verse;

public static class LoadIDsWantedBank
{
	private static Queue<string> idsRead = new Queue<string>();

	private static List<List<string>> idListsRead = new List<List<string>>();

	public static int IDCount => idsRead.Count;

	public static void ConfirmClear()
	{
		if (idListsRead.Count > 0 || idListsRead.Count > 0)
		{
			Log.Error("Not all loadIDs which were read were consumed. " + idListsRead.Count + " singles and " + idListsRead.Count + " lists remain.");
			idsRead.Clear();
			idListsRead.Clear();
		}
	}

	public static void RegisterLoadIDReadFromXml(string targetLoadID)
	{
		idsRead.Enqueue(targetLoadID);
	}

	public static void RegisterLoadIDListReadFromXml(List<string> targetLoadIDList)
	{
		idListsRead.Add(targetLoadIDList);
	}

	public static string GetNext()
	{
		return idsRead.Dequeue();
	}

	public static List<string> GetNextList()
	{
		List<string> result = idListsRead[0];
		idListsRead.RemoveAt(0);
		return result;
	}
}
